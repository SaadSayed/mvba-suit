using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

using JetBrains.Annotations;

using log4net;

using MvbaCore;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Common.Messaging.SuitSystem.Messages
{
	// note: properties are ordered to facilitate json comparison with EnterprisePropertyAccount
	public class PropertyAccount : IBTotalsPropertyAccount, ICanChangeMvbaAndClientFields, IHaveAccountNumberAndTaxRecords
	{
        private static readonly ILog messageProcessorLogger = LogManager.GetLogger(ChatMessageProcessorAppender.ConfigLabel);


        private List<TaxRecord> _taxRecords;
        [CanBeNull]
        private List<PropertyAccountHistory> _history;
        [CanBeNull]
        private Owner _taxRollOwner;

        public PropertyAccount()
		{
			LegalInfo = new LegalInfo();
			History = new List<PropertyAccountHistory>();
			Holds = new List<PropertyAccountHold>();
			TaxRecords = new List<TaxRecord>();
		}

		public string AccountNumber { get; set; }
        // [CanBeNull]
		public string BankruptcyInformationSource { get; private set; }
		public string ClientBankruptcyCaseNumber { get; set; }
		public DateTime? ClientJudgmentDate { get; set; }
		// ReSharper disable once MemberCanBePrivate.Global
		public int? ClientJudgmentFromYear { get; set; }
		// ReSharper disable once MemberCanBePrivate.Global
		public int? ClientJudgmentToYear { get; set; }
        [CanBeNull]
		public string ClientSuitCauseNumber { get; set; }
        public Owner MvbaOwner { get; set; }
        public Owner TaxRollOwner
        {
            get => _taxRollOwner ?? (_taxRollOwner = new Owner());
            set => _taxRollOwner = value;
        }
        public string GeoNumber { get; set; }
		
		public int Hash => GetHashCode();

		public int HistoryHash => GetHistoryHash(History);

		public int HoldHash => GetHoldsHash(Holds);

		private string HashString =>
			GetHashString(AccountNumber, GeoNumber, MvbaJudgmentDate, 
				ClientJudgmentDate, 
				LegalDescription, LegalInfo, LegalInfoSource, 
				TaxRollOwner, PropertyType, MvbaSitusAddress, ClientSitusAddress, 
				SitusAddressSource, TaxRecords, JurisdictionKey, 
				EnterprisePropertyAccountId, MvbaBankruptcyCaseNumber, 
				ClientBankruptcyCaseNumber, BankruptcyInformationSource, MvbaOwner, 
				MvbaSuitCauseNumber, ClientSuitCauseNumber, SuitInformationSource);

		public string JurisdictionKey { get; set; }
		public string LegalDescription { get; set; }
        [CanBeNull]
		public string MvbaBankruptcyCaseNumber { get; set; }
		public DateTime? MvbaJudgmentDate { get; set; }
		// ReSharper disable once MemberCanBePrivate.Global
		public int? MvbaJudgmentFromYear { get; set; }
		// ReSharper disable once MemberCanBePrivate.Global
		public int? MvbaJudgmentToYear { get; set; }
		public LegalInfo LegalInfo { get; set; }
        [CanBeNull]
		public string MvbaSuitCauseNumber { get; set; }
		[CanBeNull]
		public DataLoad OneOffDataLoad { get; set; }

		[CanBeNull]
		public DataLoad PrimaryDataLoad { get; set; }
		public bool HasCauseNumber => !string.IsNullOrEmpty(GetSuitCauseNumber());
		public string PropertyType { get; set; }
        public string SuitInformationSource { get; private set; }
		public List<PropertyAccountHold> Holds { get; set; }
		
		public List<TaxRecord> TaxRecords
		{
			get => _taxRecords ?? (_taxRecords = new List<TaxRecord>());
			set => _taxRecords = value;
		}

		public string EnterprisePropertyAccountId => TryCreateEnterprisePropertyAccountId(JurisdictionKey, AccountNumber);
        [CanBeNull]
		public Address MvbaSitusAddress { get; set; }
        [CanBeNull]
		public Address ClientSitusAddress { get; set; }
        public string Comments
        {
            get
            {
                if (History.Count == 0)
                {
                    return "";
                }

                var historyOrderedByCreateDateDescending = History
                    .Where(x => !x.DeletedDate.HasValue)
                    .OrderByDescending(y => y.CreateDate)
                    .ToList();
                var comment = historyOrderedByCreateDateDescending.FirstOrDefault(y => y.TypeCode == PropertyAccountHistoryType.Comment.Description);
                return comment?.Description;
            }
        }
        public List<PropertyAccountHistory> History
        {
            get => _history ?? (_history = new List<PropertyAccountHistory>());
            set => _history = value;
        }
        public string AssessedName { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Local
		public string LegalInfoSource { get; private set; }

		public string MessageAction { get; set; }

		public Address GetSitusAddress()
		{
			return SitusAddressSource == InformationSource.TaxOfficeKey ? ClientSitusAddress : MvbaSitusAddress;
		}

        [CanBeNull]
		public string SitusAddressSource { get; private set; }

		public void SetSitusAddress(Address situsAddress, InformationSource situsAddressSource)
		{
			SetSitusAddress(situsAddress, situsAddressSource.Key);
		}

		public void SetSitusAddress(Address situsAddress, string situsAddressSource)
		{
			if (!InformationSource.IsMvba(situsAddressSource))
			{
				if (SitusAddressSource is null)
				{
					SitusAddressSource = InformationSource.TaxOfficeKey;
				}
				if (situsAddress is null)
				{
					ClientSitusAddress = null;
					return;
				}

				var temp = situsAddress.MapTo<Address>();
				temp.AddressType = InformationSource.TaxOfficeKey;
				ClientSitusAddress = temp;
			}
			else // is mvba
			{
				SitusAddressSource = InformationSource.MvbaKey;
				if (situsAddress is null)
				{
					MvbaSitusAddress = null;
					return;
				}

				var temp = situsAddress.MapTo<Address>();
				temp.AddressType = InformationSource.MvbaKey;
				MvbaSitusAddress = temp;
			}
		}

		[CanBeNull]
        public static string TryCreateEnterprisePropertyAccountId([CanBeNull] string jurisdictionKey, [CanBeNull] string accountNumber)
		{
			if (string.IsNullOrEmpty(jurisdictionKey) || string.IsNullOrEmpty(accountNumber))
			{
				return null;
			}
			return SanitizeJurisdictionKeyForId(jurisdictionKey) + "_" + SanitizeAccountNumberForId(accountNumber, jurisdictionKey);
		}

		private static string SanitizeJurisdictionKeyForId(string jurisdictionKey)
		{
			return new string(jurisdictionKey.Where(char.IsLetterOrDigit).ToArray());
		}

		private static string SanitizeAccountNumberForId(string accountNumber, string jurisdictionKey)
        {
            var converted = GetDataloadTaxRecordsFromMapoutFile.FilterAccountNumberCharacters(accountNumber, jurisdictionKey);
            // use underscore in place of punctuation
			var sanitizedChars = converted.Select(x=>char.IsLetterOrDigit(x) ? x : '_').ToArray();
			return new string(sanitizedChars);
		}
	
		public string GetBankruptcyCaseNumber()
		{
			return BankruptcyInformationSource == InformationSource.TaxOfficeKey ? ClientBankruptcyCaseNumber : MvbaBankruptcyCaseNumber;
		}

		public DateTime? GetJudgmentDate()
		{
			return SuitInformationSource == InformationSource.TaxOfficeKey ? ClientJudgmentDate : MvbaJudgmentDate;
		}

		public int? GetJudgmentFromYear()
		{
			return SuitInformationSource == InformationSource.TaxOfficeKey ? ClientJudgmentFromYear : MvbaJudgmentFromYear;
		}

		public int? GetJudgmentToYear()
		{
			return SuitInformationSource == InformationSource.TaxOfficeKey ? ClientJudgmentToYear : MvbaJudgmentToYear;
		}

		public string GetSuitCauseNumber()
		{
			return SuitInformationSource == InformationSource.TaxOfficeKey ? ClientSuitCauseNumber : MvbaSuitCauseNumber;
		}
		
		public void SetBankruptcyCaseNumber(string bankruptcyCaseNumber, InformationSource bankruptcyCaseNumberSource)
		{
			SetBankruptcyCaseNumber(bankruptcyCaseNumber, bankruptcyCaseNumberSource.Key);
		}
		
		public void SetBankruptcyCaseNumber(string bankruptcyCaseNumber, string bankruptcyCaseNumberSource)
		{
			var newValue = bankruptcyCaseNumber.IsNullOrEmpty(true) ? null : bankruptcyCaseNumber;
			if (!InformationSource.IsMvba(bankruptcyCaseNumberSource))
			{
				ClientBankruptcyCaseNumber = newValue;
				if (BankruptcyInformationSource is null)
				{
					BankruptcyInformationSource = InformationSource.TaxOfficeKey;
				}
			}
			else
			{
				MvbaBankruptcyCaseNumber = newValue;
				BankruptcyInformationSource = InformationSource.MvbaKey;
			}
		}
		public void SetJudgmentDate(DateTime? judgmentDate, InformationSource judgmentDateSource)
		{
			SetJudgmentDate(judgmentDate, judgmentDateSource.Key);
		}

		public void SetJudgmentDate(DateTime? judgmentDate, string judgmentDateSource)
		{
			if (!InformationSource.IsMvba(judgmentDateSource))
			{
				ClientJudgmentDate = judgmentDate;
				if (SuitInformationSource is null)
				{
					SuitInformationSource = InformationSource.TaxOfficeKey;
				}
			}
			else
			{
				MvbaJudgmentDate = judgmentDate;
				SuitInformationSource = InformationSource.MvbaKey;
			}
		}

		public void SetJudgmentFromYear(int? judgmentFromYear, InformationSource judgmentFromYearSource)
		{
			SetJudgmentFromYear(judgmentFromYear, judgmentFromYearSource.Key);
		}

		public void SetJudgmentFromYear(int? judgmentFromYear,string judgmentFromYearSource)
		{
			if (!InformationSource.IsMvba(judgmentFromYearSource))
			{
				ClientJudgmentFromYear = judgmentFromYear;
				if (SuitInformationSource is null)
				{
					SuitInformationSource = InformationSource.TaxOfficeKey;
				}
			}
			else
			{
				MvbaJudgmentFromYear = judgmentFromYear;
				SuitInformationSource = InformationSource.MvbaKey;
			}
		}

		public void SetJudgmentToYear(int? judgmentToYear, InformationSource judgmentToYearSource)
		{
			SetJudgmentToYear(judgmentToYear, judgmentToYearSource.Key);
		}

		public void SetJudgmentToYear(int? judgmentToYear, string judgmentToYearSource)
		{
			if (!InformationSource.IsMvba(judgmentToYearSource))
			{
				ClientJudgmentToYear = judgmentToYear;
				if (SuitInformationSource is null)
				{
					SuitInformationSource = InformationSource.TaxOfficeKey;
				}
			}
			else
			{
				MvbaJudgmentToYear = judgmentToYear;
				SuitInformationSource = InformationSource.MvbaKey;
			}
		}

		public void SetSuitCauseNumber(string suitCauseNumber, InformationSource suitCauseNumberSource)
		{
			SetSuitCauseNumber(suitCauseNumber, suitCauseNumberSource.Key);
		}

		public void SetSuitCauseNumber(string suitCauseNumber, string suitCauseNumberSource)
		{
			var newValue = suitCauseNumber.IsNullOrEmpty(true) ? null : suitCauseNumber;
			if (!InformationSource.IsMvba(suitCauseNumberSource))
			{
				ClientSuitCauseNumber = newValue;
				if (SuitInformationSource is null)
				{
					SuitInformationSource = InformationSource.TaxOfficeKey;
				}
			}
			else
			{
				MvbaSuitCauseNumber = newValue;
				SuitInformationSource = InformationSource.MvbaKey;
			}
		}

		public static int GetHoldsHash([CanBeNull] IEnumerable<PropertyAccountHold> holds)
		{
			var hashString = new StringBuilder();
			if (!(holds is null))
			{
				foreach (var item in holds.OrderBy(x => x.HoldKey))
				{
					hashString.AppendLine(item.ToString());
				}
			}
			return hashString.ToString().GetHashCode();
		}

		public static int GetHistoryHash([CanBeNull] IEnumerable<PropertyAccountHistory> history)
		{
			var hashString = new StringBuilder();
			if (!(history is null))
			{
				foreach (var item in history.OrderBy(x => x.CreateDate))
				{
					hashString.AppendLine(item.ToString());
				}
			}
			return hashString.ToString().GetHashCode();
		}

		public static int GetHash(string accountNumber, string geoNumber, DateTime? mvbaJudgmentDate, 
			DateTime? clientJudgmentDate, 
			string legalDescription, LegalInfo legalInfo, string legalInfoSource, 
			Owner taxRollOwner, string propertyType, Address mvbaSitusAddress, Address clientSitusAddress,  
			string situsAddressSource, List<TaxRecord> allTaxRecords, string jurisdictionKey, 
			string enterprisePropertyAccountId, string mvbaBankruptcyCaseNumber,
			string clientBankruptcyCaseNumber, string bankruptcyCaseNumberSource, Owner mvbaOwner, 
			string mvbaSuitCauseNumber, string clientSuitCauseNumber, string suitInformationSource)
		{
			return GetHashString(accountNumber, geoNumber, mvbaJudgmentDate,
					clientJudgmentDate, 
					legalDescription, legalInfo, legalInfoSource, 
					taxRollOwner, propertyType, mvbaSitusAddress, clientSitusAddress, 
					situsAddressSource, allTaxRecords, jurisdictionKey, 
					enterprisePropertyAccountId, mvbaBankruptcyCaseNumber,
					clientBankruptcyCaseNumber, bankruptcyCaseNumberSource, mvbaOwner, 
					mvbaSuitCauseNumber, clientSuitCauseNumber, suitInformationSource)
				.GetHashCode();
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public IList<string> ChangedFields { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string PreservedDueTo { get; set; }
        public DateTime? DateAdded { get; set; }

        public override int GetHashCode()
		{
			return HashString.GetHashCode();
		}

		public IEnumerable<Tuple<string, string, string>> GetHashFieldValuesInOrder()
		{
			return GetHashFieldValuesInOrder(this);
		}

		private static IEnumerable<Tuple<string, string, string>> GetHashFieldValuesInOrder(
			PropertyAccount propertyAccount)
		{
			return GetHashFieldValuesInOrder(
				propertyAccount.AccountNumber, propertyAccount.GeoNumber, propertyAccount.MvbaJudgmentDate, 
				propertyAccount.ClientJudgmentDate, 
				propertyAccount.LegalDescription, propertyAccount.LegalInfo, propertyAccount.LegalInfoSource, 
				propertyAccount.TaxRollOwner, propertyAccount.PropertyType, propertyAccount.MvbaSitusAddress, propertyAccount.ClientSitusAddress, 
				propertyAccount.SitusAddressSource, propertyAccount.TaxRecords, propertyAccount.JurisdictionKey, 
				propertyAccount.EnterprisePropertyAccountId, propertyAccount.MvbaBankruptcyCaseNumber, 
				propertyAccount.ClientBankruptcyCaseNumber, propertyAccount.BankruptcyInformationSource, propertyAccount.MvbaOwner, 
				propertyAccount.MvbaSuitCauseNumber, propertyAccount.ClientSuitCauseNumber, propertyAccount.SuitInformationSource);
		}

		public static IEnumerable<Tuple<string, string, string>> GetHashFieldValuesInOrder(
			string accountNumber, [CanBeNull] string geoNumber, DateTime? mvbaJudgmentDate, 
			DateTime? clientJudgmentDate, 
			string legalDescription, LegalInfo legalInfo, string legalInfoSource, 
			Owner taxRollOwner, [CanBeNull] string propertyType, Address mvbaSitusAddress, Address clientSitusAddress, 
			string situsAddressSource, [CanBeNull] List<TaxRecord> allTaxRecords, string jurisdictionKey, 
			string enterprisePropertyAccountId, string mvbaBankruptcyCaseNumber,
			string clientBankruptcyCaseNumber, string bankruptcyInformationSource, Owner mvbaOwner, 
			string mvbaSuitCauseNumber, string clientSuitCauseNumber, string suitInformationSource)
		{
			yield return new Tuple<string, string, string>("JurisdictionKey", "KEY", jurisdictionKey);
			yield return new Tuple<string, string, string>("AccountNumber", "A", accountNumber);
			yield return new Tuple<string, string, string>("EnterprisePropertyAccountId", "EPAID", enterprisePropertyAccountId);
			yield return new Tuple<string, string, string>("GeoNumber", "GEO", geoNumber is null ? "" : geoNumber.ToUpper());
			yield return new Tuple<string, string, string>("PropertyType", "PT", !(propertyType is null) ? propertyType.Replace(" ","").ToLower() : "");
			yield return new Tuple<string, string, string>("LegalDescription", "LD", legalDescription ?? "");
			foreach (var (item1, item2, item3) in Owner.GetHashFieldValuesInOrder(taxRollOwner))
			{
				yield return new Tuple<string, string, string>("TaxRollOwner."+item1, "TRO."+item2, item3);
			}
			foreach (var (item1, item2, item3) in Owner.GetHashFieldValuesInOrder(mvbaOwner))
			{
				yield return new Tuple<string, string, string>("MvbaOwner."+item1, "MO."+item2, item3);
			}
			foreach (var (item1, item2, item3) in LegalInfo.GetHashFieldValuesInOrder(legalInfo))
			{
				yield return new Tuple<string, string, string>("LegalInfo."+item1, "MLI."+item2, item3);
			}
			yield return new Tuple<string, string, string>("LegalInfoSource", "LIS", legalInfoSource?? "");
			foreach (var (item1, item2, item3) in Address.GetHashFieldValuesInOrder(mvbaSitusAddress))
			{
				yield return new Tuple<string, string, string>("MvbaSitusAddress."+item1, "MSA."+item2, item3);
			}
			foreach (var (item1, item2, item3) in Address.GetHashFieldValuesInOrder(clientSitusAddress))
			{
				yield return new Tuple<string, string, string>("ClientSitusAddress."+item1, "CSA."+item2, item3);
			}
			yield return new Tuple<string, string, string>("SitusAddressSource", "SAS", situsAddressSource?? "");
			yield return new Tuple<string, string, string>("MvbaSuitCauseNumber", "MCN", mvbaSuitCauseNumber ?? "");
			yield return new Tuple<string, string, string>("ClientSuitCauseNumber", "CCN", clientSuitCauseNumber ?? "");
			yield return new Tuple<string, string, string>("MvbaJudgmentDate", "MJ", !(mvbaJudgmentDate is null) ? mvbaJudgmentDate.Value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC().Date.ToString("d") : "");
			yield return new Tuple<string, string, string>("ClientJudgmentDate", "CJ", !(clientJudgmentDate is null) ? clientJudgmentDate.Value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC().Date.ToString("d") : "");
			yield return new Tuple<string, string, string>("SuitInformationSource", "SIS", suitInformationSource?? "");
			// ReSharper disable once StringLiteralTypo
			yield return new Tuple<string, string, string>("MvbaBankruptcyCaseNumber", "MBCN", mvbaBankruptcyCaseNumber ?? "");
			// ReSharper disable once StringLiteralTypo
			yield return new Tuple<string, string, string>("ClientBankruptcyCaseNumber", "CBCN", clientBankruptcyCaseNumber ?? "");
			yield return new Tuple<string, string, string>("BankruptcyInformationSource", "BIS", bankruptcyInformationSource ?? "");
			if (!(allTaxRecords is null))
			{
				foreach (var taxRecord in allTaxRecords.OrderBy(x=>x.SubjurisdictionKey).ThenBy(x=>x.TaxYear))
				{
					var prefix = "TaxRecord." + taxRecord.SubjurisdictionKey+"."+taxRecord.TaxYear;
					var shortPrefix = "TR." + taxRecord.SubjurisdictionKey+"."+taxRecord.TaxYear;
					foreach (var (item1, item2, item3) in TaxRecord.GetHashFieldValuesInOrder(taxRecord))
					{
						yield return new Tuple<string, string, string>(prefix+item1, shortPrefix+item2, item3);
					}
				}
			}
		}

		public static string GetHashString(string accountNumber, string geoNumber, DateTime? mvbaJudgmentDate, 
			DateTime? clientJudgmentDate, 
			string legalDescription, LegalInfo legalInfo, string legalInfoSource, 
			Owner taxRollOwner, string propertyType, Address mvbaSitusAddress, Address clientSitusAddress, 
			string situsAddressSource, List<TaxRecord> allTaxRecords, string jurisdictionKey, 
			string enterprisePropertyAccountId, string mvbaBankruptcyCaseNumber,
			string clientBankruptcyCaseNumber, string bankruptcyInformationSource, Owner mvbaOwner, 
			string mvbaSuitCauseNumber, string clientSuitCauseNumber, string suitInformationSource)
		{
			var sb = new StringBuilder();
			foreach (var (_, item2, item3) in GetHashFieldValuesInOrder(
				accountNumber, geoNumber, mvbaJudgmentDate,
				clientJudgmentDate, 
				legalDescription, legalInfo, legalInfoSource,
				taxRollOwner, propertyType, mvbaSitusAddress, clientSitusAddress,
				situsAddressSource, allTaxRecords, jurisdictionKey,
				enterprisePropertyAccountId, mvbaBankruptcyCaseNumber, 
				clientBankruptcyCaseNumber,bankruptcyInformationSource, mvbaOwner, 
				mvbaSuitCauseNumber, clientSuitCauseNumber, suitInformationSource))
			{
				sb.AppendFormat("{0}:{1}\r\n", item2, item3);
			}
			return sb.ToString();
		}
		
		public TDestination MapTo<TDestination>(params Expression<Func<TDestination, object>>[] propertiesToIgnore)
			where TDestination : class, new()
		{
			var namesOfPropertiesToIgnore = propertiesToIgnore.Select(Reflection.GetPropertyName).ToHashSet();
			var result = MvbaMapper.TExtensions.MapTo(this, propertiesToIgnore); // don't change the original's calculations BUGZ 44663

			if (result is ICanChangeMvbaAndClientFields canChangeMvbaAndClientFields)
			{
				MapMvbaAndClientFields(canChangeMvbaAndClientFields);
				return result;
			}

			var properties = typeof(TDestination).GetProperties(BindingFlags.Instance|BindingFlags.Public);
			var property = properties.FirstOrDefault(x => x.Name == "LegalInfo");
			if (!(property is null) && !namesOfPropertiesToIgnore.Contains(property.Name) && property.PropertyType == typeof(LegalInfo))
			{
				property.SetValue(result, LegalInfo);
			}

			return result;
		}

		private void MapMvbaAndClientFields(ICanChangeMvbaAndClientFields epa)
		{
			epa.SetBankruptcyCaseNumber(ClientBankruptcyCaseNumber, InformationSource.TaxOffice);
			if (!(MvbaBankruptcyCaseNumber is null) || !(BankruptcyInformationSource is null) && BankruptcyInformationSource != InformationSource.TaxOfficeKey)
			{
                messageProcessorLogger.Info("PropertyAccount.MapMvbaAndClientFields updated MvbaBankruptcyCaseNumber on account " + epa.EnterprisePropertyAccountId + " to " + MvbaBankruptcyCaseNumber);

                epa.SetBankruptcyCaseNumber(MvbaBankruptcyCaseNumber, InformationSource.MVBA);
			}

			epa.SetJudgmentDate(ClientJudgmentDate, InformationSource.TaxOffice);
			if (!(MvbaJudgmentDate is null) || !(SuitInformationSource is null) && SuitInformationSource != InformationSource.TaxOfficeKey)
			{
                messageProcessorLogger.Info("PropertyAccount.MapMvbaAndClientFields updated MvbaJudgmentDate on account " + epa.EnterprisePropertyAccountId + " to " + MvbaJudgmentDate);
				epa.SetJudgmentDate(MvbaJudgmentDate, InformationSource.MVBA);
			}

			epa.SetSitusAddress(ClientSitusAddress, InformationSource.TaxOffice);
			if (!(MvbaSitusAddress is null))
			{
				epa.SetSitusAddress(MvbaSitusAddress, InformationSource.MVBA);
			}

			epa.SetSuitCauseNumber(ClientSuitCauseNumber, InformationSource.TaxOffice);
			if (!(MvbaSuitCauseNumber is null) || !(SuitInformationSource is null) && SuitInformationSource != InformationSource.TaxOfficeKey)
			{
                messageProcessorLogger.Info("PropertyAccount.MapMvbaAndClientFields updated MvbaSuitCauseNumber on account " + epa.EnterprisePropertyAccountId + " to " + MvbaSuitCauseNumber);
				epa.SetSuitCauseNumber(MvbaSuitCauseNumber, InformationSource.MVBA);
			}
		}
	}
	public interface ICanChangeMvbaAndClientFields : IHaveMvbaAndClientFields
	{
        string EnterprisePropertyAccountId { get; }
        string AccountNumber { get; }
        new LegalInfo LegalInfo { set; }
		void SetSitusAddress([CanBeNull] Address situsAddress, [NotNull] InformationSource situsAddressSource);
		void SetSitusAddress([CanBeNull] Address situsAddress, [CanBeNull] string situsAddressSource);
		void SetBankruptcyCaseNumber([CanBeNull] string bankruptcyCaseNumber, [NotNull] InformationSource bankruptcyCaseNumberSource);
		void SetBankruptcyCaseNumber([CanBeNull] string bankruptcyCaseNumber, [CanBeNull] string bankruptcyCaseNumberSource);
		void SetSuitCauseNumber([CanBeNull] string suitCauseNumber, [NotNull] InformationSource suitCauseNumberSource);
		void SetSuitCauseNumber([CanBeNull] string suitCauseNumber, [CanBeNull] string suitCauseNumberSource);
		void SetJudgmentDate(DateTime? judgmentDate, [NotNull] InformationSource judgmentDateSource);
		void SetJudgmentDate(DateTime? judgmentDate, [CanBeNull] string judgmentDateSource);

		new Owner TaxRollOwner { get; set; }
		new Owner MvbaOwner { get; set; }
        [NotNull]
		new List<PropertyAccountHistory> History { get; set; }
        [NotNull]
        new List<PropertyAccountHold> Holds { get; set; }
	}

	public interface IHaveMvbaAndClientFields
	{
		Address MvbaSitusAddress{ get; }
		LegalInfo LegalInfo { get; }
		DateTime? MvbaJudgmentDate { get; }
		string SitusAddressSource { get; }
		string MvbaSuitCauseNumber { get; }
		string MvbaBankruptcyCaseNumber { get; }
		Address ClientSitusAddress{ get; }
		DateTime? ClientJudgmentDate { get; }
		string ClientSuitCauseNumber { get; }
		string ClientBankruptcyCaseNumber { get; }
		[CanBeNull]
		string LegalInfoSource { get; }
		[CanBeNull]
		string BankruptcyInformationSource { get; }
		[CanBeNull]
		string SuitInformationSource { get; }
        [NotNull]
		Owner TaxRollOwner { get; }
        [CanBeNull]
		Owner MvbaOwner { get; }
		string Comments { get; }
        [NotNull]
		List<PropertyAccountHistory> History { get; }
        [NotNull]
        List<PropertyAccountHold> Holds { get; }
	}

}
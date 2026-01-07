using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using MvbaMapper;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData.SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.YearTotalsReport;
using SuitSystem.Core.Web.Actions.Mediator;

using TExtensions = MvbaMapper.TExtensions;

namespace SuitSystem.Core.Service.EnterpriseData
{
	public interface IHaveLegalStatusData
	{
		Address GetSitusAddress();
		string GetSuitCauseNumber();
		void SetSuitCauseNumber(string modelSuitCauseNumber, string mvbaKey);
		string GetBankruptcyCaseNumber();
		void SetBankruptcyCaseNumber(string modelBankruptcyCaseNumber, string mvbaDatabaseKey);
		DateTime? GetJudgmentDate();
		void SetJudgmentDate(DateTime? modelJudgmentDate, string mvbaDatabaseKey);
		void SetSitusAddress(Address situsAddress, InformationSource mvba);
		List<PropertyAccountHold> Holds { get; set; }
	}

	public interface IHaveAccountData : IHaveAccountHistory
    {
		string GeoNumber { get; set; }
		string PropertyType { get; set; }
		string LegalDescription { get; set; }
        [CanBeNull]
        Owner MvbaOwner { get; set; }
        [CanBeNull]
        Owner CurrentOwner { get; }
	}

	public interface IHaveAccountHistory
	{
        [NotNull]
		List<PropertyAccountHistory> History { get; set; }
	}

	[RavenDbCollectionName("EnterprisePropertyAccount")]
	public class EnterprisePropertyAccount : IHaveStringId, IEquatable<EnterprisePropertyAccount>, IHaveYearsDue, IHaveBaseTax, IHaveCurrentTotalDue, IHaveNextTotalDue, IBTotalsPropertyAccount, IHaveFieldsThatTheClientDoesNotHave, IHaveSubjurisdictionTotalsAndTotalDue, IHaveTaxRecords, IHaveAccountNumberOwnerNameTotalDue, ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId, IHaveTaxRecordsAndNonClientTaxRecords, IHavePreservableFields, ICanChangeMvbaAndClientFields, IHaveAccountHashes, IHaveLegalStatusData, IHaveAccountData, IHaveAccountNumberAndTaxRecords, ICalculationsUpdatable, IHaveLoadedFromRavenDb
    {
        private static readonly ILog messageProcessorLogger = LogManager.GetLogger(ChatMessageProcessorAppender.ConfigLabel);


        private List<TaxRecord> _taxRecords;
		public string SitusAddressSource { get; private set; }
		[NotNull]
        public string AccountNumber { get; set; } = "";
        public string BankruptcyInformationSource { get; private set; }
		public string BTotalsBucket { get; set; }
		public string ClientBankruptcyCaseNumber { get; private set; }
		public DateTime? ClientJudgmentDate { get; private set; }
		[CanBeNull]
		public string ClientSuitCauseNumber { get; private set; }
		public decimal CurrentDelinquentBaseTax
		{
			get { return TaxRecords.Where(y => y.IsCurrentDelinquent).Sum(y => y.BaseTax); }
		}

		public decimal CurrentDelinquentTotalDue
		{
			get { return TaxRecords.Where(y => y.IsCurrentDelinquent).Sum(y => y.CurrentTotalDue); }
		}

		[NotNull]
		public List<int> CurrentDelinquentYearsDue
		{
			get { return TaxRecords.Where(y => y.IsCurrentDelinquent).Select(y => y.TaxYear).Distinct().ToList(); }
		}
		public DateTime? CurrentDueDate => TaxRecords.FirstOrDefault()?.CurrentDueDate;
		// note: order matters for deserialization, MvbaOwner must be physically before CurrentOwner in the file
        public Owner MvbaOwner { get; set; }
        // note: order matters for deserialization, TaxRollOwner must be physically before CurrentOwner in the file
        // ReSharper disable once NotNullMemberIsNotInitialized
        public Owner TaxRollOwner
        {
            get => _taxRollOwner ?? (_taxRollOwner = new Owner());
            set => _taxRollOwner = value;
        }
        [NotNull]
        public Owner CurrentOwner => MvbaOwner ?? TaxRollOwner;
		public decimal CurrentWorkableBaseTax
		{
			get { return TaxRecords.Where(y => y.CurrentFeeDue > 0M).Sum(y => y.BaseTax); }
		}
		public decimal CurrentWorkableDelinquentBaseTax
		{
			get { return TaxRecords.Where(y => y.IsCurrentDelinquent && y.CurrentFeeDue > 0M).Sum(y => y.BaseTax); }
		}
		public decimal CurrentWorkableDelinquentTotalDue
		{
			get { return TaxRecords.Where(y => y.IsCurrentDelinquent && y.CurrentFeeDue > 0M).Sum(y => y.CurrentTotalDue); }
		}
		[NotNull]
		public List<int> CurrentWorkableDelinquentYearsDue
		{
			get { return TaxRecords.Where(y => y.IsCurrentDelinquent && y.CurrentFeeDue > 0M).Select(y => y.TaxYear).Distinct().ToList(); }
		}
		public decimal CurrentWorkableTotalDue
		{
			get { return TaxRecords.Where(y => y.CurrentFeeDue > 0M).Sum(y => y.CurrentTotalDue); }
		}
		[NotNull]
		public List<int> CurrentWorkableYearsDue
		{
			get { return TaxRecords.Where(y => y.CurrentFeeDue > 0M).Select(y => y.TaxYear).Distinct().ToList(); }
		}

        [CanBeNull]
        public DateTime? DateFiled
		{
			get
			{
				if (History.Count == 0)
				{
					return null;
				}

				if (string.IsNullOrEmpty(GetSuitCauseNumber()))
				{
					return null;
				}

				// ReSharper disable once AssignNullToNotNullAttribute
				var suitFiled = History
					.Where(x => !string.IsNullOrEmpty(x.Description))
					.OrderByDescending(x => x.EventDate)
					.FirstOrDefault(x => x.Description?.StartsWith("Suit Filed", StringComparison.CurrentCultureIgnoreCase) ?? false);

                return suitFiled?.EventDate;
			}
		}
		public string GeoNumber { get; set; }

		public int Hash => GetHashCode();
		public bool HasValidOwnerName => CurrentOwner.Name?.Equals("UNK", StringComparison.CurrentCultureIgnoreCase) == false && !CurrentOwner.Name.Equals("EXEMPT", StringComparison.CurrentCultureIgnoreCase) && !CurrentOwner.Name.Equals("ZZZ UNKNOWN OWNER", StringComparison.CurrentCultureIgnoreCase) && !CurrentOwner.Name.Equals("RECORD OWNER", StringComparison.CurrentCultureIgnoreCase) && !CurrentOwner.Name.Equals("UNRENDERED", StringComparison.CurrentCultureIgnoreCase) && !CurrentOwner.Name.StartsWith("BLANK NAME FIELD", StringComparison.CurrentCultureIgnoreCase) && !CurrentOwner.Name.StartsWith("UNKNOWN", StringComparison.CurrentCultureIgnoreCase) && CurrentOwner.Address?.IsValid == true;
		public int HistoryHash => PropertyAccount.GetHistoryHash(History);
		[NotNull]
		public List<string> HoldKeys
		{
			get { return Holds.Select(x => x.HoldKey).ToList(); }
		}

		public int HoldsHash => PropertyAccount.GetHoldsHash(Holds);

		/// <summary>
		/// ignored by ravendb serialization but not by ours
		/// </summary>
		[JsonIgnore]
		public string HashString
		{
			get
			{
				var hashTaxRecords = new List<TaxRecord>();
				hashTaxRecords.AddRange(TaxRecords);
				if (!(NonClientTaxRecords is null))
				{
					hashTaxRecords.AddRange(NonClientTaxRecords);
				}

				return PropertyAccount.GetHashString(AccountNumber, GeoNumber, MvbaJudgmentDate, 
					ClientJudgmentDate, 
					LegalDescription, LegalInfo, LegalInfoSource, 
					TaxRollOwner, PropertyType, MvbaSitusAddress, ClientSitusAddress,
					SitusAddressSource, hashTaxRecords, JurisdictionKey, 
					EnterprisePropertyAccountId, MvbaBankruptcyCaseNumber, 
					ClientBankruptcyCaseNumber, BankruptcyInformationSource, MvbaOwner, 
					MvbaSuitCauseNumber, ClientSuitCauseNumber, SuitInformationSource);
			}
		}

		public IEnumerable<Tuple<string, string, string>> GetHashFieldValuesInOrder()
		{
			var hashTaxRecords = new List<TaxRecord>();
			hashTaxRecords.AddRange(TaxRecords);
			if (!(NonClientTaxRecords is null))
			{
				hashTaxRecords.AddRange(NonClientTaxRecords);
			}

			return PropertyAccount.GetHashFieldValuesInOrder(AccountNumber,
				GeoNumber,
				MvbaJudgmentDate,
				ClientJudgmentDate,
				LegalDescription,
				LegalInfo,
				LegalInfoSource,
				TaxRollOwner,
				PropertyType,
				MvbaSitusAddress,
				ClientSitusAddress,
				SitusAddressSource,
				hashTaxRecords,
				JurisdictionKey,
				EnterprisePropertyAccountId,
				MvbaBankruptcyCaseNumber,
				ClientBankruptcyCaseNumber,
				BankruptcyInformationSource,
				MvbaOwner,
				MvbaSuitCauseNumber,
				ClientSuitCauseNumber,
				SuitInformationSource);
		}

		public bool IsCurrentDelinquent
		{
			get { return TaxRecords.Any(x => x.IsCurrentDelinquent); }
		}
		public bool IsNextDelinquent
		{
			get { return TaxRecords.Any(x => x.IsNextDelinquent); }
		}
		public bool IsQuarterPayAccount
		{
			get
			{
				if (!TaxRecords.Any())
				{
					return false;
				}

				return TaxRecords.Any(x => x.PaidIndicator == PaidIndicatorType.Quarter.Key);
			}
		}

		public bool IsQuarterPayCurrentYearAccount
		{
			get
			{
				if (!TaxRecords.Any())
				{
					return false;
				}

				var currentDate = IoCUtility.GetInstance<IMediator>().CurrentDate();
				var currentTaxYear = currentDate.GetCurrentTaxYear();
				return TaxRecords
					.Where(x => x.TaxYear == currentTaxYear)
					.Any(x => x.PaidIndicator == PaidIndicatorType.Quarter.Key);
			}
		}

		public string JurisdictionKey { get; set; }
		public string LegalDescription { get; set; }
		public string MvbaBankruptcyCaseNumber { get; private set; }
		public DateTime? MvbaJudgmentDate { get; private set; }
		public string MvbaSuitCauseNumber { get; private set; }

		public decimal NextDelinquentBaseTax
		{
			get { return TaxRecords.Where(y => y.IsNextDelinquent).Sum(y => y.BaseTax); }
		}

		public decimal NextDelinquentTotalDue
		{
			get { return TaxRecords.Where(y => y.IsNextDelinquent).Sum(y => y.NextTotalDue); }
		}

		[NotNull]
		public List<int> NextDelinquentYearsDue
		{
			get { return TaxRecords.Where(y => y.IsNextDelinquent).Select(y => y.TaxYear).Distinct().ToList(); }
		}
		public DateTime? NextDueDate => TaxRecords.FirstOrDefault()?.NextDueDate;
		public decimal NextWorkableBaseTax
		{
			get { return TaxRecords.Where(y => y.NextFeeDue > 0M).Sum(y => y.BaseTax); }
		}
		public decimal NextWorkableDelinquentBaseTax
		{
			get { return TaxRecords.Where(y => y.IsNextDelinquent && y.NextFeeDue > 0M).Sum(y => y.BaseTax); }
		}
		public decimal NextWorkableDelinquentTotalDue
		{
			get { return TaxRecords.Where(y => y.IsNextDelinquent && y.NextFeeDue > 0M).Sum(y => y.NextTotalDue); }
		}
		[NotNull]
		public List<int> NextWorkableDelinquentYearsDue
		{
			get { return TaxRecords.Where(y => y.IsNextDelinquent && y.NextFeeDue > 0M).Select(y => y.TaxYear).Distinct().ToList(); }
		}
		public decimal NextWorkableTotalDue
		{
			get { return TaxRecords.Where(y => y.NextFeeDue > 0M).Sum(y => y.NextTotalDue); }
		}
		[NotNull]
		public List<int> NextWorkableYearsDue
		{
			get { return TaxRecords.Where(y => y.NextFeeDue > 0M).Select(y => y.TaxYear).Distinct().ToList(); }
		}
		[CanBeNull]
        public Address OwnerAddress => CurrentOwner.Address;
		[NotNull]
        public string OwnerKey => CurrentOwner.Key;
		[CanBeNull]
        public string OwnerName => CurrentOwner.Name;
		/// <summary>
		/// when the account was added or last changed as part of the dataload process
		/// </summary>
		public DateTime? LastUpdatedByClient { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string PreservedDueTo { get; set; }
		public DateTime? DateRemovedByClient { get; set; }
		public bool HasCauseNumber => !string.IsNullOrEmpty(GetSuitCauseNumber());
        [NotNull]
        // ReSharper disable once AssignNullToNotNullAttribute
        public string PropertyType { get; set; } = null;
		public DateTime? ReturnDate => CurrentOwner.Address?.ReturnDate;
		public Address SitusAddressForIndex => GetSitusAddress();

		[NotNull]
		public List<string> SubjurisdictionKeys
		{
			get { return TaxRecords.Select(x => x.SubjurisdictionKey).Distinct().ToList(); }
		}
		[NotNull]
		public List<string> SubjurisdictionKeysWithCurrentDelinquentTaxes
		{
			get { return TaxRecords.Where(x => x.IsCurrentDelinquent).Select(x => x.SubjurisdictionKey).Distinct().ToList(); }
		}
		[NotNull]
		public List<string> SubjurisdictionKeysWithCurrentWorkingTotalDue
		{
			get { return TaxRecords.Where(x => x.CurrentFeeDue > 0M).GroupBy(x => x.SubjurisdictionKey).Select(x => x.Key).Distinct().ToList(); }
		}
		[NotNull]
		public List<string> SubjurisdictionKeysWithNextDelinquentTaxes
		{
			get { return TaxRecords.Where(x => x.IsNextDelinquent).Select(x => x.SubjurisdictionKey).Distinct().ToList(); }
		}
		[NotNull]
		public List<string> SubjurisdictionKeysWithNextWorkingTotalDue
		{
			get { return TaxRecords.Where(x => x.NextFeeDue > 0M).GroupBy(x => x.SubjurisdictionKey).Select(x => x.Key).Distinct().ToList(); }
		}
		[NotNull]
		public List<string> SubjurisdictionKeysWithNonZeroCurrentTotalDue
		{
			get { return TaxRecords.Where(y => y.CurrentTotalDue > 0M).Select(x => x.SubjurisdictionKey).Distinct().ToList(); }
		}
		[NotNull]
		public List<string> SubjurisdictionKeysWithNonZeroNextTotalDue
		{
			get { return TaxRecords.Where(y => y.NextTotalDue > 0M).Select(x => x.SubjurisdictionKey).Distinct().ToList(); }
		}
		// ReSharper disable once MemberCanBePrivate.Global
		public string SuitInformationSource { get; set; }
		public string BankruptcyCaseNumberForIndex => GetBankruptcyCaseNumber();

        [NotNull]
        public List<PropertyAccountHold> Holds
        {
            get => _holds ?? (_holds = new List<PropertyAccountHold>());
            set => _holds = value;
        } 

        public DateTime? JudgmentDateForIndex => GetJudgmentDate();

		public string SuitCauseNumberForIndex => GetSuitCauseNumber();

        public List<TaxRecord> TaxRecords
		{
			get => _taxRecords ?? (_taxRecords = new List<TaxRecord>());
			set => _taxRecords = value;
		}

		public bool Equals(EnterprisePropertyAccount @new)
		{
			if (@new is null)
			{
				return false;
			}

			// simple objects
			if (AccountNumber != @new.AccountNumber ||
			    OwnerName != @new.OwnerName ||
			    MvbaBankruptcyCaseNumber != @new.MvbaBankruptcyCaseNumber ||
			    ClientBankruptcyCaseNumber != @new.ClientBankruptcyCaseNumber ||
			    BankruptcyInformationSource != @new.BankruptcyInformationSource ||
			    Comments != @new.Comments ||
			    GeoNumber != @new.GeoNumber ||
			    MvbaJudgmentDate != @new.MvbaJudgmentDate ||
			    ClientJudgmentDate != @new.ClientJudgmentDate ||
			    LegalDescription != @new.LegalDescription ||
			    LegalInfoSource != @new.LegalInfoSource ||
			    PropertyType != @new.PropertyType ||
			    MvbaSuitCauseNumber != @new.MvbaSuitCauseNumber ||
			    ClientSuitCauseNumber != @new.ClientSuitCauseNumber ||
			    SuitInformationSource != @new.SuitInformationSource ||
			    SitusAddressSource != @new.SitusAddressSource)
			{
				return false;
			}

			// collections have stuff or not
			if ((History.Count == 0) != (@new.History.Count == 0) ||
			    (Holds.Count == 0) != (@new.Holds.Count == 0) ||
			    (TaxRecords.Count == 0) != (@new.TaxRecords.Count == 0) ||
			    LegalInfo is null != @new.LegalInfo is null)
			{
				return false;
			}

			if (LegalInfo?.Equals(@new.LegalInfo) == false)
			{
				return false;
			}

			// collections have same counts
			if (History.Count != @new.History.Count ||
			    Holds.Count != @new.Holds.Count ||
			    TaxRecords.Count != @new.TaxRecords.Count)
			{
				return false;
			}

			// Addresses exist or not
			if (MvbaOwner is null != @new.MvbaOwner is null ||
			    MvbaSitusAddress is null != @new.MvbaSitusAddress is null ||
			    ClientSitusAddress is null != @new.ClientSitusAddress is null)
			{
				return false;
			}

			// addresses have same data
			if (!(MvbaOwner is null) && !(@new.MvbaOwner is null))
			{
				if (MvbaOwner.Name != @new.MvbaOwner.Name)
				{
					return false;
				}

				var hasAddress = !(MvbaOwner.Address is null);
				var otherHasAddress = !(@new.MvbaOwner.Address is null);
				if (hasAddress != otherHasAddress)
				{
					return false;
				}

				// alphabetical
				if (hasAddress)
				{
					if (MvbaOwner.Address.AddressType != @new.MvbaOwner.Address.AddressType ||
					    MvbaOwner.Address.CareOf != @new.MvbaOwner.Address.CareOf ||
					    MvbaOwner.Address.City != @new.MvbaOwner.Address.City ||
					    MvbaOwner.Address.EffectiveDate != @new.MvbaOwner.Address.EffectiveDate ||
					    MvbaOwner.Address.ReturnDate != @new.MvbaOwner.Address.ReturnDate ||
					    MvbaOwner.Address.State != @new.MvbaOwner.Address.State ||
					    MvbaOwner.Address.Street != @new.MvbaOwner.Address.Street ||
					    MvbaOwner.Address.ZipCode != @new.MvbaOwner.Address.ZipCode ||
					    MvbaOwner.Address.ZipPlus != @new.MvbaOwner.Address.ZipPlus)
					{
						return false;
					}
				}
			}

			{
				if (TaxRollOwner.Name != @new.TaxRollOwner.Name)
				{
					return false;
				}

				var hasAddress = !(TaxRollOwner.Address is null);
				var otherHasAddress = !(@new.TaxRollOwner.Address is null);
				if (hasAddress != otherHasAddress)
				{
					return false;
				}

				// alphabetical
				if (hasAddress)
				{
					if (TaxRollOwner.Address.AddressType != @new.TaxRollOwner.Address.AddressType ||
					    TaxRollOwner.Address.CareOf != @new.TaxRollOwner.Address.CareOf ||
					    TaxRollOwner.Address.City != @new.TaxRollOwner.Address.City ||
					    TaxRollOwner.Address.EffectiveDate != @new.TaxRollOwner.Address.EffectiveDate ||
					    TaxRollOwner.Address.ReturnDate != @new.TaxRollOwner.Address.ReturnDate ||
					    TaxRollOwner.Address.State != @new.TaxRollOwner.Address.State ||
					    TaxRollOwner.Address.Street != @new.TaxRollOwner.Address.Street ||
					    TaxRollOwner.Address.ZipCode != @new.TaxRollOwner.Address.ZipCode ||
					    TaxRollOwner.Address.ZipPlus != @new.TaxRollOwner.Address.ZipPlus)
					{
						return false;
					}
				}
			}

			var mvbaSitusAddress = MvbaSitusAddress;
			if (!(mvbaSitusAddress is null))
			{
				// alphabetical
				// ReSharper disable once PossibleNullReferenceException
				var newMvbaSitusAddress = @new.MvbaSitusAddress;
				if (newMvbaSitusAddress is null)
				{
					return false;
				}
				if (mvbaSitusAddress.AddressType != newMvbaSitusAddress.AddressType ||
				    mvbaSitusAddress.CareOf != newMvbaSitusAddress.CareOf ||
				    mvbaSitusAddress.City != newMvbaSitusAddress.City ||
				    mvbaSitusAddress.EffectiveDate != newMvbaSitusAddress.EffectiveDate ||
				    mvbaSitusAddress.ReturnDate != newMvbaSitusAddress.ReturnDate ||
				    mvbaSitusAddress.State != newMvbaSitusAddress.State ||
				    mvbaSitusAddress.Street != newMvbaSitusAddress.Street ||
				    mvbaSitusAddress.ZipCode != newMvbaSitusAddress.ZipCode ||
				    mvbaSitusAddress.ZipPlus != newMvbaSitusAddress.ZipPlus)
				{
					return false;
				}
			}

			var clientSitusAddress = ClientSitusAddress;
			if (!(clientSitusAddress is null))
			{
				// alphabetical
				// ReSharper disable once PossibleNullReferenceException
				var newClientSitusAddress = @new.ClientSitusAddress;
				if (newClientSitusAddress is null)
				{
					return false;
				}
				if (clientSitusAddress.AddressType != newClientSitusAddress.AddressType ||
				    clientSitusAddress.CareOf != newClientSitusAddress.CareOf ||
				    clientSitusAddress.City != newClientSitusAddress.City ||
				    clientSitusAddress.EffectiveDate != newClientSitusAddress.EffectiveDate ||
				    clientSitusAddress.ReturnDate != newClientSitusAddress.ReturnDate ||
				    clientSitusAddress.State != newClientSitusAddress.State ||
				    clientSitusAddress.Street != newClientSitusAddress.Street ||
				    clientSitusAddress.ZipCode != newClientSitusAddress.ZipCode ||
				    clientSitusAddress.ZipPlus != newClientSitusAddress.ZipPlus)
				{
					return false;
				}
			}

			// collections have same contents
			{
				// ReSharper disable once PossibleInvalidOperationException
				if (History.Synchronize(@new.History,
					x => x.EventDate.Value,
					(prevHist, newHist) =>
					{
						// alphabetical
						if (prevHist.CreateDate != newHist.CreateDate ||
						    prevHist.DeletedDate != newHist.DeletedDate ||
						    prevHist.Description != newHist.Description ||
						    prevHist.TypeCode != newHist.TypeCode)
						{
							return false;
						}

						return true;
					}).Any(x => x.Status != SynchronizationStatus.Unchanged))
				{
					return false;
				}
			}

			if (!(Holds is null))
			{
				// ReSharper disable once PossibleInvalidOperationException
				if (Holds.Synchronize(@new.Holds,
					x => x.Date,
					(prevHold, newHold) =>
					{
						// alphabetical
						if (prevHold.AlteringUser != newHold.AlteringUser ||
						    prevHold.Date != newHold.Date ||
						    prevHold.HoldKey != newHold.HoldKey)
						{
							return false;
						}

						return true;
					}).Any(x => x.Status != SynchronizationStatus.Unchanged))
				{
					return false;
				}
			}

			// ReSharper disable once PossibleInvalidOperationException
			if (TaxRecords.Synchronize(@new.TaxRecords,
				x => x.Key,
				(prevTaxRec, newTaxRec) =>
				{
					// alphabetical
					if (prevTaxRec.BaseTax != newTaxRec.BaseTax ||
					    prevTaxRec.CancelIndicator != newTaxRec.CancelIndicator ||
					    prevTaxRec.DelinquencyDate != newTaxRec.DelinquencyDate ||
					    prevTaxRec.InterestSinkingTax != newTaxRec.InterestSinkingTax ||
					    prevTaxRec.MaintenanceOperationsTax != newTaxRec.MaintenanceOperationsTax ||
					    prevTaxRec.PaidIndicator != newTaxRec.PaidIndicator ||
					    prevTaxRec.RollbackIndicator != newTaxRec.RollbackIndicator ||
					    prevTaxRec.SubjurisdictionKey != newTaxRec.SubjurisdictionKey ||
					    prevTaxRec.CurrentDueDate != newTaxRec.CurrentDueDate ||
					    prevTaxRec.CurrentPenaltyDue != newTaxRec.CurrentPenaltyDue ||
					    prevTaxRec.CurrentInterestDue != newTaxRec.CurrentInterestDue ||
					    prevTaxRec.CurrentFeeSource != newTaxRec.CurrentFeeSource ||
					    prevTaxRec.CurrentFeeDue != newTaxRec.CurrentFeeDue ||
					    prevTaxRec.CurrentTotalDue != newTaxRec.CurrentTotalDue ||
					    prevTaxRec.NextDueDate != newTaxRec.NextDueDate ||
					    prevTaxRec.NextPenaltyDue != newTaxRec.NextPenaltyDue ||
					    prevTaxRec.NextInterestDue != newTaxRec.NextInterestDue ||
					    prevTaxRec.NextFeeSource != newTaxRec.NextFeeSource ||
					    prevTaxRec.NextFeeDue != newTaxRec.NextFeeDue ||
					    prevTaxRec.NextTotalDue != newTaxRec.NextTotalDue ||
					    prevTaxRec.TaxYear != newTaxRec.TaxYear)
					{
						return false;
					}

					return true;
				}).Any(x => x.Status != SynchronizationStatus.Unchanged))
			{
				return false;
			}

			return true;
		}

		public decimal BaseTax
		{
			get { return TaxRecords.Sum(x => x.BaseTax); }
		}
		private decimal? _currentTotalDue;
		public decimal CurrentTotalDue
		{
			get
			{
				if (_currentTotalDue is null)
				{
					_currentTotalDue = TaxRecords.Sum(x => x.CurrentTotalDue);
				}

				return _currentTotalDue.Value;
			}
			set => _currentTotalDue = value;
		}

		public void ResetCurrentTotalDue()
		{
			_currentTotalDue = null;
		}

        /// <summary>
        /// Should be referred to as Dataload Account Id in user facing messages.
        /// </summary>
        [CanBeNull]
        public string EnterprisePropertyAccountId { get; set; }
		private decimal? _nextTotalDue;
        [CanBeNull]
        private List<PropertyAccountHold> _holds;
        private List<PropertyAccountHistory> _history;
        [CanBeNull]
        private Owner _taxRollOwner;
        public decimal NextTotalDue
		{
			get
			{
				if (_nextTotalDue is null)
				{
					_nextTotalDue = TaxRecords.Sum(x => x.NextTotalDue);
				}

				return _nextTotalDue.Value;
			}
			set => _nextTotalDue = value;
		}

		public void ResetNextTotalDue()
		{
			_nextTotalDue = null;
		}

		public Address MvbaSitusAddress { get; private set; }
		public Address ClientSitusAddress { get; private set; }

		public Address GetSitusAddress()
		{
			return SitusAddressSource == InformationSource.TaxOfficeKey ? ClientSitusAddress : MvbaSitusAddress;
		}

		public void SetSitusAddress(Address situsAddress, InformationSource situsAddressSource)
		{
			SetSitusAddress(situsAddress, situsAddressSource.Key);
		}

		public void SetSitusAddress(Address situsAddress, string situsAddressSource)
		{
			SetSitusAddressInternal(situsAddress, situsAddressSource);
		}

		private void SetSitusAddressInternal(Address situsAddress, string situsAddressSource)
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

		public string GetBankruptcyCaseNumber()
		{
			return BankruptcyInformationSource == InformationSource.TaxOfficeKey ? ClientBankruptcyCaseNumber : MvbaBankruptcyCaseNumber;
		}

		public DateTime? GetJudgmentDate()
		{
			return SuitInformationSource == InformationSource.TaxOfficeKey ? ClientJudgmentDate : MvbaJudgmentDate;
		}

		public string GetSuitCauseNumber()
		{
			return SuitInformationSource == InformationSource.TaxOfficeKey ? ClientSuitCauseNumber : MvbaSuitCauseNumber;
		}

		public string Id
        {
            get
            {
                EnsureHasEnterprisePropertyAccountId();
                return EnterprisePropertyAccountId.ToFullyQualifiedRavenDbId<EnterprisePropertyAccount>();
            }
        }
        [NotNull]
		public IList<SubjurisdictionTotal> SubjurisdictionTotals
		{
			get
			{
				return TaxRecords
					.GroupBy(x => x.SubjurisdictionKey)
					.Select(GetSubjurisdictionTotal)
					.ToList();
			}
		}

        internal static SubjurisdictionTotal GetSubjurisdictionTotal(IGrouping<string, TaxRecord> x)
        {
            var currentDelinquentTaxRecords = x.Where(y => y.IsCurrentDelinquent).ToList();
            var currentWorkableDelinquentTaxRecords = currentDelinquentTaxRecords.Where(y => y.CurrentFeeDue > 0M).ToList();
            var nextDelinquentTaxRecords = x.Where(y => y.IsNextDelinquent).ToList();
            var nextWorkableDelinquentTaxRecords = nextDelinquentTaxRecords.Where(y => y.NextFeeDue > 0M).ToList();
            var currentFeeDueTaxRecords = x.Where(y => y.CurrentFeeDue > 0M).ToList();
            var nextFeeDueTaxRecords = x.Where(y => y.NextFeeDue > 0M).ToList();
            return new SubjurisdictionTotal
            {
                SubjurisdictionKey = x.Key,
                YearsDue = x.Select(y => y.TaxYear).Distinct().ToList(),
                CurrentDelinquentYearsDue = currentDelinquentTaxRecords.Select(y => y.TaxYear).Distinct().ToList(),
                CurrentWorkableYearsDue = currentFeeDueTaxRecords.Select(y => y.TaxYear).Distinct().ToList(),
                CurrentWorkableDelinquentYearsDue = currentWorkableDelinquentTaxRecords.Select(y => y.TaxYear).Distinct().ToList(),
                NextDelinquentYearsDue = nextDelinquentTaxRecords.Select(y => y.TaxYear).ToList(),
                NextWorkableYearsDue = nextFeeDueTaxRecords.Select(y => y.TaxYear).ToList(),
                NextWorkableDelinquentYearsDue = nextWorkableDelinquentTaxRecords.Select(y => y.TaxYear).ToList(),
                BaseTax = x.Sum(y => y.BaseTax),
                CurrentDelinquentBaseTax = currentDelinquentTaxRecords.Sum(y => y.BaseTax),
                CurrentWorkableBaseTax = currentFeeDueTaxRecords.Sum(y => y.BaseTax),
                CurrentWorkableDelinquentBaseTax = currentWorkableDelinquentTaxRecords.Sum(y => y.BaseTax),
                NextDelinquentBaseTax = nextDelinquentTaxRecords.Sum(y => y.BaseTax),
                NextWorkableBaseTax = nextFeeDueTaxRecords.Sum(y => y.BaseTax),
                NextWorkableDelinquentBaseTax = nextWorkableDelinquentTaxRecords.Sum(y => y.BaseTax),
                CurrentDueDate = x.FirstOrDefault()?.CurrentDueDate,
                CurrentTotalDue = x.Sum(y => y.CurrentTotalDue),
                CurrentDelinquentTotalDue = currentDelinquentTaxRecords.Sum(y => y.CurrentTotalDue),
                CurrentWorkableTotalDue = currentFeeDueTaxRecords.Sum(y => y.CurrentTotalDue),
                CurrentWorkableDelinquentTotalDue = currentWorkableDelinquentTaxRecords.Sum(y => y.CurrentTotalDue),
                NextDueDate = x.FirstOrDefault()?.NextDueDate,
                NextTotalDue = x.Sum(y => y.NextTotalDue),
                NextDelinquentTotalDue = nextDelinquentTaxRecords.Sum(y => y.NextTotalDue),
                NextWorkableTotalDue = nextFeeDueTaxRecords.Sum(y => y.NextTotalDue),
                NextWorkableDelinquentTotalDue = nextWorkableDelinquentTaxRecords.Sum(y => y.NextTotalDue)
            };
        }

        public void EliminatedBy(string reason)
        {
            Log?.AppendLine(AccountNumber + " eliminated - " + reason);
        }

		[JsonIgnore]
		public decimal TotalDue { get; set; }

		[CanBeNull]
		public List<TaxRecord> NonClientTaxRecords { get; set; }

		[NotNull]
		public List<int> YearsDue
		{
			get { return TaxRecords.Select(y => y.TaxYear).Distinct().ToList(); }
		}
		[NotNull]
		public List<int> RealPropertyTypeYearsDue => PropertyType == PropertyAccountType.Real.Key ? TaxRecords.Select(y => y.TaxYear).Distinct().ToList() : new List<int>();
		[NotNull]
		public List<int> PersonalPropertyTypeYearsDue => PropertyType == PropertyAccountType.Personal.Key ? TaxRecords.Select(y => y.TaxYear).Distinct().ToList() : new List<int>();
		[NotNull]
		public List<int> MobileHomePropertyTypeYearsDue => PropertyType == PropertyAccountType.MobileHome.Key ? TaxRecords.Select(y => y.TaxYear).Distinct().ToList() : new List<int>();
		[NotNull]
		public List<int> UnknownPropertyTypeYearsDue => PropertyType == PropertyAccountType.Unknown.Key ? TaxRecords.Select(y => y.TaxYear).Distinct().ToList() : new List<int>();
		[NotNull]
		public List<int> OtherPropertyTypeYearsDue => PropertyType == PropertyAccountType.Other.Key ? TaxRecords.Select(y => y.TaxYear).Distinct().ToList() : new List<int>();
		[NotNull]
		public List<int> OilPropertyTypeYearsDue => PropertyType == PropertyAccountType.Oil.Key ? TaxRecords.Select(y => y.TaxYear).Distinct().ToList() : new List<int>();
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
        [NotNull]
        public List<PropertyAccountHistory> History
        {
            get => _history ?? (_history = new List<PropertyAccountHistory>());
            set => _history = value;
        }
        public LegalInfo LegalInfo { get; set; }

		/// <summary>
		/// type: InformationSource
		/// </summary>
		// ReSharper disable once UnusedAutoPropertyAccessor.Local
		public string LegalInfoSource { get; private set; }

		public static string CreateEnterprisePropertyAccountId(string jurisdictionKey, string accountNumber)
		{
			return new EnterprisePropertyAccountId(jurisdictionKey, accountNumber).ToString();
		}
		public void EnsureHasEnterprisePropertyAccountId(bool useRandomIfNew=false)
		{
            if (!(EnterprisePropertyAccountId is null))
            {
                return;
            }
            if (((IHaveLoadedFromRavenDb)this).IsLoadedFromRavenDb || !useRandomIfNew)
            {
                // was loaded from ravendb but doesn't have EnterprisePropertyAccountId, 
                // so EnterprisePropertyAccountId should be legacy version
                EnterprisePropertyAccountId = CreateEnterprisePropertyAccountId(JurisdictionKey, AccountNumber);
            }
            else
            {
                // new object, use random identifier
                EnterprisePropertyAccountId = IoCUtility.GetInstance<IMediator>().Send(new GetNewEnterprisePropertyAccountControlNumber.Request()).Result;
            }
		}
		
		/// <summary>
		/// ignored by ravendb serialization but not by ours
		/// </summary>
		[JsonIgnore]
		public StringBuilder Log { get; set; }
		public decimal ThirdTotalDue { get; set; }
        public bool HasMvbaOwner => !(MvbaOwner is null);

        public override int GetHashCode()
		{
			var hashTaxRecords = new List<TaxRecord>();
			hashTaxRecords.AddRange(TaxRecords);
			if (!(NonClientTaxRecords is null))
			{
				hashTaxRecords.AddRange(NonClientTaxRecords);
			}

			return PropertyAccount.GetHash(AccountNumber, GeoNumber, MvbaJudgmentDate, 
				ClientJudgmentDate, 
				LegalDescription, LegalInfo, LegalInfoSource, 
				TaxRollOwner, PropertyType, MvbaSitusAddress, ClientSitusAddress, 
				SitusAddressSource, hashTaxRecords, JurisdictionKey, 
				EnterprisePropertyAccountId, MvbaBankruptcyCaseNumber, 
				ClientBankruptcyCaseNumber, BankruptcyInformationSource, MvbaOwner, 
				MvbaSuitCauseNumber, ClientSuitCauseNumber, SuitInformationSource);
		}


		public void SetBankruptcyCaseNumber(string bankruptcyCaseNumber, InformationSource bankruptcyCaseNumberSource)
		{
			SetBankruptcyCaseNumber(bankruptcyCaseNumber, bankruptcyCaseNumberSource.Key);
		}

		public void SetBankruptcyCaseNumber(string bankruptcyCaseNumber, string bankruptcyCaseNumberSource)
		{
			SetBankruptcyCaseNumberInternal(bankruptcyCaseNumber, bankruptcyCaseNumberSource);
		}

		private void SetBankruptcyCaseNumberInternal(string bankruptcyCaseNumber, string bankruptcyCaseNumberSource)
		{
			var newValue = bankruptcyCaseNumber?.Trim().EmptyToNull();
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
			SetJudgmentDateInternal(judgmentDate, judgmentDateSource);
		}

		private void SetJudgmentDateInternal(DateTime? judgmentDate, string judgmentDateSource)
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

		public void SetSuitCauseNumber(string suitCauseNumber, InformationSource suitCauseNumberSource)
		{
			SetSuitCauseNumber(suitCauseNumber, suitCauseNumberSource.Key);
		}

		public void SetSuitCauseNumber(string suitCauseNumber, string suitCauseNumberSource)
		{
			SetSuitCauseNumberInternal(suitCauseNumber, suitCauseNumberSource);
		}

		private void SetSuitCauseNumberInternal(string suitCauseNumber, string suitCauseNumberSource)
		{
			var newValue = suitCauseNumber?.Trim().EmptyToNull();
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

		public TDestination MapTo<TDestination>(params Expression<Func<TDestination, object>>[] propertiesToIgnore)
			where TDestination : class, new()
		{
			var namesOfPropertiesToIgnore = propertiesToIgnore.Select(Reflection.GetPropertyName).ToHashSet();
			var result = TExtensions.MapTo(this, propertiesToIgnore); // don't change the original's calculations BUGZ 44663

			// ReSharper disable once IdentifierTypo
			if (result is ICanChangeMvbaAndClientFields macf)
			{
				MapMvbaAndClientFields(namesOfPropertiesToIgnore, macf);
				return result;
			}

			var properties = typeof(TDestination).GetProperties(BindingFlags.Instance|BindingFlags.Public);
			var property = properties.FirstOrDefault(x => x.Name == "BankruptcyCaseNumber");
			if (!(property is null) && !namesOfPropertiesToIgnore.Contains(property.Name) && property.PropertyType == typeof(string))
			{
				property.SetValue(result, GetBankruptcyCaseNumber());
			}

			property = properties.FirstOrDefault(x => x.Name == "JudgmentDate");
			if (!(property is null) && !namesOfPropertiesToIgnore.Contains(property.Name) && property.PropertyType == typeof(DateTime?))
			{
				property.SetValue(result, GetJudgmentDate());
			}

			property = properties.FirstOrDefault(x => x.Name == nameof(LegalInfo));
			if (!(property is null) && !namesOfPropertiesToIgnore.Contains(property.Name) && property.PropertyType == typeof(LegalInfo))
			{
				property.SetValue(result, LegalInfo);
			}
			
			property = properties.FirstOrDefault(x => x.Name == "SitusAddress");
			if (!(property is null) && !namesOfPropertiesToIgnore.Contains(property.Name) && property.PropertyType == typeof(Address))
			{
				property.SetValue(result, GetSitusAddress());
			}

			property = properties.FirstOrDefault(x => x.Name == "SuitCauseNumber");
			if (!(property is null) && !namesOfPropertiesToIgnore.Contains(property.Name) && property.PropertyType == typeof(string))
			{
				property.SetValue(result, GetSuitCauseNumber());
			}

			return result;
		}

		private void MapMvbaAndClientFields(ICollection<string> namesOfPropertiesToIgnore, ICanChangeMvbaAndClientFields epa)
		{
			if (!namesOfPropertiesToIgnore.Contains("BankruptcyCaseNumber"))
			{
				epa.SetBankruptcyCaseNumber(ClientBankruptcyCaseNumber, InformationSource.TaxOffice);
				if (!(MvbaBankruptcyCaseNumber is null) || !(BankruptcyInformationSource is null) && BankruptcyInformationSource != InformationSource.TaxOfficeKey)
				{
                    messageProcessorLogger.Info("EnterprisePropertyAccount.MapMvbaAndClientFields updated MvbaBankruptcyCaseNumber on account " + epa.EnterprisePropertyAccountId + " to " + MvbaBankruptcyCaseNumber);
                    epa.SetBankruptcyCaseNumber(MvbaBankruptcyCaseNumber, InformationSource.MVBA);
				}
			}

			if (!namesOfPropertiesToIgnore.Contains("JudgmentDate"))
			{
				epa.SetJudgmentDate(ClientJudgmentDate, InformationSource.TaxOffice);
				if (MvbaJudgmentDate.HasValue || !(SuitInformationSource is null) && SuitInformationSource != InformationSource.TaxOfficeKey)
				{
                    messageProcessorLogger.Info("EnterprisePropertyAccount.MapMvbaAndClientFields updated MvbaJudgmentDate on account " + epa.EnterprisePropertyAccountId + " to " + MvbaJudgmentDate);

                    epa.SetJudgmentDate(MvbaJudgmentDate, InformationSource.MVBA);
				}
			}

			if (!namesOfPropertiesToIgnore.Contains(nameof(LegalInfo)))
			{
				epa.LegalInfo = LegalInfo;
			}

			if (!namesOfPropertiesToIgnore.Contains("SitusAddress"))
			{
				epa.SetSitusAddress(ClientSitusAddress, InformationSource.TaxOffice);
				if (!(MvbaSitusAddress is null))
				{
					epa.SetSitusAddress(MvbaSitusAddress, InformationSource.MVBA);
				}
			}

			if (!namesOfPropertiesToIgnore.Contains("SuitCauseNumber"))
			{
				epa.SetSuitCauseNumber(ClientSuitCauseNumber, InformationSource.TaxOffice);
				if (!(MvbaSuitCauseNumber is null) || !(SuitInformationSource is null) && SuitInformationSource != InformationSource.TaxOfficeKey)
				{
                    messageProcessorLogger.Info("EnterprisePropertyAccount.MapMvbaAndClientFields updated MvbaSuitCauseNumber on account " + epa.EnterprisePropertyAccountId + " to " + MvbaSuitCauseNumber);

                    epa.SetSuitCauseNumber(MvbaSuitCauseNumber, InformationSource.MVBA);
				}
			}
		}

        /// <summary>
        /// set if this object was loaded from ravendb
        /// </summary>
        [JsonIgnore]
        bool IHaveLoadedFromRavenDb.IsLoadedFromRavenDb { get; set; }
        public DateTime? DateAdded { get; set; } // can be null on historical accounts
    }

    public interface IHaveLoadedFromRavenDb
    {
        bool IsLoadedFromRavenDb { get; set; }
    }
}
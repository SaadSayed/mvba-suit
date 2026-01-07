using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;

// ReSharper disable RedundantCast
namespace SuitSystem.Core.Persistence.RavenDb
{
	public interface IPropertyAccountIndex
	{
	}

	public class PropertyAccountIndex : AbstractIndexCreationTask<EnterprisePropertyAccount, PropertyAccountRow>, IPropertyAccountIndex
	{
		public PropertyAccountIndex()
		{
			Map = propertyAccounts =>
				from propertyAccount in propertyAccounts
				select new PropertyAccountRow
				{
					Id = propertyAccount.Id,
					AccountNumber = propertyAccount.AccountNumber,
					AnalyzedAccountNumber = propertyAccount.AccountNumber,
					OwnerKey = propertyAccount.OwnerKey,
					OwnerName = propertyAccount.OwnerName,
					HasValidOwnerName = propertyAccount.HasValidOwnerName,
					AnalyzedOwnerName = propertyAccount.OwnerName + (null == propertyAccount.OwnerAddress ? "" : " " + propertyAccount.OwnerAddress.CareOf),
					GeoNumber = propertyAccount.GeoNumber,
					BankruptcyCaseNumber = propertyAccount.BankruptcyCaseNumberForIndex,
					SuitCauseNumber = propertyAccount.SuitCauseNumberForIndex, 
					JudgmentDate = propertyAccount.JudgmentDateForIndex,
					HasTaxRecordsDueAfterJudgmentDate = propertyAccount.TaxRecords != null && // *** do not replace != with is check here
					                                    propertyAccount.JudgmentDateForIndex != null && // *** do not replace != with is check here
					                                    propertyAccount.TaxRecords.Any(x => x.DelinquencyDate > propertyAccount.JudgmentDateForIndex),
					PropertyType = propertyAccount.PropertyType,
					ReturnDate = propertyAccount.ReturnDate,
					SubjurisdictionKeys = propertyAccount.SubjurisdictionKeys,
					SubjurisdictionKeysWithNonZeroCurrentTotalDue = propertyAccount.SubjurisdictionKeysWithNonZeroCurrentTotalDue,
					SubjurisdictionKeysWithNonZeroNextTotalDue = propertyAccount.SubjurisdictionKeysWithNonZeroNextTotalDue,
					SubjurisdictionKeysWithCurrentWorkingTotalDue = propertyAccount.SubjurisdictionKeysWithCurrentWorkingTotalDue,
					SubjurisdictionKeysWithNextWorkingTotalDue = propertyAccount.SubjurisdictionKeysWithNextWorkingTotalDue,
					SubjurisdictionKeysWithCurrentDelinquentTaxes = propertyAccount.SubjurisdictionKeysWithCurrentDelinquentTaxes,
					SubjurisdictionKeysWithNextDelinquentTaxes = propertyAccount.SubjurisdictionKeysWithNextDelinquentTaxes,
					IsCurrentDelinquent = propertyAccount.IsCurrentDelinquent,
					IsNextDelinquent = propertyAccount.IsNextDelinquent,
					JurisdictionKey = propertyAccount.JurisdictionKey,
					BaseTax = propertyAccount.BaseTax,
					CurrentWorkableBaseTax = propertyAccount.CurrentWorkableBaseTax,
					NextWorkableBaseTax = propertyAccount.NextWorkableBaseTax,
					YearsDue = propertyAccount.YearsDue,
					CurrentTotalDue = propertyAccount.CurrentTotalDue,
					CurrentDelinquentTotalDue = propertyAccount.CurrentDelinquentTotalDue,
					CurrentWorkableTotalDue = propertyAccount.CurrentWorkableTotalDue,
					CurrentWorkableDelinquentTotalDue = propertyAccount.CurrentWorkableDelinquentTotalDue,
					NextTotalDue = propertyAccount.NextTotalDue,
					NextDelinquentTotalDue = propertyAccount.NextDelinquentTotalDue,
					NextWorkableTotalDue = propertyAccount.NextWorkableTotalDue,
					NextWorkableDelinquentTotalDue = propertyAccount.NextWorkableDelinquentTotalDue,
					EnterprisePropertyAccountId = propertyAccount.EnterprisePropertyAccountId,
					HoldKeys = propertyAccount.HoldKeys,
					IsQuarterPayCurrentYearAccount = propertyAccount.IsQuarterPayCurrentYearAccount,
                    HasMvbaOwner = propertyAccount.MvbaOwner != null, // *** do not replace != with is check here
                    LastModified = MetadataFor(propertyAccount).Value<DateTime>("Last-Modified")
				};

            Index(x => x.LastModified, FieldIndexing.Search);
            Index(x => x.ReturnDate, FieldIndexing.Search);
			Index(x => x.AnalyzedOwnerName, FieldIndexing.Search);
			Index(x => x.AnalyzedAccountNumber, FieldIndexing.Search);
			Index(x => x.GeoNumber, FieldIndexing.Search);
			Index(x => x.HoldKeys, FieldIndexing.Exact);
			Index(x => x.JurisdictionKey, FieldIndexing.Exact);
			Index(x => x.SubjurisdictionKeys, FieldIndexing.Search);
			Index(x => x.SubjurisdictionKeysWithCurrentDelinquentTaxes, FieldIndexing.Search);
			Index(x => x.SubjurisdictionKeysWithNextDelinquentTaxes, FieldIndexing.Search);
			Index(x => x.SubjurisdictionKeysWithNextWorkingTotalDue, FieldIndexing.Search);
			Index(x => x.SubjurisdictionKeysWithCurrentWorkingTotalDue, FieldIndexing.Search);
			Index(x => x.SubjurisdictionKeysWithNonZeroCurrentTotalDue, FieldIndexing.Search);
			Index(x => x.SubjurisdictionKeysWithNonZeroNextTotalDue, FieldIndexing.Search);
            Index(x => x.OwnerKey, FieldIndexing.Exact);
            Index(x => x.HasTaxRecordsDueAfterJudgmentDate, FieldIndexing.Search);
            Index(x => x.HasMvbaOwner, FieldIndexing.Search);
        }

		public static IEnumerable<PropertyAccountRowWithFilterLog> Convert(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, StringBuilder messageLog=null)
		{
			// this is copied from above but with "LastModified = this.MetadataFor(propertyAccount).Value<DateTime>("Last-Modified")" removed
			return enterprisePropertyAccounts.Select(propertyAccount=>new PropertyAccountRowWithFilterLog
				{
					Id = propertyAccount.Id,
					AccountNumber = propertyAccount.AccountNumber,
					AnalyzedAccountNumber = propertyAccount.AccountNumber,
					OwnerKey = propertyAccount.OwnerKey,
					OwnerName = propertyAccount.OwnerName,
					HasValidOwnerName = propertyAccount.HasValidOwnerName,
					AnalyzedOwnerName = propertyAccount.OwnerName,
					GeoNumber = propertyAccount.GeoNumber,
					BankruptcyCaseNumber = propertyAccount.GetBankruptcyCaseNumber(),
					SuitCauseNumber = propertyAccount.GetSuitCauseNumber(), 
					JudgmentDate = propertyAccount.GetJudgmentDate(),
					HasTaxRecordsDueAfterJudgmentDate = propertyAccount.JudgmentDateForIndex != null && // *** do not replace != with is check here
					                                    propertyAccount.TaxRecords.Any(x => x.DelinquencyDate > propertyAccount.JudgmentDateForIndex),
					PropertyType = propertyAccount.PropertyType,
					ReturnDate = propertyAccount.ReturnDate,
					SubjurisdictionKeys = propertyAccount.SubjurisdictionKeys,
					SubjurisdictionKeysWithNonZeroCurrentTotalDue = propertyAccount.SubjurisdictionKeysWithNonZeroCurrentTotalDue,
					SubjurisdictionKeysWithNonZeroNextTotalDue = propertyAccount.SubjurisdictionKeysWithNonZeroNextTotalDue,
					SubjurisdictionKeysWithCurrentWorkingTotalDue = propertyAccount.SubjurisdictionKeysWithCurrentWorkingTotalDue,
					SubjurisdictionKeysWithNextWorkingTotalDue = propertyAccount.SubjurisdictionKeysWithNextWorkingTotalDue,
					SubjurisdictionKeysWithCurrentDelinquentTaxes = propertyAccount.SubjurisdictionKeysWithCurrentDelinquentTaxes,
					SubjurisdictionKeysWithNextDelinquentTaxes = propertyAccount.SubjurisdictionKeysWithNextDelinquentTaxes,
					IsCurrentDelinquent = propertyAccount.IsCurrentDelinquent,
					IsNextDelinquent = propertyAccount.IsNextDelinquent,
					JurisdictionKey = propertyAccount.JurisdictionKey,
					BaseTax = propertyAccount.BaseTax,
					CurrentWorkableBaseTax = propertyAccount.CurrentWorkableBaseTax,
					NextWorkableBaseTax = propertyAccount.NextWorkableBaseTax,
					YearsDue = propertyAccount.YearsDue,
					CurrentTotalDue = propertyAccount.CurrentTotalDue,
					CurrentDelinquentTotalDue = propertyAccount.CurrentDelinquentTotalDue,
					CurrentWorkableTotalDue = propertyAccount.CurrentWorkableTotalDue,
					CurrentWorkableDelinquentTotalDue = propertyAccount.CurrentWorkableDelinquentTotalDue,
					NextTotalDue = propertyAccount.NextTotalDue,
					NextDelinquentTotalDue = propertyAccount.NextDelinquentTotalDue,
					NextWorkableTotalDue = propertyAccount.NextWorkableTotalDue,
					NextWorkableDelinquentTotalDue = propertyAccount.NextWorkableDelinquentTotalDue,
					EnterprisePropertyAccountId = propertyAccount.EnterprisePropertyAccountId,
					HoldKeys = propertyAccount.HoldKeys,
					IsQuarterPayCurrentYearAccount = propertyAccount.IsQuarterPayCurrentYearAccount,
					Log = messageLog
				});
		}
	}

	public class OneOffPropertyAccountIndex : AbstractIndexCreationTask<OneOffEnterprisePropertyAccount, PropertyAccountRow>, IPropertyAccountIndex
	{
		public OneOffPropertyAccountIndex()
		{
			Map = propertyAccounts =>
				from propertyAccount in propertyAccounts
				select new PropertyAccountRow
				{
					Id = propertyAccount.Id,
					AccountNumber = propertyAccount.AccountNumber,
					AnalyzedAccountNumber = propertyAccount.AccountNumber,
					OwnerKey = propertyAccount.OwnerKey,
					OwnerName = propertyAccount.OwnerName,
					HasValidOwnerName = propertyAccount.HasValidOwnerName,
					AnalyzedOwnerName = propertyAccount.OwnerName + (null == propertyAccount.OwnerAddress ? "" : " " + propertyAccount.OwnerAddress.CareOf),
                    GeoNumber = propertyAccount.GeoNumber,
					BankruptcyCaseNumber = propertyAccount.BankruptcyCaseNumberForIndex,
					SuitCauseNumber = propertyAccount.SuitCauseNumberForIndex, 
					JudgmentDate = propertyAccount.JudgmentDateForIndex,
					HasTaxRecordsDueAfterJudgmentDate = propertyAccount.TaxRecords != null &&  // *** do not replace != with is check here
					                                    propertyAccount.JudgmentDateForIndex != null &&  // *** do not replace != with is check here
					                                    propertyAccount.TaxRecords.Any(x => x.DelinquencyDate > propertyAccount.JudgmentDateForIndex),
					PropertyType = propertyAccount.PropertyType,
					ReturnDate = propertyAccount.ReturnDate,
					SubjurisdictionKeys = propertyAccount.SubjurisdictionKeys,
					SubjurisdictionKeysWithNonZeroCurrentTotalDue = propertyAccount.SubjurisdictionKeysWithNonZeroCurrentTotalDue,
					SubjurisdictionKeysWithNonZeroNextTotalDue = propertyAccount.SubjurisdictionKeysWithNonZeroNextTotalDue,
					SubjurisdictionKeysWithCurrentWorkingTotalDue = propertyAccount.SubjurisdictionKeysWithCurrentWorkingTotalDue,
					SubjurisdictionKeysWithNextWorkingTotalDue = propertyAccount.SubjurisdictionKeysWithNextWorkingTotalDue,
					SubjurisdictionKeysWithCurrentDelinquentTaxes = propertyAccount.SubjurisdictionKeysWithCurrentDelinquentTaxes,
					SubjurisdictionKeysWithNextDelinquentTaxes = propertyAccount.SubjurisdictionKeysWithNextDelinquentTaxes,
					IsCurrentDelinquent = propertyAccount.IsCurrentDelinquent,
					IsNextDelinquent = propertyAccount.IsNextDelinquent,
					JurisdictionKey = propertyAccount.JurisdictionKey,
					BaseTax = propertyAccount.BaseTax,
					CurrentWorkableBaseTax = propertyAccount.CurrentWorkableBaseTax,
					NextWorkableBaseTax = propertyAccount.NextWorkableBaseTax,
					YearsDue = propertyAccount.YearsDue,
					CurrentTotalDue = propertyAccount.CurrentTotalDue,
					CurrentDelinquentTotalDue = propertyAccount.CurrentDelinquentTotalDue,
					CurrentWorkableTotalDue = propertyAccount.CurrentWorkableTotalDue,
					CurrentWorkableDelinquentTotalDue = propertyAccount.CurrentWorkableDelinquentTotalDue,
					NextTotalDue = propertyAccount.NextTotalDue,
					NextDelinquentTotalDue = propertyAccount.NextDelinquentTotalDue,
					NextWorkableTotalDue = propertyAccount.NextWorkableTotalDue,
					NextWorkableDelinquentTotalDue = propertyAccount.NextWorkableDelinquentTotalDue,
					EnterprisePropertyAccountId = propertyAccount.EnterprisePropertyAccountId,
					HoldKeys = propertyAccount.HoldKeys,
					IsQuarterPayCurrentYearAccount = propertyAccount.IsQuarterPayCurrentYearAccount,
					LastModified = MetadataFor(propertyAccount).Value<DateTime>("Last-Modified")
				};

			Index(x => x.LastModified, FieldIndexing.Search);
			Index(x => x.JurisdictionKey, FieldIndexing.Exact);
			Index(x => x.ReturnDate, FieldIndexing.Search);
			Index(x => x.AnalyzedOwnerName, FieldIndexing.Search);
			Index(x => x.AnalyzedAccountNumber, FieldIndexing.Search);
			Index(x => x.GeoNumber, FieldIndexing.Search);
			Index(x => x.HoldKeys, FieldIndexing.Exact);
			Index(x => x.SubjurisdictionKeys, FieldIndexing.Search);
			Index(x => x.SubjurisdictionKeysWithCurrentDelinquentTaxes, FieldIndexing.Search);
			Index(x => x.SubjurisdictionKeysWithNextDelinquentTaxes, FieldIndexing.Search);
			Index(x => x.SubjurisdictionKeysWithNextWorkingTotalDue, FieldIndexing.Search);
			Index(x => x.SubjurisdictionKeysWithCurrentWorkingTotalDue, FieldIndexing.Search);
			Index(x => x.SubjurisdictionKeysWithNonZeroCurrentTotalDue, FieldIndexing.Search);
			Index(x => x.SubjurisdictionKeysWithNonZeroNextTotalDue, FieldIndexing.Search);
			Index(x => x.OwnerKey, FieldIndexing.Exact);
			Index(x => x.HasTaxRecordsDueAfterJudgmentDate, FieldIndexing.Search);
            // ------------ this is OneOffPropertyAccountIndex
        }
    }


	/// <summary>
	/// do not add fields unless they are directly used in querying the index.
	/// report/display data should come from the original EnterprisePropertyAccount
	/// the goal is to keep the index small
	/// </summary>
	public class PropertyAccountRow : IHaveYearsDue, IHaveBaseTax, IHaveLastModified
	{
        private DateTime? _returnDate;
        private DateTime? _judgmentDate;
        private DateTime _lastModified;
        public string OwnerKey { get; set; } // used
		public string OwnerName { get; set; } // used
		public string AnalyzedOwnerName { get; set; } // used
		public string AccountNumber { get; set; } // used
		public string AnalyzedAccountNumber { get; set; } // used
		public string BankruptcyCaseNumber { get; set; } // used
		public string GeoNumber { get; set; } // used
		public string JurisdictionKey { get; set; } // used
		public string EnterprisePropertyAccountId { get; set; }
		public string SuitCauseNumber { get; set; } // used
		public string PropertyType { get; set; } // used
		[CanBeNull]
		public List<string> HoldKeys { get; set; } // used
        public DateTime? ReturnDate
        {
            get => _returnDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
            set => _returnDate = value;
        } // used
        public List<string> SubjurisdictionKeys { get; set; } // used
		public List<string> SubjurisdictionKeysWithCurrentWorkingTotalDue { get; set; } // used
		public List<string> SubjurisdictionKeysWithNextWorkingTotalDue { get; set; } // used
		public List<string> SubjurisdictionKeysWithNonZeroCurrentTotalDue { get; set; } // used
		public List<string> SubjurisdictionKeysWithCurrentDelinquentTaxes { get; set; } // used
		public List<string> SubjurisdictionKeysWithNextDelinquentTaxes { get; set; } // used
		public List<string> SubjurisdictionKeysWithNonZeroNextTotalDue { get; set; } // used
		public bool IsCurrentDelinquent { get; set; } // used
		public bool IsNextDelinquent { get; set; } // used
        public DateTime? JudgmentDate
        {
            get => _judgmentDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
            set => _judgmentDate = value;
        } // used

        public decimal CurrentWorkableBaseTax { get; set; } // used

		public decimal NextWorkableBaseTax { get; set; } // used
		public decimal CurrentDelinquentTotalDue { get; set; } // used
		public decimal CurrentWorkableTotalDue { get; set; } // used
		public decimal CurrentWorkableDelinquentTotalDue { get; set; } // used
		public decimal NextDelinquentTotalDue { get; set; } // used
		public decimal NextWorkableTotalDue { get; set; } // used
		public decimal NextWorkableDelinquentTotalDue { get; set; } // used
		public bool HasValidOwnerName { get; set; } // used
		public bool IsQuarterPayCurrentYearAccount { get; set; } // used
		public decimal BaseTax { get; set; } // used

		public decimal CurrentTotalDue { get; set; } // used

		public decimal NextTotalDue { get; set; } // used

		public List<int> YearsDue { get; set; } // used

        public string Id { get; set; } = "";

        public DateTime LastModified
        {
            get => _lastModified.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
            set => _lastModified = value;
        } // used by SaveAndWaitForItemToBeIndexed
        public bool HasTaxRecordsDueAfterJudgmentDate { get; set; } // used when filtering on Judgment hold
        public bool HasMvbaOwner { get; set; }
    }
	public class PropertyAccountRowWithFilterLog : PropertyAccountRow
	{
		[CanBeNull]
        public StringBuilder Log { get; set; }
		public void EliminatedBy(string reason)
        {
            Log?.AppendLine(AccountNumber + " eliminated - " + reason);
        }
	}

	public interface IHaveAccountNumberOwnerNameTotalDue
	{
		string AccountNumber { get; }
		string OwnerName { get; }
		decimal TotalDue { get; }
	}

	public interface IHaveAccountNumberAndTaxRecords
	{
		List<TaxRecord> TaxRecords { get; }
		string EnterprisePropertyAccountId { get; }
		string AccountNumber { get; set; }
	}

	public interface IHaveTaxRecords
	{
		List<TaxRecord> TaxRecords { get; set; }
		void EliminatedBy(string reason);
	}	
	
	public interface IHaveTaxRecordsAndNonClientTaxRecords
	{
		List<TaxRecord> TaxRecords { get; set; }
		List<TaxRecord> NonClientTaxRecords { get; set; }
	}

	public interface IHavePreservableFields
	{
        [NotNull]
        List<TaxRecord> TaxRecords { get; }
        [NotNull]
		List<PropertyAccountHistory> History { get; }
        [NotNull]
        List<PropertyAccountHold> Holds { get; }
		string EnterprisePropertyAccountId { get; }
		string LegalInfoSource { get; }
		string SitusAddressSource { get; }
		string BankruptcyInformationSource { get; }
		string SuitInformationSource { get; }
		string AccountNumber { get; }
		string MvbaSuitCauseNumber { get; }
		DateTime? MvbaJudgmentDate { get; }
		string MvbaBankruptcyCaseNumber { get; }
	}

	public interface IHaveNextTotalDue
	{
		decimal NextTotalDue { get; }
		List<TaxRecord> TaxRecords { get; }
	}

	public interface IHaveCurrentTotalDue
	{
		decimal CurrentTotalDue { get; }
		List<TaxRecord> TaxRecords { get; }
	}

	public interface IHaveBaseTax
	{
		decimal BaseTax { get; }
	}

	public interface IHaveYearsDue
	{
		List<int> YearsDue { get; }
	}


	public interface IHaveAccountHashes
	{
		int Hash { get; }
		int HistoryHash { get; }
		int HoldsHash { get; }
	}
	public interface IHaveSubjurisdictionTotalsAndTotalDue : ICanUpdateTotalDue
	{
		IList<SubjurisdictionTotal> SubjurisdictionTotals { get; }
		void EliminatedBy(string reason);
		[NotNull]
		List<TaxRecord> TaxRecords { get; }
	}

	public interface ICanUpdateTotalDue
	{
		/// <summary>
		/// used for filtering, not stored in RavenDB
		/// </summary>
		decimal TotalDue { get; set; }
	}

	// ReSharper disable once IdentifierTypo
	public interface ICalculationsUpdatable : ICanUpdateTotalDue, IHaveInfoToCalculateTaxes
	{

	}
}
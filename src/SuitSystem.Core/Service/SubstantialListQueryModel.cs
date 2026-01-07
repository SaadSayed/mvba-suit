using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using Newtonsoft.Json;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Service
{
    [Serializable]
    public class SubstantialListQueryModel : IRangeQueryModel
    {
        public SubstantialListQueryModel()
        {
            // alphabetical
            AccountsToIgnore = new List<string>();
            AccountsWithNoAttorneyFees = Option_IncludeExclude.Include;
            Bankruptcies = Option_IncludeExcludeOnly.Include;
            CanceledTaxRecords = Option_IncludeExclude.Include;
            ExcludedHoldKeys = new List<string>();
            HalfPays = Option_IncludeExcludeOnly.Include;
            HalfPayType = AccountsOrTaxRecords.Accounts;
            InsolventTaxRecords = Option_IncludeExcludeOnly.Include;
            InvalidNames = Option_IncludeExclude.Include;
            Judgments = Option_IncludeExcludeOnly.Include;
            Jurisdictions = new List<string>();
            NonDelinquent = Option_IncludeExclude.Include;
            PageSize = GetMenuModel.PageSize;
            PaidTaxRecords = Option_IncludeExclude.Include;
            PropertyTypes = PropertyAccountType.GetAll().Select(x => x.Key).ToList();
            QuarterPayCurrentYearAccounts = Option_IncludeExcludeOnly.Include;
            QuarterPays = Option_IncludeExcludeOnly.Include;
            QuarterPayType = AccountsOrTaxRecords.Accounts;
            RequireExcludeAccountsSubjurisdictionKeys = new List<string>();
            RequireExcludeAccountsWithSelectedSubjurisdictions = Option_IncludeExcludeOnly.Include; // safe for substantial list searches
            RequiredHoldKeys = new List<string>();
            Returns = Option_IncludeExcludeOnly.Include;
            SortBy = Option_SortBy.Name;
            SubjurisdictionKeys = new List<string>();
            Suits = Option_IncludeExcludeOnly.Include;
            ZeroDueAccounts = Option_IncludeExclude.Include;
            // alphabetical
        }

        public IList<string> AccountsToIgnore { get; set; }

        public AccountsOrTaxRecords QuarterPayType { get; set; }

        public AccountsOrTaxRecords HalfPayType { get; set; }

        public Option_IncludeExcludeOnly Returns { get; set; }
        public Option_IncludeExclude AccountsWithNoAttorneyFees { get; set; }
        public Option_IncludeExcludeOnly Bankruptcies { get; set; }
        public Option_IncludeExcludeOnly Suits { get; set; }
        public Option_IncludeExcludeOnly Judgments { get; set; }
        public string FilterByHold { get; set; }
        public string FilterByPropertyType { get; set; }
        public string FilterBySubjurisdictionKey { get; set; }
        public List<string> ExcludedHoldKeys { get; set; }
        [JsonIgnore]
        public Jurisdiction Jurisdiction { get; set; }
        public Option_IncludeExclude NonDelinquent { get; set; }
        /// <summary>
        /// 0-based
        /// </summary>
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        [NotNull]
        public List<string> PropertyTypes { get; set; }
        public int? YearRangeFrom { get; set; }
        public int? YearRangeTo { get; set; }
        public int CurrentYear { get; set; }
        public TaxYearFilterType TaxRecordFilterType { get; set; }
        public bool ReportByAccountNumber { get; set; }
        public bool SelectSubjurisdictions { get; set; }
        public Option_SortBy SortBy { get; set; }
        public List<string> SubjurisdictionKeys { get; set; }
        public string OwnerKey { get; set; }
        public int? MustOweIn { get; set; }
        public int? CannotOweAnyTaxesBefore { get; set; }
        public int? CannotOweAnyTaxesAfter { get; set; }
        public int? MostRecentTaxesMustBeAfter { get; set; }
        public int? RealPropertyTypeCannotOweAnyTaxesBefore { get; set; }
        public int? RealPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
        public int? PersonalPropertyTypeCannotOweAnyTaxesBefore { get; set; }
        public int? PersonalPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
        public int? OilPropertyTypeCannotOweAnyTaxesBefore { get; set; }
        public int? OilPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
        public int? OtherPropertyTypeCannotOweAnyTaxesBefore { get; set; }
        public int? OtherPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
        public int? UnknownPropertyTypeCannotOweAnyTaxesBefore { get; set; }
        public int? UnknownPropertyTypeMostRecentTaxesMustBeAfter { get; set; }
        public int? MobileHomePropertyTypeCannotOweAnyTaxesBefore { get; set; }
        public int? MobileHomePropertyTypeMostRecentTaxesMustBeAfter { get; set; }
        public Option_IncludeExclude InvalidNames { get; set; }
        public Option_IncludeExcludeOnly QuarterPayCurrentYearAccounts { get; set; }
        public Option_IncludeExcludeOnly HalfPays { get; set; }
        public Option_IncludeExcludeOnly QuarterPays { get; set; }
        public Option_IncludeExcludeOnly InsolventTaxRecords { get; set; }
        public Option_IncludeExclude CanceledTaxRecords { get; set; }
        public Option_IncludeExclude PaidTaxRecords { get; set; }
        public int? CannotOweIn { get; set; }
        public int? MustOweTaxesBefore { get; set; }
        public string SearchName { get; set; }
        public string SearchAccountNumber { get; set; }
        public string SearchGeoNumber { get; set; }
        public List<string> Jurisdictions { get; set; }
        public int? TaxYearFrom { get; set; }
        public int? TaxYearTo { get; set; }
        public List<string> RequiredHoldKeys { get; set; }
        public int? TaxCalculationMonth { get; set; }
        public int? TaxCalculationYear { get; set; }
        public bool CalculateTaxesForCurrentMonth => CurrentDate.Year == TaxCalculationYear && CurrentDate.Month == TaxCalculationMonth;
        public bool CalculateTaxesForNextMonth
        {
            get
            {
                var nextMonth = new DateTime(CurrentDate.Year, CurrentDate.Month, 1).AddMonths(1);
                return nextMonth.Year == TaxCalculationYear && nextMonth.Month == TaxCalculationMonth;
            }
        }
        public DateTime CurrentDate { get; set; }
        public IList<string> RequireExcludeAccountsSubjurisdictionKeys { get; set; }
        public Option_IncludeExcludeOnly RequireExcludeAccountsWithSelectedSubjurisdictions { get; set; }
        public AmountType AmountType { get; set; }
        public Option_IncludeExclude ZeroDueAccounts { get; set; }
        public decimal? AmountDueRangeFrom { get; set; }
        public decimal? AmountDueRangeTo { get; set; }

        public bool FilterByTaxYear()
        {
            return !(TaxYearFrom is null) || !(TaxYearTo is null);
        }
    }

    public interface IRangeQueryModel
    {
        [CanBeNull]
        AmountType AmountType { get; }
        decimal? AmountDueRangeFrom { get; }
        decimal? AmountDueRangeTo { get; }

        Option_IncludeExclude ZeroDueAccounts { get; }
    }
}
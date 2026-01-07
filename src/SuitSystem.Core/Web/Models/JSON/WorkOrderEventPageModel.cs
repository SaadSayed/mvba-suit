using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface, TsIgnoreBase]
    public class WorkOrderEventPageModel //: IHaveSharedLetterTemplateFields
    {
        public string CalculationYear { get; set; }
        public string CalculationMonth { get; set; }

        public bool CorrectionNotice { get; set; }
        public string LetterTemplate { get; set; }
        public IList<KeyAndDescriptionReactModel> PropertyTypes { get; set; } = new List<KeyAndDescriptionReactModel>();
        public KeyAndDescriptionReactModel Returns { get; set; }
        public bool IncludeInvalidNames { get; set; }
        public bool IncludeBankruptcyAccounts { get; set; }
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel ActiveSuits { get; set; } = new KeyAndDescriptionReactModel("","");
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Judgments { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel HalfPayInclude { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel HalfPayType { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel QuarterPayInclude { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel QuarterPayType { get; set; } = new KeyAndDescriptionReactModel("", "");
        public string Insolvent { get; set; }
        public string Canceled { get; set; }
        public string JurisdictionCode { get; set; }
        public string Paid { get; set; }
        public bool NonDelinquentTaxRecords { get; set; }
        public bool NotSubjectToAttorneyFees { get; set; }
        public IList<KeyAndDescriptionReactModel> RequireExcludeAccountsSubjurisdictions { get; set; } = new List<KeyAndDescriptionReactModel>();
        [TsNull, CanBeNull]
        public string TaxAmountGreaterThan { get; set; }
        public bool SpecificYearSelection { get; set; }
        [TsNull, CanBeNull]
        public string MaxAccounts { get; set; }
        [TsNull, CanBeNull]
        public KeyAndDescriptionReactModel TaxYearFilterType { get; set; }
        [TsNull, CanBeNull]
        public KeyAndDescriptionReactModel CurrentYearRequirement { get; set; }
        [TsNull, CanBeNull]
        public KeyAndDescriptionReactModel PriorYearRequirement { get; set; }
        [TsNull, CanBeNull]
        public string TaxYearBegin { get; set; }
        [TsNull, CanBeNull]
        public string TaxYearEnd { get; set; }
        public IList<string> Subjurisdictions { get; set; } = new List<string>();
        public IList<string> Holds { get; set; } = new List<string>();
        [TsNull, CanBeNull]
        public string TaxCodeDate { get; set; }
        public string LetterDate { get; set; }
        public string NumberOfMonths { get; set; }
        public string JurisdictionName { get; set; }
        public string RunType { get; set; }
        public string WorkOrderNumber { get; set; }
        public string Operator { get; set; }
        public string TransactionDate { get; set; }
        public IList<WorkOrderEventTotalModel> EventTotals { get; set; }
        public KeyAndDescriptionReactModel FilterBySubjurisdiction { get; set; }
        [TsNull, CanBeNull]
        public string TaxCodeYear { get; set; }
        [TsNull, CanBeNull]
        public string JurisdictionLetterDefaultId { get; set; }
        [TsNull, CanBeNull]
        public ReactUsAddressModel ReturnAddress { get; set; }
        [TsNull, CanBeNull]
        public ReactUsAddressModel LetterheadAddress { get; set; }
        [TsNull, CanBeNull]
        public string LetterPhone { get; set; }
        public string LetterName { get; set; }
        public string PayName { get; set; }
        public string PaymentInformation { get; set; }
        public string ElectronicPayment { get; set; }
        public string PayInPerson { get; set; }
        public string SpecialParagraph1 { get; set; }
        public string SpecialParagraph2 { get; set; }
        public string LetterNameSpanish { get; set; }
        public string PaymentInformationSpanish { get; set; }
        public string ElectronicPaymentSpanish { get; set; }
        public string PayInPersonSpanish { get; set; }
        public string SpecialParagraph1Spanish { get; set; }
        public string SpecialParagraph2Spanish { get; set; }
        [TsNull, CanBeNull]
        public string Comments { get; set; }
        public string PropertyCount { get; set; }
        public string LetterCount { get; set; }
        public string TotalBaseTax { get; set; }
        public string TotalCalculatedTax { get; set; }
        public string DataloadEventName { get; set; }
        public string EnvelopeCount { get; set; }
        public string BatchKey { get; set; }
        public IList<MassMailPropertyAccountModel> PropertyAccounts { get; set; }
        [TsNull, CanBeNull]
        public string CannotHaveTaxesBefore { get; set; }
        [TsNull, CanBeNull]
        public string CannotHaveTaxesAfter { get; set; }
        [TsNull, CanBeNull]
        public string MostRecentTaxesAfter { get; set; }
        [TsNull, CanBeNull]
        public string RealTaxBefore { get; set; }
        [TsNull, CanBeNull]
        public string RealTaxAfter { get; set; }
        [TsNull, CanBeNull]
        public string PersonalTaxBefore { get; set; }
        [TsNull, CanBeNull]
        public string PersonalTaxAfter { get; set; }
        [TsNull, CanBeNull]
        public string OilTaxBefore { get; set; }
        [TsNull, CanBeNull]
        public string OilTaxAfter { get; set; }
        [TsNull, CanBeNull]
        public string OtherTaxBefore { get; set; }
        [TsNull, CanBeNull]
        public string OtherTaxAfter { get; set; }
        [TsNull, CanBeNull]
        public string UnknownTaxBefore { get; set; }
        [TsNull, CanBeNull]
        public string UnknownTaxAfter { get; set; }
        [TsNull, CanBeNull]
        public string MobileHomeTaxBefore { get; set; }
        [TsNull, CanBeNull]
        public string MobileHomeTaxAfter { get; set; }
        public string CurrentYear { get; set; }
        public string ContactName { get; set; }
        public string ContactType { get; set; }
        public string ContactPhone { get; set; }
        public string ContactFax { get; set; }
        public string ContactEmail { get; set; }
        public string Id { get; set; }
        [TsNotNull, NotNull]
        public string CutoffDate { get; set; }
        [TsNotNull, NotNull]
        public string DeadlineDate { get; set; }
        [TsNotNull, NotNull]
        public string CurrentTaxYear { get; set; }
    }
}
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Reference;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class WorkOrderSetupModel : IHaveWorkOrderSetupFields, IHavePopulateWorkOrderFields
    {
        public string LetterTemplateName { get; set; }
        public string JurisdictionName { get; set; }
        public string JurisdictionCode { get; set; }
        public string CountyName { get; set; }
        public string CollectorName { get; set; }
        public string BranchOfficeName { get; set; }
        public string FieldOfficeName { get; set; }
        public string SigningAttorneyName { get; set; }
        public string LegalAssistantName { get; set; }
        public string ContactName { get; set; }
        public string ContactType { get; set; }
        public string ContactPhone { get; set; }
        public string ContactFax { get; set; }
        public string ContactEmail { get; set; }
        public string JurisdictionLetterDefaultId { get; set; }
        public RequestUsAddressModel ReturnAddress { get; set; }
        public RequestUsAddressModel LetterheadAddress { get; set; }
        public string LetterPhone { get; set; } = "";
        public IList<string> Subjurisdictions { get; set; }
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
        public string MinimumTaxAmount { get; set; }
        public string RenkimLetterCode { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Digits)]
        public string MaxAccounts { get; set; }
        [TsNull]
        public string TaxYearFilterType { get; set; }
        [TsNull]
        public string TaxYearBegin { get; set; }
        [TsNull]
        public string TaxYearEnd { get; set; }
        public bool SpecificYearSelection { get; set; }
        [TsNull]
        public string PriorYearRequirement { get; set; }
        [TsNull]
        public string CurrentYearRequirement { get; set; }
        [TsNull]
        public string CannotHaveTaxesBefore { get; set; }
        [TsNull]
        public string CannotHaveTaxesAfter { get; set; }
        [TsNull]
        public string MostRecentTaxesAfter { get; set; }
        [TsNotNull]
        public IList<string> PropertyTypes { get; set; } = new List<string>();
        public bool IncludeBankruptcyAccounts { get; set; }
        public string ActiveSuits { get; set; } = "";
        public string Judgments { get; set; } = "";
        [TsNull]
        public string RealTaxBefore { get; set; }
        [TsNull]
        public string RealTaxAfter { get; set; }
        [TsNull]
        public string PersonalTaxBefore { get; set; }
        [TsNull]
        public string PersonalTaxAfter { get; set; }
        [TsNull]
        public string OilTaxBefore { get; set; }
        [TsNull]
        public string OilTaxAfter { get; set; }
        [TsNull]
        public string MobileHomeTaxBefore { get; set; }
        [TsNull]
        public string MobileHomeTaxAfter { get; set; }
        [TsNull]
        public string OtherTaxBefore { get; set; }
        [TsNull]
        public string OtherTaxAfter { get; set; }
        [TsNull]
        public string UnknownTaxBefore { get; set; }
        [TsNull]
        public string UnknownTaxAfter { get; set; }
        [TsNotNull]
        public string HalfPayType { get; set; } = "";
        [TsNotNull]
        public string HalfPayInclude { get; set; } = "";
        [TsNotNull]
        public string QuarterPayType { get; set; } = "";
        [TsNotNull]
        public string QuarterPayInclude { get; set; } = "";
        public bool NonDelinquentTaxRecords { get; set; }
        public bool NotSubjectToAttorneyFees { get; set; }
        public IList<string> Holds { get; set; }

        // setup defaults

        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string CutoffDate { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string DeadlineDate { get; set; }
        public string Returns { get; set; }
        public string CalculationMonth { get; set; } = "";
        public string CalculationYear { get; set; }
        public string NumberOfMonths { get; set; }
        public string CurrentYear { get; set; }
        public string TaxAmountType { get; set; }
        public string TaxAmountGreaterThan { get; set; }
        public string TaxAmountLessThan { get; set; }
        public bool AggregateTaxDueByOwner { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string LetterDate { get; set; }
        public ListModel Dataloads { get; set; }
        public string FilterBySubjurisdiction { get; set; }
        public bool CorrectionNotice { get; set; }
        public string TaxCodeDate { get; set; }
        public string TaxCodeYear { get; set; }
        public IList<string> RequireExcludeAccountsSubjurisdictions { get; set; }
        public bool IncludeInvalidNames { get; set; }
        public string CollectorNameAndTitle { get; set; }
        public string Instructions { get; set; }
        public bool IncludeSpanish { get; set; }
    }

    public interface IHaveWorkOrderSetupFields : IHaveSharedJurisdictionDefaultFields, IHaveSharedLetterTemplateFields
    {
        string MaxAccounts { get; set; }
        RequestUsAddressModel ReturnAddress { get; set; }
        RequestUsAddressModel LetterheadAddress { get; set; }
        string LetterPhone { get; set; }

        IList<string> Subjurisdictions { get; set; }
    }

}
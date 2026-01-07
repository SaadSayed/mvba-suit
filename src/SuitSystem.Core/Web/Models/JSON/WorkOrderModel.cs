using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface, TsIgnoreBase]
    public class WorkOrderModel : IHaveWorkOrderStatusDateFields
    {
        public string CurrentTaxYear { get; set; } // as of when work order was created
        public string Id { get; set; }
        public string JurisdictionLetterDefaultId { get; set; }
        public ReactUsAddressModel ReturnAddress { get; set; }
        public ReactUsAddressModel LetterheadAddress { get; set; }
        [TsNull, CanBeNull]
        public string LetterPhone { get; set; }
        public string LetterName { get; set; }
        public string LetterTemplateName { get; set; }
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
        public string MaxAccounts { get; set; }
        [TsNull, CanBeNull]
        public KeyAndDescriptionReactModel TaxYearFilterType { get; set; }
        [TsNull, CanBeNull]
        public string TaxYearBegin { get; set; }
        [TsNull, CanBeNull]
        public string TaxYearEnd { get; set; }
        public bool SpecificYearSelection { get; set; }
        [TsNull, CanBeNull]
        public KeyAndDescriptionReactModel PriorYearRequirement { get; set; }
        [TsNull, CanBeNull]
        public KeyAndDescriptionReactModel CurrentYearRequirement { get; set; }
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
        public string MobileHomeTaxBefore { get; set; }
        [TsNull, CanBeNull]
        public string MobileHomeTaxAfter { get; set; }
        [TsNull, CanBeNull]
        public string OtherTaxBefore { get; set; }
        [TsNull, CanBeNull]
        public string OtherTaxAfter { get; set; }
        [TsNull, CanBeNull]
        public string UnknownTaxBefore { get; set; }
        [TsNull, CanBeNull]
        public string UnknownTaxAfter { get; set; }
        [TsNotNull]
        public KeyAndDescriptionReactModel HalfPayType { get; set; }
        [TsNotNull]
        public KeyAndDescriptionReactModel Judgments { get; set; }
        [TsNotNull]
        public KeyAndDescriptionReactModel HalfPayInclude { get; set; }
        [TsNotNull]
        public KeyAndDescriptionReactModel QuarterPayType { get; set; }
        [TsNotNull]
        public KeyAndDescriptionReactModel QuarterPayInclude { get; set; }
        public bool NonDelinquentTaxRecords { get; set; }
        public bool NotSubjectToAttorneyFees { get; set; }
        [NotNull]
        public IList<string> Holds { get; set; } = new List<string>();
        [NotNull]
        public IList<KeyAndDescriptionReactModel> PropertyTypes { get; set; } = new List<KeyAndDescriptionReactModel>();
        public bool IncludeBankruptcyAccounts { get; set; }
        [TsNotNull]
        public KeyAndDescriptionReactModel ActiveSuits { get; set; }
        [NotNull]
        public IList<KeyAndDescriptionReactModel> Subjurisdictions { get; set; } = new List<KeyAndDescriptionReactModel>();
        public bool CorrectionNotice { get; set; }
        public string CalculationMonth { get; set; }
        public string CalculationYear { get; set; }
        public string NumberOfMonths { get; set; }
        [TsNull, CanBeNull]
        public string LetterDate { get; set; }
        [TsNull, CanBeNull]
        public string CutoffDate { get; set; }
        [TsNull, CanBeNull]
        public string DeadlineDate { get; set; }
        [TsNull, CanBeNull]
        public string TaxCodeDate { get; set; }
        [TsNull, CanBeNull]
        public string TaxCodeYear { get; set; }
        public KeyAndDescriptionReactModel Returns { get; set; }
        public bool IncludeInvalidNames { get; set; }
        public KeyAndDescriptionReactModel FilterBySubjurisdiction { get; set; }
        [NotNull]
        public IList<KeyAndDescriptionReactModel> RequireExcludeAccountsSubjurisdictions { get; set; } = new List<KeyAndDescriptionReactModel>();
        [TsNull]
        public string UpdateCompleteDate { get; set; }
        [TsNull]
        public string JobCompleteDate { get; set; }
        public KeyAndDescriptionReactModel Jurisdiction { get; set; }
        public KeyAndDescriptionReactModel County { get; set; }
        public string CollectorNameAndTitle { get; set; }
        public KeyAndDescriptionReactModel BranchOffice { get; set; }
        public KeyAndDescriptionReactModel FieldOffice { get; set; }
        public KeyAndDescriptionReactModel SigningAttorney { get; set; }
        public KeyAndDescriptionReactModel LegalAssistant { get; set; }
        public string Instructions { get; set; }
        [TsNull, CanBeNull]
        public string Comments { get; set; }
        [TsNull, CanBeNull]
        public string TaxAmountGreaterThan { get; set; }
        public bool HasFiles { get; set; }
        public string ContactEmail { get; set; }
        [TsNull, CanBeNull]
        public string ContactFax { get; set; }
        public string ContactName { get; set; }
        [TsNull, CanBeNull]
        public string ContactPhone { get; set; }
        public string ContactType { get; set; }
        public IList<WorkOrderEventModel> Events { get; set; } = new List<WorkOrderEventModel>();
        public IList<EventCommentModel> EventComments { get; set; } = new List<EventCommentModel>();
        public string LetterCode { get; set; }

        [TsNull, CanBeNull]
        public string DateMailed { get; set; }
        public bool IncludeSpanish { get; set; }
    }
}
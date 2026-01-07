using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    public interface IHavePopulateLetterTemplateFields : IHaveSharedLetterTemplateFields, IAmValidatable
    {
        [CanBeNull, ValidationType(FieldValidationType.Digits)]
        string MaxAccounts { get; }
        [NotNull]
        string Name { get; }
        [CanBeNull]
        string Description { get; }
        [NotNull]
        string RenkimLetterCode { get; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string TaxCodeYear { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string TaxCodeDate { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string DeadlineDate { get; set; }
        bool CalculateDeadlineDate { get; set; }
        bool IncludeSpanish { get; set; }
    }

    public interface IHaveSharedLetterTemplateFields : IHaveHolds
    {

        [NotNull, ValidationType(typeof(TaxYearFilterType))]
        string TaxYearFilterType { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string TaxYearBegin { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string TaxYearEnd { get; set; }


        bool SpecificYearSelection { get; set; }
        [CanBeNull, ValidationType(typeof(MustMustNotMay))]
        string PriorYearRequirement { get; set; }
        [CanBeNull, ValidationType(typeof(MustMustNotMay))]
        string CurrentYearRequirement { get; set; }


        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string CannotHaveTaxesBefore { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string CannotHaveTaxesAfter { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string MostRecentTaxesAfter { get; set; }


        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string RealTaxBefore { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string RealTaxAfter { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string PersonalTaxBefore { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string PersonalTaxAfter { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string OilTaxBefore { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string OilTaxAfter { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string MobileHomeTaxBefore { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string MobileHomeTaxAfter { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string OtherTaxBefore { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string OtherTaxAfter { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string UnknownTaxBefore { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string UnknownTaxAfter { get; set; }

        [CanBeNull, ValidationType(typeof(PropertyAccountType))]
        IList<string> PropertyTypes { get; set; }
        bool IncludeBankruptcyAccounts { get; set; }

        [NotNull, ValidationType(typeof(IncludeExcludeOnly))]
        string ActiveSuits { get; set; }
        [NotNull, ValidationType(typeof(IncludeExcludeOnly))]
        string Judgments { get; set; }

        [NotNull, ValidationType(typeof(IncludeExcludeOnly))]
        string HalfPayInclude { get; set; }
        [NotNull, ValidationType(typeof(IncludeExcludeOnly))]
        string QuarterPayInclude { get; set; }

        [NotNull, ValidationType(typeof(AccountsOrTaxRecords))]
        string HalfPayType { get; set; }
        [NotNull, ValidationType(typeof(AccountsOrTaxRecords))]
        string QuarterPayType { get; set; }

        bool NonDelinquentTaxRecords { get; set; }
        bool NotSubjectToAttorneyFees { get; set; }
    }
}
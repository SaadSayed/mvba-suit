using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{

    public interface IHaveBankruptcyCaseSearchFieldsAngular : IAmValidatable
    {
        [NotNull, ValidationType(typeof(DocumentType))]
        MultiSelectRequestModelHavingSelectedValuesWithKey ActivityTypes { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string ActivityDateFrom { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string ActivityDateTo { get; }
        [NotNull, ValidationType(typeof(AssetTypeForSearch))]
        IList<SelectedValueWithKeyAndSelected> AssetTypes { get; }
        [NotNull, ValidationType(typeof(BankruptcyStatusType))]
        MultiSelectRequestModelHavingSelectedValuesWithKey BankruptcyStatusTypes { get; }
        [NotNull, ValidationType(typeof(ChapterType))]
        MultiSelectRequestModelHavingSelectedValuesWithKey ChapterTypes { get; }
        [NotNull, ValidationType(typeof(ClaimantType))]
        RadioButtonListRequestModelHavingSelectedKey ClaimantType { get; }
        [NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
        MultiSelectRequestModelHavingSelectedValuesWithKey Claimants { get; }
        [NotNull, ValidationType(typeof(BankruptcyCourt))]
        MultiSelectRequestModelHavingSelectedValuesWithId Courts { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string FilingDateFrom { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string FilingDateTo { get; }
        bool ExcludeCasesWithNoAccounts { get; }
        int PageNumber { get; }
        int PageSize { get; }
        [NotNull, ValidationType(typeof(BankruptcySearchSortBy))]
        RadioButtonListRequestModelHavingSelectedKey SortBy { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string StatusDateFrom { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string StatusDateTo { get; }
    }
    public interface IHaveBankruptcyCaseSearchFieldsReact : IAmValidatable
    {
        [NotNull, ValidationType(typeof(DocumentType))]
        IList<string> ActivityTypes { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string ActivityDateFrom { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string ActivityDateTo { get; }
        [NotNull, ValidationType(typeof(AssetTypeForSearch))]
        IList<string> AssetTypes { get; }
        [NotNull, ValidationType(typeof(BankruptcyStatusType))]
        IList<string> BankruptcyStatusTypes { get; }
        [NotNull, ValidationType(typeof(ChapterType))]
        IList<string> ChapterTypes { get; }
        [NotNull, ValidationType(typeof(ClaimantType))]
        string ClaimantType { get; }
        [NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
        IList<string> Claimants { get; }
        [NotNull, ValidationType(typeof(BankruptcyCourt))]
        IList<string> Courts { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string FilingDateFrom { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string FilingDateTo { get; }
        bool ExcludeCasesWithNoAccounts { get; }
        int PageNumber { get; } // 1 based
        int PageSize { get; }
        [NotNull, ValidationType(typeof(BankruptcySearchSortBy))]
        string SortBy { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string StatusDateFrom { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string StatusDateTo { get; }
    }
}
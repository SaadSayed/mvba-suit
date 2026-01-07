using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{

    public interface IHavePopulateSaleFields : IAmValidatable
    {
        [CanBeNull, ValidationType(typeof(WorkingSet)), ValidationReplaceZeroValueWithNull]
        WorkingSetDetailsComponentModel WorkingSet { get; }
        [CanBeNull, ValidationType(typeof(Newspaper)), ValidationReplaceZeroValueWithNull]
        DropDownListRequestModelHavingSelectedValueWithId Newspaper { get; }
        [NotNull, ValidationType(typeof(LawOfficer))]
        DropDownListRequestModelHavingSelectedValueWithId SaleOfficer { get; }
        bool IsOnline { get; }
        [CanBeNull, ValidationType(FieldValidationType.Digits), ValidationReplaceZeroValueWithNull]
        DropDownListRequestModelHavingSelectedValueWithId IssueDay { get; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string IssueYear { get; }
        [CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
        DropDownListRequestModelHavingSelectedValueWithId IssueMonth { get; }
        [CanBeNull, ValidationType(FieldValidationType.Digits), ValidationReplaceZeroValueWithNull]
        DropDownListRequestModelHavingSelectedValueWithId ReturnDay { get; }
        [CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
        DropDownListRequestModelHavingSelectedValueWithId ReturnMonth { get; }
        [CanBeNull]
        string DeputySaleOfficer { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string PublicationDate1 { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string PublicationDate2 { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string PublicationDate3 { get; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string ReturnYear { get; }
        [NotNull, ValidationType(FieldValidationType.Date)]
        string SaleDate { get; }
        [CanBeNull]
        string SaleLocation { get; }
        [CanBeNull, ValidationType(FieldValidationType.Time)]
        string SaleTime { get; }
        bool UseBlankDeputy { get; }
        [CanBeNull]
        string Name { get; }
    }
}
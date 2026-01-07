using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    public interface IHaveCreateBankruptcyCaseFieldsAngular : IHavePopulateBankruptcyCaseFieldsAngular
    {
        [CanBeNull]
        string PacerSummary { get; set; }
    }

    public interface IHavePopulateBankruptcyCaseFieldsAngular : IAmValidatable
    {
        [CanBeNull, ValidationType(typeof(State)), ValidationMapsToDomainObjectField(nameof(BankruptcyCase.Court), true)]
        DropDownListRequestModelHavingSelectedValueWithKey CourtState { get; set; }
        [CanBeNull]
        DropDownListRequestModelHavingSelectedValueWithKey CourtDistrict { get; set; }
        [CanBeNull]
        DropDownListRequestModelHavingSelectedValueWithKey CourtDivision { get; set; }
        [NotNull, ValidationType(typeof(ChapterType)), ValidationFieldLabel("Chapter")]
        DropDownListRequestModelHavingSelectedValueWithKey ChapterType { get; set; }
        [NotNull, ValidationRequireNonEmpty]
        string CaseNumber { get; set; }
        [NotNull, ValidationType(FieldValidationType.Date)]
        string DateFiled { get; set; }
        [CanBeNull]
        string Judge { get; set; }
    }

    public interface IHaveCreateBankruptcyCaseFieldsReact : IHavePopulateBankruptcyCaseFieldsReact
    {
        [CanBeNull]
        string PacerSummary { get; set; }
    }

    public interface IHavePopulateBankruptcyCaseFieldsReact : IAmValidatable
    {
        [CanBeNull, ValidationType(typeof(State)), ValidationMapsToDomainObjectField(nameof(BankruptcyCase.Court), true)]
        string CourtStateKey { get; set; }
        [CanBeNull]
        string CourtDistrict { get; set; }
        [CanBeNull]
        string CourtDivision { get; set; }
        [NotNull, ValidationType(typeof(ChapterType)), ValidationFieldLabel("Chapter")]
        string ChapterTypeKey { get; set; }
        [NotNull, ValidationRequireNonEmpty]
        string CaseNumber { get; set; }
        [NotNull, ValidationType(FieldValidationType.Date)]
        string DateFiled { get; set; }
        [CanBeNull]
        string Judge { get; set; }
    }
}
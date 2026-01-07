using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{

    public interface IHavePopulateSuitCaseFields : IAmValidatable
    {
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string JudgmentDate { get; }
        [CanBeNull, ValidationType(typeof(JudgmentType))]
        DropDownListRequestModelHavingSelectedValueWithKey JudgmentType { get; }
        [CanBeNull]
        string CauseNumber { get; }
        [NotNull, ValidationType(typeof(SuitType))]
        RadioButtonListRequestModelHavingSelectedKey SuitType { get; }
        [CanBeNull]
        string PlaintiffStyling { get; }
        [CanBeNull]
        string DefendantStyling { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string FileDate { get; }
        [CanBeNull]
        string CaseAlert { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string LatestPetitionAmendFileDate { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string LatestInterventionAmendFileDate { get; }
        [CanBeNull, ValidationType(typeof(CourtType))]
        DropDownListRequestModelHavingSelectedValueWithKey CourtType { get; }
        [CanBeNull]
        DropDownListRequestModelHavingSelectedValueWithId CourtNumber { get; }
        [CanBeNull]
        DropDownListRequestModelHavingSelectedValueWithId County { get; }
        [NotNull, ValidationType(typeof(LegalAssistant), FieldValidationType.DomainTypeKey)]
        DropDownListRequestModelHavingSelectedValueWithKey LegalAssistant { get; }
        bool ShouldBeDeleted { get; }
    }
}
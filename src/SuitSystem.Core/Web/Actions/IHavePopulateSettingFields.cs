using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{

    public interface IHavePopulateSettingFields : IAmValidatable
    {
        [CanBeNull, ValidationType(FieldValidationType.Time)]
        string SettingTime { get; }
        [NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
        DropDownListRequestModelHavingSelectedValueWithId County { get; }
        [NotNull]
        WorkingSetNameModel WorkingSet { get; }
        [NotNull, ValidationType(FieldValidationType.Date)]
        string SettingDate { get; }
        [NotNull]
        IList<SettingCaseModel2> SettingCases { get; set; }
        [NotNull]
        DropDownListRequestModelHavingSelectedValueWithKey SettingType { get; }
        [NotNull, ValidationType(typeof(SettingLocationType))]
        DropDownListRequestModelHavingSelectedValueWithKey SettingLocationType { get; }
        [CanBeNull, ValidationType(typeof(CourtType))]
        DropDownListRequestModelHavingSelectedValueWithKey CourtType { get; }
        [CanBeNull]
        DropDownListRequestModelHavingSelectedValueWithId CourtNumber { get; }
        [CanBeNull]
        string OtherLocation { get; }
    }
}
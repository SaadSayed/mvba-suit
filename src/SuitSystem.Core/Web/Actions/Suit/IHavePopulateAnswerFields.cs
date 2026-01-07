using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{

    public interface IHavePopulateAnswerFields : IAmValidatable
    {
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string AnswerDate { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string AdLitemAppointmentDate { get; set; }
        [NotNull, ValidationType(typeof(AnswerType))]
        string AnswerTypeKey { get; set; }
        [CanBeNull]
        AttorneyAngularModel Attorney { get; set; }
        [NotNull]
        IList<SelectedValueWithIdAndSelected> AnswerDefendants { get; set; }
    }
}
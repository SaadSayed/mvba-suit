using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Web.Actions
{
    public interface IHaveWorkOrderStatusDateFields
    {
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string JobCompleteDate { get; set; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string UpdateCompleteDate { get; set; }
    }
}
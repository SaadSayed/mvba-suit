using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Web.Actions
{
    public interface IHaveUpdateWorkOrderFields : IHavePopulateWorkOrderFields
    {
        [NotNull, ValidationRequireNonEmpty, ValidationType(FieldValidationType.WorkOrder)]
        string Id { get; }
        [CanBeNull]
        string Comments { get; }
    }
}
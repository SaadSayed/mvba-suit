using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    public interface IHavePopulateHoldFields : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; set; }
        [CanBeNull]
        string HoldCode { get; set; }
        bool ReportingOnly { get; set; }
        [CanBeNull]
        string Description { get; set; }
        bool IsDataload { get; set; }
    }
}
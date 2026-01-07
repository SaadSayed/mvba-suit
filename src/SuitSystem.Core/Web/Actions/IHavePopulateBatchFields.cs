using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    public interface IHavePopulateBatchFields : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; }
        [CanBeNull]
        string Description { get; }
        bool IsDefault { get; }
    }
}
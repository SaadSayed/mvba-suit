using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{

    public interface IHavePopulateBankruptcyCourtFields : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string City { get; set; }
        [CanBeNull]
        string District { get; set; }
        [CanBeNull]
        string Division { get; set; }
        [NotNull, ValidationType(typeof(State)), ValidationRequireNonEmpty]
        string StateKey { get; set; }
    }
}
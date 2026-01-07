using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{

    public interface IHavePopulateFormFields : IAmValidatable
    {
        [NotNull]
        DropDownListRequestModelHavingSelectedValueWithId Attorney { get; }
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; }
        [CanBeNull]
        string Description { get; }
    }
}
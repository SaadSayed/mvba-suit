using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{
    public interface IHavePopulateTractCoPlaintiffFields : IAmValidatable
    {
        [NotNull]
        DropDownListRequestModelHavingSelectedValueWithId CommonCoPlaintiff { get; }
        [NotNull, ValidationRequireNonEmpty]
        string AccountNumber { get; }
    }
}
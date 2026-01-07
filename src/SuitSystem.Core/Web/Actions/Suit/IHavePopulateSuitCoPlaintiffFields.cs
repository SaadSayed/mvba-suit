using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{
    public interface IHavePopulateSuitCoPlaintiffFields : IAmValidatable
    {
        [NotNull, ValidationType(typeof(CommonCoPlaintiff))]
        DropDownListRequestModelHavingSelectedValueWithId CoPlaintiff { get; }
    }
}
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{

    public interface IHaveUpdateTractCoPlaintiffFields : IHavePopulateTractCoPlaintiffFields
    {
        [CanBeNull]
        IList<TractCoPlaintiffAmountModel2> TractCoPlaintiffAmounts { get; }
        [CanBeNull]
        IList<TractCoPlaintiffAmountModel2> AddTractCoPlaintiffAmounts { get; }
    }
}
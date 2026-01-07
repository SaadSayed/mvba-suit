using System.Diagnostics.CodeAnalysis;

using MvbaCore;

namespace SuitSystem.Core.Web.Service.Mediator
{
    [SuppressMessage("ReSharper", "StringLiteralTypo")]
    public class TractSaleOperation : NamedConstant<TractSaleOperation>
    {
        public static readonly TractSaleOperation AddTractsToSale = new TractSaleOperation("addtractstosale");
        public static readonly TractSaleOperation RemoveTractsFromSale = new TractSaleOperation("removetractsfromsale");
        public static readonly TractSaleOperation TractsInSale = new TractSaleOperation("tractsinsale");
        public static readonly TractSaleOperation WithdrawnTractsInSale = new TractSaleOperation("withdrawntractsinsale");

        private TractSaleOperation(string key)
        {
            Add(key, this);
        }
    }
}
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetSaleNames : RequestHandler<GetSaleNames.Request, string>
    {
        private static string Get(IEnumerable<SaleTract> saleTracts)
        {
            return saleTracts.Select(x => x.Sale).Distinct().Select(x => x.SearchName).ToList().CombineAsEnglishSentence();
        }

        protected override string Handle(Request request)
        {
            return Get(request.SaleTracts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(IEnumerable<SaleTract> saleTracts)
            {
                SaleTracts = saleTracts;
            }

            public IEnumerable<SaleTract> SaleTracts { get; }
        }
    }
}
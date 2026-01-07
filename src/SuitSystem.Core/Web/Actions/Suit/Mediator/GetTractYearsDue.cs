using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetTractYearsDue : RequestHandler<GetTractYearsDue.Request, string>
    {
        public static string Get(Tract tract)
        {
            return TractPropertyAccountFilter.Active.GetFrom(tract)
                .SelectMany(x => x.TractTaxRecords)
                .Select(x => x.TaxYear)
                .ToList()
                .GroupNumbersAsText();
        }

        protected override string Handle(Request request)
        {
            return Get(request.Tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(Tract tract)
            {
                Tract = tract;
            }

            public Tract Tract { get; }
        }
    }
}
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetSuitCaseDefendantLastCitation : RequestHandler<GetSuitCaseDefendantLastCitation.Request, Citation>
    {
        private static Citation Get(Defendant defendant)
        {
            var citation = defendant.CitationHistory.OrderByDescending(x => x.CitationDate).FirstOrDefault();
            return citation;
        }

        protected override Citation Handle(Request request)
        {
            return Get(request.Defendant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Citation>
        {
            public Request(Defendant defendant)
            {
                Defendant = defendant;
            }

            public Defendant Defendant { get; }
        }
    }
}
using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetSuitCaseDefendantLastCitationInfo : RequestHandler<GetSuitCaseDefendantLastCitationInfo.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitCaseDefendantLastCitationInfo(IMediator mediator)
        {
            _mediator = mediator;
        }

        public string Get(Defendant defendant)
        {
            var citation = _mediator.Send(new GetSuitCaseDefendantLastCitation.Request(defendant)).Result;
            if (citation?.ServiceType is null)
            {
                return "";
            }

            var citationDate = citation.CitationDate.HasValue ? citation.CitationDate.DisplayAs_9_23_1976() : "";
            var outcome = !(citation.Outcome is null) ? citation.Outcome.Description : "";
            var outcomeDate = citation.OutcomeDate.HasValue ? citation.OutcomeDate.DisplayAs_9_23_1976() : "";
            var lastCitation = $"{citationDate} {citation.ServiceType.Description}";
            if (outcome.Length == 0 && outcomeDate.Length == 0)
            {
                return lastCitation;
            }

            return $"{lastCitation} - {outcome} {outcomeDate}";
        }

        protected override string Handle(Request request)
        {
            return Get(request.Defendant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(Defendant defendant)
            {
                Defendant = defendant;
            }

            public Defendant Defendant { get; }
        }
    }
}
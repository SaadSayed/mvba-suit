using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetSuitCaseLastActionsForCaseEvent : RequestHandler<GetSuitCaseLastActionsForCaseEvent.Request, List<SuitLastAction>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitCaseLastActionsForCaseEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public List<SuitLastAction> Get(Case @case, CaseEvent caseEvent)
        {
            return @case.Tracts
                .Where(x => !x.Inactive)
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .Where(x => !(x.EnterprisePropertyAccountId is null))
                .Select(tractPropertyAccount => _mediator.Send(new GetSuitLastActionForTractPropertyAccountEvent.Request(tractPropertyAccount, caseEvent)).Result)
                .ToList();
        }

        protected override List<SuitLastAction> Handle(Request request)
        {
            return Get(request.Case, request.CaseEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<SuitLastAction>>
        {
            public Request(Case @case, CaseEvent caseEvent)
            {
                Case = @case;
                CaseEvent = caseEvent;
            }

            public Case Case { get; }
            public CaseEvent CaseEvent { get; }
        }
    }
}
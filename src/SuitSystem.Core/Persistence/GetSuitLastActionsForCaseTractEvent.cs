using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class GetSuitLastActionsForCaseTractEvent : RequestHandler<GetSuitLastActionsForCaseTractEvent.Request, List<SuitLastAction>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitLastActionsForCaseTractEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<SuitLastAction> Get(Tract tract, CaseEvent caseEvent)
        {
            return TractPropertyAccountFilter.Active.GetFrom(tract)
                .Where(x => !(x.EnterprisePropertyAccountId is null))
                .Select(tractPropertyAccount => _mediator.Send(new GetSuitLastActionForTractPropertyAccountEvent.Request(tractPropertyAccount, caseEvent)).Result)
                .ToList();
        }

        protected override List<SuitLastAction> Handle(Request request)
        {
            return Get(request.Tract, request.CaseEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<SuitLastAction>>
        {
            public Request(Tract tract, CaseEvent caseEvent)
            {
                Tract = tract;
                CaseEvent = caseEvent;
            }

            public Tract Tract { get; }
            public CaseEvent CaseEvent { get; }
        }
    }
}
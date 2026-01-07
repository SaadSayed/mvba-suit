using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Mediator
{
    [UsedImplicitly]
    public sealed class AddEventToCaseHistory : RequestHandler<AddEventToCaseHistory.Request, Tuple<bool, Notification>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddEventToCaseHistory(IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<bool, Notification> Add(Case @case, CaseEvent caseEvent)
        {
            var notification = new Notification();
            var countBefore = @case.CaseHistory.Count;
            @case.CaseHistory.Add(caseEvent);
            if (countBefore == @case.CaseHistory.Count)
            {
                return new Tuple<bool, Notification>(false, Notification.Empty);
            }
            var saveResult = _mediator.SaveToSqlServer(caseEvent);
            notification.Add(saveResult.ToNotification());
            notification.Add(_mediator.SaveToSqlServer(@case).ToNotification());

            return new Tuple<bool, Notification>(saveResult.IsSuccess(), notification);
        }

        protected override Tuple<bool, Notification> Handle(Request request)
        {
            return Add(request.Case, request.CaseEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<bool, Notification>>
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
using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.ActionFilters.LastActions.Events;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateTractAddedLastAction : RequestHandler<GenerateTractAddedLastAction.Request, Notification>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateTractAddedLastAction(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Notification Generate(Tract tract)
        {
            var user = _mediator.CurrentUser();
            var dateTime = _mediator.CurrentDateTime();
            var caseEvent = IoCUtility.GetInstance<TractAddedEvent>().Execute(tract, user, dateTime);
            var lastActionUpdates = _mediator.Send(new GetSuitLastActionsForCaseTractEvent.Request(tract, caseEvent)).Result;
            return _mediator.Send(new QueueSuitCaseLastActionUpdate.Request(user.LoginName, lastActionUpdates)).Result;
        }

        protected override Notification Handle(Request request)
        {
            return Generate(request.Tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(Tract tract)
            {
                Tract = tract;
            }

            public Tract Tract { get; }
        }
    }
}
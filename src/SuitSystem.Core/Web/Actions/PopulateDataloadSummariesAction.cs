using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class PopulateDataloadSummariesAction : RequestHandler<PopulateDataloadSummariesAction.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateDataloadSummariesAction(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Alert Handle(Request request)
        {
            var notification = _mediator.Send(new PopulateDataloadSummaries.Request()).Result;
            return notification.ToAlert();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
        }
    }
}
using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SendSuitCaseLastActionsAngular : RequestHandler<SendSuitCaseLastActionsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SendSuitCaseLastActionsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Send(Case @case)
        {

            var lastActions = _mediator.Send(new GetSuitCaseLastActionsForCaseEvent.Request(@case, null)).Result;

            var user = _mediator.CurrentUser();
            _mediator.Send(new QueueSuitCaseLastActionUpdate.Request(user.LoginName, lastActions)).Wait();
            return Alert.Success("Successfully sent last action");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var @case = _mediator.GetSuitCase(request.Id); // checked

            return Send(@case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string Id { get; set; } = "";
        }
    }
}
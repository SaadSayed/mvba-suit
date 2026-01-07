using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class DismissSuitCase : RequestHandler<DismissSuitCase.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DismissSuitCase(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Alert Dismiss(Case @case)
        {
            var verifyCanDismiss = _mediator.Send(new GetCanDismissCase.Request(@case)).Result;
            if (!verifyCanDismiss.IsSuccess())
            {
                return verifyCanDismiss;
            }

            if (@case.Inactive)
            {
                return Alert.Failure($"{DomainEntityUIDescription.GetFor(typeof(Case))} has already been dismissed/released");
            }

            @case.Inactive = true;
            return _mediator.SaveToSqlServer(@case);
        }

        protected override Alert Handle(Request request)
        {
            return Dismiss(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}
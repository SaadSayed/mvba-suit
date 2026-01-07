using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class MarkStateCourtInactive : RequestHandler<MarkStateCourtInactive.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MarkStateCourtInactive(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert MarkInactive(StateCourt stateCourt)
        {
            stateCourt.Inactive = true;
            return _mediator.SaveToSqlServer(stateCourt);
        }

        protected override Alert Handle(Request request)
        {
            return MarkInactive(request.StateCourt);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(StateCourt stateCourt)
            {
                StateCourt = stateCourt;
            }

            public StateCourt StateCourt { get; }
        }
    }
}
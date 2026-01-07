using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteStateCourtByIdAngular : RequestHandler<DeleteStateCourtByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteStateCourtByIdAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(StateCourt stateCourt)
        {
            var notification = _mediator.Send(new MarkStateCourtInactive.Request(stateCourt)).Result;
            var alert = notification.BuildAlert<StateCourt>(Operation.Delete);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var stateCourt = _mediator.GetStateCourt(request.StateCourtId); // checked
            return Delete(stateCourt);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] string stateCourtId)
            {
                StateCourtId = stateCourtId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(StateCourt))]
            public string StateCourtId { get; }
        }
    }
}
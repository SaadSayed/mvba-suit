using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class MarkCoPlaintiffTypeInactiveAction : RequestHandler<MarkCoPlaintiffTypeInactiveAction.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MarkCoPlaintiffTypeInactiveAction(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert MarkInactive(CoPlaintiffType coPlaintiffType)
        {
            coPlaintiffType.Inactive = true;
            return _mediator.SaveToSqlServer(coPlaintiffType);
        }

        protected override Alert Handle(Request request)
        {
            return MarkInactive(request.CoPlaintiffType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(CoPlaintiffType coPlaintiffType)
            {
                CoPlaintiffType = coPlaintiffType;
            }

            public CoPlaintiffType CoPlaintiffType { get; }
        }
    }
}
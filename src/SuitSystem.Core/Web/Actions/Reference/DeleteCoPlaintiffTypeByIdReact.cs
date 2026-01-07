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
    public sealed class DeleteCoPlaintiffTypeByIdReact : RequestHandler<DeleteCoPlaintiffTypeByIdReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteCoPlaintiffTypeByIdReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(CoPlaintiffType coPlaintiffType)
        {
            var notification = _mediator.Send(new MarkCoPlaintiffTypeInactiveAction.Request(coPlaintiffType)).Result;
            var alert = notification.BuildAlert<CoPlaintiffType>(Operation.Delete);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var coPlaintiffType = _mediator.GetCoPlaintiffType(request.CoPlaintiffTypeId); // checked

            return Delete(coPlaintiffType);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] string coPlaintiffTypeId)
            {
                CoPlaintiffTypeId = coPlaintiffTypeId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(CoPlaintiffType))]
            public string CoPlaintiffTypeId { get; }
        }
    }
}
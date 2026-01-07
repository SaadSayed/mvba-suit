using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteCommonDefendantByIdAngular : RequestHandler<DeleteCommonDefendantByIdAngular.Request, Alert>
    {
        private readonly ISaveService _saveService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteCommonDefendantByIdAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(int id)
        {
            var notification = _saveService.Delete<CommonDefendant>(id);
            var alert = notification.BuildAlert<CommonDefendant>(Operation.Delete);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var commonDefendant = _mediator.GetCommonDefendant(request.CommonDefendantId); // checked

            return Delete(commonDefendant.Id);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] string commonDefendantId)
            {
                CommonDefendantId = commonDefendantId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(CommonDefendant))]
            public string CommonDefendantId { get; }
        }
    }
}
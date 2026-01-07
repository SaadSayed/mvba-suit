using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DeleteSaleHistoryComment : RequestHandler<DeleteSaleHistoryComment.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSaleHistoryComment(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(SaleEvent saleEvent)
        {
            if (!_mediator.Send(new CurrentUserCanChangeCommentCreatedBy.Request(saleEvent.CreatedBy)).Result)
            {
                return Alert.Failure("You cannot delete other users' comments.");
            }

            if (string.IsNullOrEmpty(saleEvent.Details))
            {
                return Alert.Failure("This is not a comment.");
            }

            var notification = _saveService.Delete<SaleEvent>(saleEvent.Id);
            return notification.ToAlert("Comment was successfully deleted.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var saleEvent = _mediator.GetSaleEvent(request.Id); // checked

            return Delete(saleEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(SaleEvent))]
            public string Id { get; set; } = "";
        }
    }
}
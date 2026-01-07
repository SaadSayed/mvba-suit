using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class DeleteBankruptcyCaseHistoryCommentAngular : RequestHandler<DeleteBankruptcyCaseHistoryCommentAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyCaseHistoryCommentAngular(
            IMediator mediator,
            ISaveService saveService)
        {
            _mediator = mediator;
            _saveService = saveService;
        }

        private Alert Delete(BankruptcyCase bankruptcyCase, BankruptcyCaseEvent bankruptcyCaseEvent)
        {
            if (!_mediator.Send(new CurrentUserCanChangeCommentCreatedBy.Request(bankruptcyCaseEvent.CreatedBy)).Result)
            {
                return Alert.Failure("You cannot delete other users' comments.");
            }


            var notification = _saveService.Delete<BankruptcyCaseEvent>(bankruptcyCaseEvent.Id);
            bankruptcyCase.BankruptcyCaseHistory.Remove(bankruptcyCaseEvent);
            if (notification.IsSuccess())
            {
                _mediator.SaveToSqlServer(bankruptcyCase);
            }
            return notification.ToAlert("Comment was successfully deleted.");

        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyCase = _mediator.GetBankruptcyCase(request.EntityId); // checked
            var bankruptcyCaseEvent = _mediator.GetBankruptcyCaseEvent(request.Id); // checked

            return Delete(bankruptcyCase, bankruptcyCaseEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCaseEvent))]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string EntityId { get; set; } = "";
        }
    }
}
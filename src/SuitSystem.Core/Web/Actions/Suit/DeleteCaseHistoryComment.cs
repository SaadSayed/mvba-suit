using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeleteCaseHistoryComment : RequestHandler<DeleteCaseHistoryComment.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteCaseHistoryComment(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert DeleteComment(CaseEvent caseEvent)
        {
            if (!_mediator.Send(new CurrentUserCanChangeCommentCreatedBy.Request(caseEvent.CreatedBy)).Result)
            {
                return Alert.Failure("You cannot delete other users' comments.");
            }

            if (string.IsNullOrEmpty(caseEvent.Details))
            {
                return Alert.Failure("This event has no comments.");
            }

            var caseEventCase = caseEvent.Case;
            var notification = _saveService.Delete<CaseEvent>(caseEvent.Id);
            caseEventCase.CaseHistory.Remove(caseEvent);
            if (notification.IsSuccess())
            {
                _mediator.SaveToSqlServer(caseEventCase);
            }
            return notification.ToAlert("Comment was successfully deleted.");

        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var caseEvent = _mediator.GetCaseEvent(request.Id); // checked

            return DeleteComment(caseEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(CaseEvent))]
            public string Id { get; set; } = "";
        }
    }
}
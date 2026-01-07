using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyCaseHistoryCommentAngular : RequestHandler<CreateBankruptcyCaseHistoryCommentAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyCaseHistoryCommentAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert SaveComment(string bankruptcyCaseEventId, string comment, string bankruptcyCaseId)
        {
            if (bankruptcyCaseEventId is null)
            {
                return CreateComment(bankruptcyCaseId, comment);
            }
            return UpdateComment(bankruptcyCaseEventId, comment);
        }

        private Alert CreateComment(string bankruptcyCaseId, string comment)
        {
            var bankruptcyCase = _mediator.GetBankruptcyCase(bankruptcyCaseId); // checked
            var bankruptcyCaseEvent = new BankruptcyCaseEvent
            {
                BankruptcyCase = bankruptcyCase,
                CreateDate = _mediator.CurrentDateTime(),
                CreatedBy = _mediator.CurrentUser(),
                Details = comment,
                Event = BankruptcyCaseEventType.Comment,
                EventDate = _mediator.CurrentDateTime()
            };
            _mediator.SaveToSqlServer(bankruptcyCaseEvent);
            bankruptcyCase.BankruptcyCaseHistory.Add(bankruptcyCaseEvent);
            var notification = _mediator.SaveToSqlServer(bankruptcyCase);
            return notification.ToAlert("Comment was successfully saved.");
        }

        private Alert UpdateComment(string bankruptcyCaseEventId, string comment)
        {
            var bankruptcyCaseEvent = _mediator.GetBankruptcyCaseEvent(bankruptcyCaseEventId); // checked
            if (!_mediator.Send(new CurrentUserCanChangeCommentCreatedBy.Request(bankruptcyCaseEvent.CreatedBy)).Result)
            {
                return Alert.Failure("You cannot change other users' comments.");
            }
            bankruptcyCaseEvent.Details = comment;
            var alert = _mediator.SaveToSqlServer(bankruptcyCaseEvent);
            if (!alert.IsSuccess())
            {
                return alert;
            }
            return alert.ToAlert("Comment was successfully updated.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            if (string.IsNullOrEmpty(request.EntityId) && string.IsNullOrEmpty(request.Id))
            {
                return Alert.Failure("To create provide Bankruptcy Id in EntityId, to update provide comment event id in Id");
            }
            return SaveComment(request.Id, request.Comment, request.EntityId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNull, CanBeNull, ValidationType(typeof(BankruptcyCase))]
            public string EntityId { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(BankruptcyCaseEvent)), ValidationReplaceZeroValueWithNull]
            public string Id { get; set; }
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Comment { get; set; } = "";
        }
    }
}
using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class CreateCaseHistoryCommentAngular : RequestHandler<CreateCaseHistoryCommentAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateCaseHistoryCommentAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert CreateComment(Case @case, string requestComment)
        {
            var notification = new Notification();
            if (requestComment?.Trim().Length > 0)
            {
                var currentDateTime = _mediator.CurrentDateTime();
                var caseEvent = new CaseEvent
                {
                    Case = @case,
                    CreateDate = currentDateTime,
                    CreatedBy = _mediator.CurrentUser(),
                    Details = requestComment,
                    Event = SuitCaseEventType.Comment,
                    EventDate = currentDateTime
                };
                var result = _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Result;

                notification.Add(result.Item2);
            }

            return notification.ToAlert("Comment was successfully saved.");
        }

        private Alert UpdateExisting(CaseEvent caseEvent, string requestComment)
        {
            caseEvent.Details = requestComment;
            var alert = _mediator.SaveToSqlServer(caseEvent);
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

            var (caseEvent, _) = _mediator.TryGetCaseEventOrAlert(request.Id); // checked
            if (!(caseEvent is null))
            {
                return UpdateExisting(caseEvent, request.Comment);
            }

            var @case = _mediator.TryGetSuitCase(request.EntityId); // checked
            if (!(@case is null))
            {
                return CreateComment(@case, request.Comment);
            }

            // both case and case event id are null, must have one
            return Alert.Failure("Please provide Case id or Case Event id");
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNull, CanBeNull, ValidationType(typeof(CaseEvent)), ValidationReplaceZeroValueWithNull]
            public string Id { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(Case))]
            public string EntityId { get; set; }
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Comment { get; set; } = "";
        }
    }
}
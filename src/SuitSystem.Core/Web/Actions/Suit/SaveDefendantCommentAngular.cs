using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SaveDefendantCommentAngular : RequestHandler<SaveDefendantCommentAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveDefendantCommentAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert UpdateComment(CaseEvent caseEvent, string requestComment)
        {
            caseEvent.Details = requestComment;
            var alert = _mediator.SaveToSqlServer(caseEvent);
            if (!alert.IsSuccess())
            {
                return alert;
            }
            return alert.ToAlert("Comment was successfully updated.");
        }

        private Alert AddComment(Case @case, int defendantId, string requestComment)
        {
            var currentDateTime = _mediator.CurrentDateTime();
            var caseEvent = new CaseEvent
            {
                Case = @case,
                CreateDate = currentDateTime,
                CreatedBy = _mediator.CurrentUser(),
                Details = requestComment,
                Event = SuitCaseEventType.DefendantComment,
                EventDate = currentDateTime,
                ReferenceId = defendantId
            };
            var notification = _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Result;

            return notification.Item2.ToAlert("Comment was successfully saved.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var (@case, _) = _mediator.TryGetCaseOrAlert(request.CaseId); // checked
            if (!(@case is null))
            {
                var defendant = _mediator.GetDefendant(request.DefendantId); // checked
                return AddComment(@case, defendant.Id, request.Comment);
            }
            var (caseEvent, _) = _mediator.TryGetCaseEventOrAlert(request.Id); // checked
            if (!(caseEvent is null))
            {
                return UpdateComment(caseEvent, request.Comment);
            }

            return Alert.Failure("Must provide Case Event Id or Case Id and Defendant Id.");
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Comment { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(typeof(CaseEvent)), ValidationReplaceZeroValueWithNull]
            public string Id { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(Defendant))]
            public string DefendantId { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(Case))]
            public string CaseId { get; set; }
        }
    }
}
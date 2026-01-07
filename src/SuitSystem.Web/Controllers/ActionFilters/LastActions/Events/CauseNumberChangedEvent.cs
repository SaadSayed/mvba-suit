using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Events
{
    [UsedImplicitly]
    public sealed class CauseNumberChangedEvent : NotificationHandler<CreateCaseTrackingEventRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CauseNumberChangedEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CaseEvent Execute(Case @case, SuitCaseModel caseSnapShotBeforeAction, User user, DateTime currentDate)
        {
            var causeNumberChangedEvent = SuitCaseEventType.CauseNumberChanged;
            var caseEvent = new CaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Document = DocumentType.None,
                Case = @case,
                Event = causeNumberChangedEvent,
                Details = $"{causeNumberChangedEvent.Description} from {caseSnapShotBeforeAction.CauseNumber}",
                LastActionMessage = $"{causeNumberChangedEvent.Description} from {caseSnapShotBeforeAction.CauseNumber} to {@case.CauseNumber}"
            };

            _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();

            return caseEvent;
        }

        private static bool ShouldExecuteEvent(Case @case, SuitCaseModel caseSnapShotBeforeAction)
        {
            return !(caseSnapShotBeforeAction.CauseNumber is null) && !(@case.CauseNumber is null) && @case.CauseNumber != caseSnapShotBeforeAction.CauseNumber;
        }

        protected override void Handle(CreateCaseTrackingEventRequest notification)
        {
            if (!ShouldExecuteEvent(notification.Case, notification.CaseSnapShotBeforeAction))
            {
                return;
            }

            var caseEvent = Execute(notification.Case, notification.CaseSnapShotBeforeAction, notification.User, notification.CurrentDate);
            notification.CaseEvents.Add(caseEvent);
        }
    }
}
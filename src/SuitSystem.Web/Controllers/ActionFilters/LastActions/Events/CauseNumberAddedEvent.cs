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
    public sealed class CauseNumberAddedEvent : NotificationHandler<CreateCaseTrackingEventRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CauseNumberAddedEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CaseEvent Execute(Case @case, User user, DateTime currentDate)
        {
            var causeNumberAddedEvent = SuitCaseEventType.CauseNumberAdded;
            var caseEvent = new CaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Document = DocumentType.None,
                Case = @case,
                Event = causeNumberAddedEvent,
                Details = @case.CauseNumber,
                LastActionMessage = $"{causeNumberAddedEvent.Description} as {@case.CauseNumber}"
            };

            _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();

            return caseEvent;
        }

        private static bool ShouldExecuteEvent(Case @case, SuitCaseModel caseSnapShotBeforeAction)
        {
            return caseSnapShotBeforeAction.CauseNumber is null && !(@case.CauseNumber is null);
        }

        protected override void Handle(CreateCaseTrackingEventRequest notification)
        {
            if (!ShouldExecuteEvent(notification.Case, notification.CaseSnapShotBeforeAction))
            {
                return;
            }

            var caseEvent = Execute(notification.Case, notification.User, notification.CurrentDate);
            notification.CaseEvents.Add(caseEvent);
        }
    }
}
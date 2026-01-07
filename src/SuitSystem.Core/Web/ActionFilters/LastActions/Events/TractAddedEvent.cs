using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.ActionFilters.LastActions.Events
{
    [UsedImplicitly]
    public sealed class TractAddedEvent : NotificationHandler<CreateSuitCaseTractTrackingEventRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TractAddedEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public CaseEvent Execute(Tract tract, User user, DateTime currentDate)
        {
            var @case = tract.Case;
            var lastActionMessage = $"Tract {tract.AccountNumber} added to Case {@case.GetCaseNumber()}";
            if (@case.FileDate.HasValue)
            {
                lastActionMessage += $" (Suit Filed on {@case.FileDate.DisplayAs_9_23_1976()})";
            }

            var caseEvent = new CaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = SuitCaseEventType.TractAddedToCase,
                LastActionMessage = lastActionMessage,
                Document = DocumentType.None,
                Details = tract.AccountNumber,
                ReferenceId = tract.Id,
                Case = @case
            };
            _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();

            return caseEvent;
        }

        private static bool ShouldExecuteEvent(TractModel tractSnapShotBeforeAction)
        {
            return tractSnapShotBeforeAction.Id == 0;
        }

        protected override void Handle(CreateSuitCaseTractTrackingEventRequest notification)
        {
            if (!ShouldExecuteEvent(notification.TractSnapShotBeforeAction))
            {
                return;
            }

            var caseEvent = Execute(notification.Tract, notification.User, notification.CurrentDate);
            notification.CaseEvents.Add(caseEvent);
        }
    }
}
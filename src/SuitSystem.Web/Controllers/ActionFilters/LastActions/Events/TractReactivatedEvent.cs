using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Web.ActionFilters.LastActions.Events;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Events
{
    [UsedImplicitly]
    public sealed class TractReactivatedEvent : NotificationHandler<CreateSuitCaseTractTrackingEventRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TractReactivatedEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CaseEvent Execute(Tract tract, User user, DateTime currentDate)
        {
            var @case = tract.Case;
            var caseEvent = new CaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = SuitCaseEventType.TractReactivatedInCase,
                LastActionMessage = $"Tract {tract.AccountNumber} reactivated in Case {@case.GetCaseNumber()} (Suit Filed on {@case.FileDate.DisplayAs_9_23_1976()})",
                Document = DocumentType.None,
                Details = tract.AccountNumber,
                ReferenceId = tract.Id,
            };
            _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();

            return caseEvent;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private static bool ShouldExecuteEvent(Tract tract, TractModel tractSnapShotBeforeAction)
        {
            return !tract.Inactive && tractSnapShotBeforeAction.InActive;
        }

        protected override void Handle(CreateSuitCaseTractTrackingEventRequest notification)
        {
            if (!ShouldExecuteEvent(notification.Tract, notification.TractSnapShotBeforeAction))
            {
                return;
            }

            var caseEvent = Execute(notification.Tract, notification.User, notification.CurrentDate);
            notification.CaseEvents.Add(caseEvent);
        }
    }
}
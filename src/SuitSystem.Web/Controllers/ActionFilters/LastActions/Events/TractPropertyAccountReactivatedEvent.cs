using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Events
{
    [UsedImplicitly]
    public sealed class TractPropertyAccountReactivatedEvent : NotificationHandler<CreateTractPropertyAccountTrackingEventRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TractPropertyAccountReactivatedEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CaseEvent Execute(TractPropertyAccount tractPropertyAccount, User user, DateTime currentDate)
        {
            var @case = tractPropertyAccount.Tract.Case;
            var caseEvent = new CaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = SuitCaseEventType.TractPropertyAccountReactivatedInCase,
                LastActionMessage = $"Property Account {tractPropertyAccount.AccountNumber} reactivated in Case {@case.GetCaseNumber()} (Suit Filed on {@case.FileDate.DisplayAs_9_23_1976()})",
                Document = DocumentType.None,
                Details = tractPropertyAccount.AccountNumber,
                ReferenceId = tractPropertyAccount.Id,
                Case = @case
            };

            _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();

            return caseEvent;
        }

        private static bool ShouldExecuteEvent(TractPropertyAccount tractPropertyAccount, PropertyAccountModel tractPropertyAccountSnapShotBeforeAction)
        {
            return !tractPropertyAccount.Inactive && tractPropertyAccountSnapShotBeforeAction.InActive;
        }

        protected override void Handle(CreateTractPropertyAccountTrackingEventRequest notification)
        {
            if (!ShouldExecuteEvent(notification.TractPropertyAccount, notification.TractPropertyAccountSnapShotBeforeAction))
            {
                return;
            }

            var caseEvent = Execute(notification.TractPropertyAccount, notification.User, notification.CurrentDate);
            notification.CaseEvents.Add(caseEvent);
        }
    }
}
using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.ActionFilters.LastActions.Events;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Events
{
    [UsedImplicitly]
    public sealed class BankruptcyPropertyAccountDeactivatedEvent : NotificationHandler<CreateBankruptcyPropertyAccountTrackingEventRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyPropertyAccountDeactivatedEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyCaseEvent Execute(BankruptcyPropertyAccount bankruptcyPropertyAccount, User user, DateTime currentDate)
        {
            var @case = bankruptcyPropertyAccount.BankruptcyTract.BankruptcyCase;
            var bankruptcyCaseEvent = new BankruptcyCaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = BankruptcyCaseEventType.PropertyDeactivated,
                LastActionMessage = $"Property Account {bankruptcyPropertyAccount.AccountNumber} deactivated in Bankruptcy Case {@case.CaseNumber} ({@case.Status.Description})",
                Document = DocumentType.None,
                Details = bankruptcyPropertyAccount.AccountNumber,
                ReferenceId = bankruptcyPropertyAccount.Id,
                BankruptcyCase = @case
            };
            @case.BankruptcyCaseHistory.Add(bankruptcyCaseEvent);
            _mediator.SaveToSqlServer(bankruptcyCaseEvent);
            return bankruptcyCaseEvent;
        }

        private static bool ShouldExecuteEvent(BankruptcyPropertyAccount bankruptcyPropertyAccount, PropertyAccountModel bankruptcyPropertyAccountSnapShotBeforeAction)
        {
            return bankruptcyPropertyAccount.Inactive && !bankruptcyPropertyAccountSnapShotBeforeAction.InActive;
        }

        protected override void Handle(CreateBankruptcyPropertyAccountTrackingEventRequest notification)
        {
            if (!ShouldExecuteEvent(notification.BankruptcyPropertyAccount, notification.BankruptcyPropertyAccountSnapShotBeforeAction))
            {
                return;
            }

            var caseEvent = Execute(notification.BankruptcyPropertyAccount, notification.User, notification.CurrentDate);
            notification.BankruptcyCaseEvents.Add(caseEvent);
        }
    }
}
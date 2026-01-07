using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.ActionFilters.LastActions.Events;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Web.Controllers.ActionFilters.LastActions.Events
{
    [UsedImplicitly]
    public sealed class BankruptcyPropertyAddedEvent : NotificationHandler<CreateBankruptcyPropertyAccountTrackingEventRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyPropertyAddedEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyCaseEvent Execute(BankruptcyPropertyAccount bankruptcyPropertyAccount, User user, DateTime currentDate)
        {
            var @case = bankruptcyPropertyAccount.BankruptcyTract.BankruptcyCase;
            var lastActionMessage = $"Property Account {bankruptcyPropertyAccount.AccountNumber} added to Bankruptcy Case {@case.GetLastActionCaseNumber()} ({@case.Status.Description})";
            if (!(@case.DateFiled is null))
            {
                lastActionMessage += $". Filed on {@case.DateFiled.DisplayAs_9_23_1976()}";
            }

            var bankruptcyCaseEvent = new BankruptcyCaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = BankruptcyCaseEventType.PropertyAdded,
                LastActionMessage = lastActionMessage,
                Document = DocumentType.None,
                Details = bankruptcyPropertyAccount.AccountNumber,
                ReferenceId = bankruptcyPropertyAccount.Id,
                BankruptcyCase = @case
            };
            @case.BankruptcyCaseHistory.Add(bankruptcyCaseEvent);
            _mediator.SaveToSqlServer(bankruptcyCaseEvent);
            return bankruptcyCaseEvent;
        }

        private static bool ShouldExecuteEvent(PropertyAccountModel bankruptcyPropertyAccountSnapShotBeforeAction)
        {
            return bankruptcyPropertyAccountSnapShotBeforeAction.Id == 0;
        }

        protected override void Handle(CreateBankruptcyPropertyAccountTrackingEventRequest notification)
        {
            if (!ShouldExecuteEvent(notification.BankruptcyPropertyAccountSnapShotBeforeAction))
            {
                return;
            }

            var caseEvent = Execute(notification.BankruptcyPropertyAccount, notification.User, notification.CurrentDate);
            notification.BankruptcyCaseEvents.Add(caseEvent);
        }
    }
}
using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.ActionFilters.LastActions.Events
{
    [UsedImplicitly]
    public sealed class BankruptcyTractAddedEvent : NotificationHandler<CreateBankruptcyTractTrackingEventRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyTractAddedEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public BankruptcyCaseEvent Execute(BankruptcyTract bankruptcyTract, User user, DateTime currentDate)
        {
            var @case = bankruptcyTract.BankruptcyCase;
            var lastActionMessage = $"Tract {bankruptcyTract.AccountNumber} added to Bankruptcy Case {@case.GetLastActionCaseNumber()} ({@case.Status.Description})";
            if (!(@case.DateFiled is null))
            {
                lastActionMessage = lastActionMessage + $". Filed on {@case.DateFiled.DisplayAs_9_23_1976()}";
            }

            var bankruptcyCaseEvent = new BankruptcyCaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = BankruptcyCaseEventType.TractAdded,
                LastActionMessage = lastActionMessage,
                Document = DocumentType.None,
                Details = bankruptcyTract.AccountNumber,
                ReferenceId = bankruptcyTract.Id,
                BankruptcyCase = @case
            };
            @case.BankruptcyCaseHistory.Add(bankruptcyCaseEvent);
            _mediator.SaveToSqlServer(bankruptcyCaseEvent);

            return bankruptcyCaseEvent;
        }

        private static bool ShouldExecuteEvent(BankruptcyTractModel bankruptcyTractSnapShotBeforeAction)
        {
            return bankruptcyTractSnapShotBeforeAction.Id == 0;
        }

        protected override void Handle(CreateBankruptcyTractTrackingEventRequest notification)
        {
            if (!ShouldExecuteEvent(notification.BankruptcyTractSnapShotBeforeAction))
            {
                return;
            }

            var caseEvent = Execute(notification.BankruptcyTract, notification.User, notification.CurrentDate);
            notification.BankruptcyCaseEvents.Add(caseEvent);
        }
    }
}
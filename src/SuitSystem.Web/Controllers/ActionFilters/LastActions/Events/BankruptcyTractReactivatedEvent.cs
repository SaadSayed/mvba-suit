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
    public sealed class BankruptcyTractReactivatedEvent : NotificationHandler<CreateBankruptcyTractTrackingEventRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyTractReactivatedEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyCaseEvent Execute(BankruptcyTract bankruptcyTract, User user, DateTime currentDate)
        {
            var @case = bankruptcyTract.BankruptcyCase;
            var bankruptcyCaseEvent = new BankruptcyCaseEvent
            {
                CreateDate = currentDate,
                EventDate = currentDate,
                CreatedBy = user,
                Event = BankruptcyCaseEventType.TractReactivated,
                LastActionMessage = $"Tract {bankruptcyTract.AccountNumber} reactivated in Bankruptcy Case {@case.CaseNumber} ({@case.Status.Description})",
                Document = DocumentType.None,
                Details = bankruptcyTract.AccountNumber,
                ReferenceId = bankruptcyTract.Id,
                BankruptcyCase = @case
            };
            @case.BankruptcyCaseHistory.Add(bankruptcyCaseEvent);
            _mediator.SaveToSqlServer(bankruptcyCaseEvent);
            return bankruptcyCaseEvent;
        }

        private static bool ShouldExecuteEvent(ICanBeDeactivated bankruptcyTract, BankruptcyTractModel bankruptcyTractSnapShotBeforeAction)
        {
            return !bankruptcyTract.Inactive && bankruptcyTractSnapShotBeforeAction.InActive;
        }

        protected override void Handle(CreateBankruptcyTractTrackingEventRequest notification)
        {
            if (!ShouldExecuteEvent(notification.BankruptcyTract, notification.BankruptcyTractSnapShotBeforeAction))
            {
                return;
            }

            var caseEvent = Execute(notification.BankruptcyTract, notification.User, notification.CurrentDate);
            notification.BankruptcyCaseEvents.Add(caseEvent);
        }
    }
}
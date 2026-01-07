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
    public sealed class BankruptcyStatusEvent : NotificationHandler<CreateBankruptcyCaseTrackingEventRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyStatusEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyCaseEvent Execute(BankruptcyCase @case, BankruptcyCaseEditAngularModel caseSnapShotBeforeAction, User user, DateTime currentDate)
        {
            var bankruptcyCaseEvent = new BankruptcyCaseEvent
            {
                CreateDate = currentDate,
                EventDate = @case.StatusDate ?? currentDate,
                CreatedBy = user,
                Document = DocumentType.None,
                BankruptcyCase = @case,
                Event = BankruptcyCaseEventType.StatusChanged
            };

            var bankruptcyCaseStatus = @case.Status.GetHistoryDescription(bankruptcyCaseEvent.EventDate, @case.DateFiled);

            bankruptcyCaseEvent.Details = bankruptcyCaseStatus;
            bankruptcyCaseEvent.LastActionMessage = $"{bankruptcyCaseStatus} ({@case.CaseNumber})";

            // ================= When you add a Details message variant that returns null when you
            //                   call BankruptcyStatusType.GetFor(your description), you MUST update
            //                   GetBankruptcyStatusStatisticsByJurisdiction()
            //                   and GetBankruptcyStatusStatisticsBySubjurisdiction()
            //                   to handle your description.
            //                   otherwise Bankruptcy statistics will be broken by your particular event message

            if (@case.Status.Key == caseSnapShotBeforeAction.Status.SelectedValue?.Key)
            {
                if (@case.StatusDate == caseSnapShotBeforeAction.StatusDate)
                {
                    if (@case.DateFiled != caseSnapShotBeforeAction.DateFiled)
                    {
                        bankruptcyCaseEvent.Details = $"Date Filed changed from {caseSnapShotBeforeAction.DateFiled.DisplayAs_9_23_1976()}";
                        bankruptcyCaseEvent.LastActionMessage = $"Date Filed changed from {caseSnapShotBeforeAction.DateFiled.DisplayAs_9_23_1976()} to {@case.DateFiled.DisplayAs_9_23_1976()} ({@case.CaseNumber})";
                    }
                }
                else if (@case.StatusDate != caseSnapShotBeforeAction.StatusDate)
                {
                    bankruptcyCaseEvent.Details = $"{bankruptcyCaseStatus} Date changed from {caseSnapShotBeforeAction.StatusDate.DisplayAs_9_23_1976()}";
                    bankruptcyCaseEvent.LastActionMessage = $"{bankruptcyCaseStatus} Date changed from {caseSnapShotBeforeAction.StatusDate.DisplayAs_9_23_1976()} to {@case.StatusDate.DisplayAs_9_23_1976()} ({@case.CaseNumber})";
                }
            }

            @case.BankruptcyCaseHistory.Add(bankruptcyCaseEvent);
            _mediator.SaveToSqlServer(bankruptcyCaseEvent);

            return bankruptcyCaseEvent;
        }

        private static bool ShouldExecuteEvent(BankruptcyCase @case, BankruptcyCaseEditAngularModel caseSnapShotBeforeAction)
        {
            return @case.Status.Key != caseSnapShotBeforeAction.Status.SelectedValue?.Key || @case.StatusDate != caseSnapShotBeforeAction.StatusDate || @case.DateFiled != caseSnapShotBeforeAction.DateFiled;
        }

        protected override void Handle(CreateBankruptcyCaseTrackingEventRequest notification)
        {
            if (!ShouldExecuteEvent(notification.BankruptcyCase, notification.BankruptcyCaseSnapShotBeforeAction))
            {
                return;
            }

            var caseEvent = Execute(notification.BankruptcyCase, notification.BankruptcyCaseSnapShotBeforeAction, notification.User, notification.CurrentDate);
            notification.BankruptcyCaseEvents.Add(caseEvent);
        }
    }
}
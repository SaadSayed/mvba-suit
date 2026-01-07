using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ChangeBankruptcyClaimantStatus : RequestHandler<ChangeBankruptcyClaimantStatus.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ChangeBankruptcyClaimantStatus(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert ChangeStatus(Claimant claimant, ClientNoticeStatusType newStatus, User changedBy, string comment)
        {
            if (claimant.ClientNoticeStatus == newStatus)
            {
                return Alert.Empty();
            }
            claimant.ClientNoticeStatus = newStatus;
            var alert = _mediator.SaveToSqlServer(claimant);
            if (!alert.IsSuccess())
            {
                return Alert.Failure(alert.Text, 500);
            }
            var eventDescription = "Changed status to: " + claimant.ClientNoticeStatus.OrDefault().Description;

            if (comment?.Trim().Length > 0)
            {
                if (eventDescription.Length > 0)
                {
                    eventDescription += Environment.NewLine;
                }

                eventDescription += comment.Trim();
            }

            if (eventDescription.Length > 0)
            {
                var bankruptcyCase = claimant.BankruptcyCase;
                var bankruptcyCaseEvent = new BankruptcyCaseEvent
                {
                    BankruptcyCase = bankruptcyCase,
                    CreateDate = _mediator.CurrentDateTime(),
                    CreatedBy = changedBy,
                    Details = eventDescription,
                    EventDate = _mediator.CurrentDateTime(),
                    Event = BankruptcyCaseEventType.ClaimantEvent,
                    ReferenceId = claimant.Id
                };
                bankruptcyCase.BankruptcyCaseHistory.Add(bankruptcyCaseEvent);
                alert = _mediator.SaveToSqlServer(bankruptcyCaseEvent);
                if (!alert.IsSuccess())
                {
                    return Alert.Failure(alert.Text, 500);
                }
            }

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return ChangeStatus(request.Claimant, request.NewStatus, request.ChangedBy, request.Comment);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(Claimant claimant, ClientNoticeStatusType newStatus, User changedBy, string comment)
            {
                Claimant = claimant;
                NewStatus = newStatus;
                ChangedBy = changedBy;
                Comment = comment;
            }

            public Claimant Claimant { get; }
            public ClientNoticeStatusType NewStatus { get; }
            public User ChangedBy { get; }
            public string Comment { get; }
        }
    }
}
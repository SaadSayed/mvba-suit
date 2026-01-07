using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class CreateBankruptcyCaseEvent : RequestHandler<CreateBankruptcyCaseEvent.Request, BankruptcyCaseEvent>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateBankruptcyCaseEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyCaseEvent Get(BankruptcyCase @case, BankruptcyCaseEventType bankruptcyCaseEventType, string details, int? caseId = null)
        {
            var user = _mediator.CurrentUser();
            var currentDateTime = _mediator.CurrentDateTime();
            return _mediator.Send(new ConvertToBankruptcyCaseEvent.Request(user, currentDateTime, @case, bankruptcyCaseEventType, details, caseId)).Result;
        }

        protected override BankruptcyCaseEvent Handle(Request request)
        {
            return Get(request.BankruptcyCase, request.BankruptcyCaseEventType, request.Details, request.CaseId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCaseEvent>
        {
            public Request(BankruptcyCase bankruptcyCase, BankruptcyCaseEventType bankruptcyCaseEventType, string details, int? caseId)
            {
                BankruptcyCase = bankruptcyCase;
                BankruptcyCaseEventType = bankruptcyCaseEventType;
                Details = details;
                CaseId = caseId;
            }

            public BankruptcyCase BankruptcyCase { get; }
            public BankruptcyCaseEventType BankruptcyCaseEventType { get; }
            public string Details { get; }
            public int? CaseId { get; }
        }
    }
}
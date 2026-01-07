using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class CreateCaseEvent : RequestHandler<CreateCaseEvent.Request, CaseEvent>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateCaseEvent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CaseEvent Get(Case @case, SuitCaseEventType caseEventType, string details, int? bankruptcyCaseId = null)
        {
            var user = _mediator.CurrentUser();
            var currentDateTime = _mediator.CurrentDateTime();
            return _mediator.Send(new ConvertToSuitCaseCaseEvent.Request(user, currentDateTime, currentDateTime, @case, caseEventType, details, bankruptcyCaseId)).Result;
        }

        protected override CaseEvent Handle(Request request)
        {
            return Get(request.Case, request.CaseEventType, request.Details, request.BankruptcyCaseId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CaseEvent>
        {
            public Request(Case @case, SuitCaseEventType caseEventType, string details, int? bankruptcyCaseId)
            {
                Case = @case;
                CaseEventType = caseEventType;
                Details = details;
                BankruptcyCaseId = bankruptcyCaseId;
            }

            public Case Case { get; }
            public SuitCaseEventType CaseEventType { get; }
            public string Details { get; }
            public int? BankruptcyCaseId { get; }
        }
    }
}
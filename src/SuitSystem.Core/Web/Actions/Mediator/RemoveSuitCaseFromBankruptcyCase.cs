using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class RemoveSuitCaseFromBankruptcyCase : RequestHandler<RemoveSuitCaseFromBankruptcyCase.Request>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveSuitCaseFromBankruptcyCase(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Remove(Case @case, BankruptcyCase bankruptcyCase)
        {
            bankruptcyCase.Cases.Remove(@case);
            @case.Bankruptcies.Remove(bankruptcyCase);

            var bankruptcyCaseEvent = _mediator.Send(new CreateBankruptcyCaseEvent.Request(bankruptcyCase, BankruptcyCaseEventType.SuitFlagRemoved, @case.GetCaseNumber(), @case.Id)).Result;
            _mediator.SaveToSqlServer(bankruptcyCaseEvent);
            bankruptcyCase.BankruptcyCaseHistory.Add(bankruptcyCaseEvent);

            var caseEvent = _mediator.Send(new CreateCaseEvent.Request(@case, SuitCaseEventType.BankruptcyRemoved, bankruptcyCase.CaseNumber, bankruptcyCase.Id)).Result;
            _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();
        }

        protected override void Handle(Request request)
        {
            Remove(request.Case, request.BankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(Case @case, BankruptcyCase bankruptcyCase)
            {
                Case = @case;
                BankruptcyCase = bankruptcyCase;
            }

            public Case Case { get; }
            public BankruptcyCase BankruptcyCase { get; }
        }
    }
}
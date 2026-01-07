using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class AddBankruptcyCaseToSuitCase : RequestHandler<AddBankruptcyCaseToSuitCase.Request>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddBankruptcyCaseToSuitCase(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Add(Case @case, BankruptcyCase bankruptcyCase)
        {
            @case.Bankruptcies.Add(bankruptcyCase);
            bankruptcyCase.BankruptcyCaseHistory.Add(_mediator.Send(new CreateBankruptcyCaseEvent.Request(bankruptcyCase, BankruptcyCaseEventType.SuitFlagged, @case.GetCaseNumber(), @case.Id)).Result);
            var caseEvent = _mediator.Send(new CreateCaseEvent.Request(@case, SuitCaseEventType.BankruptcyAdded, bankruptcyCase.CaseNumber, bankruptcyCase.Id)).Result;
            _mediator.Send(new AddEventToCaseHistory.Request(@case, caseEvent)).Wait();
        }

        protected override void Handle(Request request)
        {
            Add(request.Case, request.BankruptcyCase);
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
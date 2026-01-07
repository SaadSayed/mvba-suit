using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertBankruptcyCaseEventToBankruptcyLastAction : RequestHandler<ConvertBankruptcyCaseEventToBankruptcyLastAction.Request, List<BankruptcyLastAction>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertBankruptcyCaseEventToBankruptcyLastAction(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public List<BankruptcyLastAction> Convert(BankruptcyCase bankruptcyCase, BankruptcyCaseEvent bankruptcyCaseEvent)
        {
            return bankruptcyCase.BankruptcyTracts
                .Where(x => !x.Inactive)
                .SelectMany(x => x.BankruptcyPropertyAccounts)
                .Where(x => !x.Inactive)
                .Where(x => !(x.EnterprisePropertyAccountId is null))
                .Select(bankruptcyPropertyAccount => _mediator.Send(new ConvertBankruptcyPropertyAccountEventToBankruptcyLastAction.Request(bankruptcyPropertyAccount, bankruptcyCaseEvent)).Result)
                .ToList();
        }

        protected override List<BankruptcyLastAction> Handle(Request request)
        {
            return Convert(request.BankruptcyCase, request.BankruptcyCaseEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<BankruptcyLastAction>>
        {
            public Request(BankruptcyCase bankruptcyCase, BankruptcyCaseEvent bankruptcyCaseEvent)
            {
                BankruptcyCase = bankruptcyCase;
                BankruptcyCaseEvent = bankruptcyCaseEvent;
            }

            public BankruptcyCase BankruptcyCase { get; }
            public BankruptcyCaseEvent BankruptcyCaseEvent { get; }
        }
    }
}
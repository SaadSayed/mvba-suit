using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertBankruptcyTractEventToBankruptcyLastAction : RequestHandler<ConvertBankruptcyTractEventToBankruptcyLastAction.Request, List<BankruptcyLastAction>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertBankruptcyTractEventToBankruptcyLastAction(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<BankruptcyLastAction> Convert(BankruptcyTract tract, BankruptcyCaseEvent bankruptcyCaseEvent)
        {
            return tract.BankruptcyPropertyAccounts
                .Where(x => !(x.EnterprisePropertyAccountId is null))
                .Select(bankruptcyPropertyAccount => _mediator.Send(new ConvertBankruptcyPropertyAccountEventToBankruptcyLastAction.Request(bankruptcyPropertyAccount, bankruptcyCaseEvent)).Result)
                .ToList();
        }

        protected override List<BankruptcyLastAction> Handle(Request request)
        {
            return Convert(request.Tract, request.BankruptcyCaseEvent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<BankruptcyLastAction>>
        {
            public Request(BankruptcyTract tract, BankruptcyCaseEvent bankruptcyCaseEvent)
            {
                Tract = tract;
                BankruptcyCaseEvent = bankruptcyCaseEvent;
            }

            public BankruptcyTract Tract { get; }
            public BankruptcyCaseEvent BankruptcyCaseEvent { get; }
        }
    }
}
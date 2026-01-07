using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetBankruptcyCaseEventById : RequestHandler<TryGetBankruptcyCaseEventById.Request, BankruptcyCaseEvent>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetBankruptcyCaseEventById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override BankruptcyCaseEvent Handle(Request request)
        {
            if (request.BankruptcyCaseEventId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<BankruptcyCaseEvent>(request.BankruptcyCaseEventId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCaseEvent>
        {
            public Request(int bankruptcyCaseEventId)
            {
                BankruptcyCaseEventId = bankruptcyCaseEventId;
            }

            public int BankruptcyCaseEventId { get; }
        }
    }
}
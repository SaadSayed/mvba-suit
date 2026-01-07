using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetBankruptcyCaseTractPropertyAccountById : RequestHandler<TryGetBankruptcyCaseTractPropertyAccountById.Request, BankruptcyPropertyAccount>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetBankruptcyCaseTractPropertyAccountById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override BankruptcyPropertyAccount Handle(Request request)
        {
            if (request.BankruptcyPropertyAccountId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<BankruptcyPropertyAccount>(request.BankruptcyPropertyAccountId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyPropertyAccount>
        {
            public Request(int bankruptcyPropertyAccountId)
            {
                BankruptcyPropertyAccountId = bankruptcyPropertyAccountId;
            }

            public int BankruptcyPropertyAccountId { get; }
        }
    }
}
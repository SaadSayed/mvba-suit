using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetBankruptcyCaseTractById : RequestHandler<TryGetBankruptcyCaseTractById.Request, BankruptcyTract>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetBankruptcyCaseTractById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override BankruptcyTract Handle(Request request)
        {
            if (request.BankruptcyTractId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<BankruptcyTract>(request.BankruptcyTractId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyTract>
        {
            public Request(int bankruptcyTractId)
            {
                BankruptcyTractId = bankruptcyTractId;
            }

            public int BankruptcyTractId { get; }
        }
    }
}
using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetBankruptcyAttorneyById : RequestHandler<TryGetBankruptcyAttorneyById.Request, BankruptcyAttorney>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetBankruptcyAttorneyById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override BankruptcyAttorney Handle(Request request)
        {
            if (request.BankruptcyAttorneyId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<BankruptcyAttorney>(request.BankruptcyAttorneyId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyAttorney>
        {
            public Request(int bankruptcyAttorneyId)
            {
                BankruptcyAttorneyId = bankruptcyAttorneyId;
            }

            public int BankruptcyAttorneyId { get; }
        }
    }
}
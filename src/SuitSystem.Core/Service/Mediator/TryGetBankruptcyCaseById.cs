using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetBankruptcyCaseById : RequestHandler<TryGetBankruptcyCaseById.Request, BankruptcyCase>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetBankruptcyCaseById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override BankruptcyCase Handle(Request request)
        {
            if (request.BankruptcyCaseId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<BankruptcyCase>(request.BankruptcyCaseId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCase>
        {
            public Request(int bankruptcyCaseId)
            {
                BankruptcyCaseId = bankruptcyCaseId;
            }

            public int BankruptcyCaseId { get; }
        }
    }
}
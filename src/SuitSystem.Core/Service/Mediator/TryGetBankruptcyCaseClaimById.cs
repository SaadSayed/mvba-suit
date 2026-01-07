using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetBankruptcyCaseClaimById : RequestHandler<TryGetBankruptcyCaseClaimById.Request, BankruptcyClaim>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetBankruptcyCaseClaimById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override BankruptcyClaim Handle(Request request)
        {
            if (request.ClaimId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<BankruptcyClaim>(request.ClaimId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyClaim>
        {
            public Request(int claimId)
            {
                ClaimId = claimId;
            }

            public int ClaimId { get; }
        }
    }
}
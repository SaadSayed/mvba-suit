using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetBankruptcyCaseClaimantById : RequestHandler<TryGetBankruptcyCaseClaimantById.Request, Claimant>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetBankruptcyCaseClaimantById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override Claimant Handle(Request request)
        {
            if (request.ClaimantId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<Claimant>(request.ClaimantId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Claimant>
        {
            public Request(int claimantId)
            {
                ClaimantId = claimantId;
            }

            public int ClaimantId { get; }
        }
    }
}
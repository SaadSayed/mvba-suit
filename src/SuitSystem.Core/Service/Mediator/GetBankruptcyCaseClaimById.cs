using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetBankruptcyCaseClaimById : RequestHandler<GetBankruptcyCaseClaimById.Request, BankruptcyClaim>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyCaseClaimById(
            IRepository repository)
        {
            _repository = repository;
        }

        protected override BankruptcyClaim Handle(Request request)
        {
            return _repository
                .Get<BankruptcyClaim>(request.ClaimId);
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
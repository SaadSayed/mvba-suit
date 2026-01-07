using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetCommonBankruptcyTrusteeById : RequestHandler<TryGetCommonBankruptcyTrusteeById.Request, CommonBankruptcyTrustee>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetCommonBankruptcyTrusteeById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override CommonBankruptcyTrustee Handle(Request request)
        {
            if (request.CommonBankruptcyTrusteeId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<CommonBankruptcyTrustee>(request.CommonBankruptcyTrusteeId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonBankruptcyTrustee>
        {
            public Request(int commonBankruptcyTrusteeId)
            {
                CommonBankruptcyTrusteeId = commonBankruptcyTrusteeId;
            }

            public int CommonBankruptcyTrusteeId { get; }
        }
    }
}
using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSuitCaseCaseFeeById : RequestHandler<TryGetSuitCaseCaseFeeById.Request, CaseFee>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSuitCaseCaseFeeById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override CaseFee Handle(Request request)
        {
            if (request.CaseFeeId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<CaseFee>(request.CaseFeeId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CaseFee>
        {
            public Request(int caseFeeId)
            {
                CaseFeeId = caseFeeId;
            }

            public int CaseFeeId { get; }
        }
    }
}
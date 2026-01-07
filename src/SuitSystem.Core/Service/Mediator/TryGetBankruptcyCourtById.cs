using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetBankruptcyCourtById : RequestHandler<TryGetBankruptcyCourtById.Request, BankruptcyCourt>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetBankruptcyCourtById(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        [CanBeNull]
        protected override BankruptcyCourt Handle(Request request)
        {
            if (request.BankruptcyCourtId <= 0)
            {
                return null;
            }

            return _cachingRepository
                .TryGetById<BankruptcyCourt>(request.BankruptcyCourtId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCourt>
        {
            public Request(int bankruptcyCourtId)
            {
                BankruptcyCourtId = bankruptcyCourtId;
            }

            public int BankruptcyCourtId { get; }
        }
    }
}
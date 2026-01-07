using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetPenaltyAndInterestRateById : RequestHandler<TryGetPenaltyAndInterestRateById.Request, PenaltyAndInterestRate>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetPenaltyAndInterestRateById(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        [CanBeNull]
        protected override PenaltyAndInterestRate Handle(Request request)
        {
            if (request.PenaltyAndInterestRateId <= 0)
            {
                return null;
            }

            return _cachingRepository
                .TryGetById<PenaltyAndInterestRate>(request.PenaltyAndInterestRateId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PenaltyAndInterestRate>
        {
            public Request(int entityId)
            {
                PenaltyAndInterestRateId = entityId;
            }

            public int PenaltyAndInterestRateId { get; }
        }
    }
}
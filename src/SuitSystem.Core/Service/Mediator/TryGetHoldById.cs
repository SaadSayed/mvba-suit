using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetHoldById : RequestHandler<TryGetHoldById.Request, Hold>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetHoldById(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        [CanBeNull]
        protected override Hold Handle(Request request)
        {
            if (request.HoldId <= 0)
            {
                return null;
            }

            return _cachingRepository
                .TryGetById<Hold>(request.HoldId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Hold>
        {
            public Request(int holdId)
            {
                HoldId = holdId;
            }

            public int HoldId { get; }
        }
    }
}
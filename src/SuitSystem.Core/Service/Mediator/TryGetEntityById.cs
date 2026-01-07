using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetEntityById : RequestHandler<TryGetEntityById.Request, Entity>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetEntityById(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        [CanBeNull]
        protected override Entity Handle(Request request)
        {
            if (request.EntityId <= 0)
            {
                return null;
            }

            return _cachingRepository
                .TryGetById<Entity>(request.EntityId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Entity>
        {
            public Request(int entityId)
            {
                EntityId = entityId;
            }

            public int EntityId { get; }
        }
    }
}
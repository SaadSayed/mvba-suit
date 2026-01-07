using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetEntityByKey : RequestHandler<TryGetEntityByKey.Request, Entity>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetEntityByKey(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        [CanBeNull]
        private Entity LoadEntity(string entityKey)
        {
            if (entityKey.IsNullOrEmpty(true))
            {
                return null;
            }

            var result = _cachingRepository.TryGetByKey<Entity>(entityKey);
            return result;
        }

        protected override Entity Handle(Request request)
        {
            return LoadEntity(request.EntityKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Entity>
        {
            public Request(string entityKey)
            {
                EntityKey = entityKey;
            }

            public string EntityKey { get; }
        }
    }
}
using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetHoldByKey : RequestHandler<TryGetHoldByKey.Request, Hold>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetHoldByKey(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        [CanBeNull]
        protected override Hold Handle(Request request)
        {
            if (string.IsNullOrEmpty(request.Key))
            {
                return null;
            }

            var result = _cachingRepository.TryGetByKey<Hold>(request.Key);
            return result;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Hold>
        {
            public Request(string key)
            {
                Key = key;
            }

            public string Key { get; }
        }
    }
}
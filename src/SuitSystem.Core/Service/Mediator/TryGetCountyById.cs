using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetCountyById : RequestHandler<TryGetCountyById.Request, County>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetCountyById(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        [CanBeNull]
        protected override County Handle(Request request)
        {
            if (request.CountyId <= 0)
            {
                return null;
            }

            return _cachingRepository
                .TryGetById<County>(request.CountyId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<County>
        {
            public Request(int countyId)
            {
                CountyId = countyId;
            }

            public int CountyId { get; }
        }
    }
}
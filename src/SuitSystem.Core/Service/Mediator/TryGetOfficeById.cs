using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetOfficeById : RequestHandler<TryGetOfficeById.Request, Office>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetOfficeById(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        [CanBeNull]
        protected override Office Handle(Request request)
        {
            if (request.OfficeId <= 0)
            {
                return null;
            }

            return _cachingRepository
                .TryGetById<Office>(request.OfficeId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Office>
        {
            public Request(int officeId)
            {
                OfficeId = officeId;
            }

            public int OfficeId { get; }
        }
    }
}
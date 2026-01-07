using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetEFileTexasDocumentById : RequestHandler<TryGetEFileTexasDocumentById.Request, EFileTexasDocument>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetEFileTexasDocumentById(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        [CanBeNull]
        protected override EFileTexasDocument Handle(Request request)
        {
            if (request.EFileTexasDocumentId <= 0)
            {
                return null;
            }

            return _cachingRepository
                .TryGetById<EFileTexasDocument>(request.EFileTexasDocumentId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasDocument>
        {
            public Request(int documentId)
            {
                EFileTexasDocumentId = documentId;
            }

            public int EFileTexasDocumentId { get; }
        }
    }
}
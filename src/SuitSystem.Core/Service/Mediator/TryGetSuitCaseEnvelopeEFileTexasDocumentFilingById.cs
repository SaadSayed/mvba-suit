using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSuitCaseEnvelopeEFileTexasDocumentFilingById : RequestHandler<TryGetSuitCaseEnvelopeEFileTexasDocumentFilingById.Request, EFileTexasDocumentFiling>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSuitCaseEnvelopeEFileTexasDocumentFilingById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override EFileTexasDocumentFiling Handle(Request request)
        {
            if (request.EFileTexasDocumentId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<EFileTexasDocumentFiling>(request.EFileTexasDocumentId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasDocumentFiling>
        {
            public Request(int documentId)
            {
                EFileTexasDocumentId = documentId;
            }

            public int EFileTexasDocumentId { get; }
        }
    }
}
using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetLegalDocumentById : RequestHandler<TryGetLegalDocumentById.Request, LegalDocument>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetLegalDocumentById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override LegalDocument Handle(Request request)
        {
            if (request.LegalDocumentId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<LegalDocument>(request.LegalDocumentId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LegalDocument>
        {
            public Request(int legalDocumentId)
            {
                LegalDocumentId = legalDocumentId;
            }

            public int LegalDocumentId { get; }
        }
    }
}
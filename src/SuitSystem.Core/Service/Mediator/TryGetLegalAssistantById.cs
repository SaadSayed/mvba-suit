using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetLegalAssistantById : RequestHandler<TryGetLegalAssistantById.Request, LegalAssistant>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetLegalAssistantById(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        protected override LegalAssistant Handle(Request request)
        {
            return _cachingRepository
                .TryGetById<LegalAssistant>(request.LegalAssistantId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LegalAssistant>
        {
            public Request(int legalAssistantId)
            {
                LegalAssistantId = legalAssistantId;
            }

            public int LegalAssistantId { get; }
        }
    }
}
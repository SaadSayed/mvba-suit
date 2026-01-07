using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetLegalAssistantById : RequestHandler<GetLegalAssistantById.Request, LegalAssistant>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetLegalAssistantById(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        [CanBeNull]
        private LegalAssistant LoadLegalAssistant(int id)
        {
            if (id == 0)
            {
                return null;
            }

            var result = _cachingRepository.GetById<LegalAssistant>(id);
            return result;
        }

        protected override LegalAssistant Handle(Request request)
        {
            return LoadLegalAssistant(request.Id);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LegalAssistant>
        {
            public Request(int id)
            {
                Id = id;
            }

            public int Id { get; }
        }
    }
}
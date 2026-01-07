using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetLegalAssistantByKey : RequestHandler<TryGetLegalAssistantByKey.Request, LegalAssistant>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetLegalAssistantByKey(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        [CanBeNull]
        private LegalAssistant LoadLegalAssistant(string legalAssistantKey)
        {
            if (legalAssistantKey.IsNullOrEmpty(true))
            {
                return null;
            }

            var result = _cachingRepository.TryGetByKey<LegalAssistant>(legalAssistantKey);
            return result;
        }

        protected override LegalAssistant Handle(Request request)
        {
            return LoadLegalAssistant(request.LegalAssistantKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LegalAssistant>
        {
            public Request(string legalAssistantKey)
            {
                LegalAssistantKey = legalAssistantKey?.ToLower();
            }

            public string LegalAssistantKey { get; }
        }
    }
}
using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSubjurisdictionByKey : RequestHandler<TryGetSubjurisdictionByKey.Request, Subjurisdiction>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSubjurisdictionByKey(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        [CanBeNull]
        private Subjurisdiction LoadSubjurisdiction(string subjurisdictionKey)
        {
            if (subjurisdictionKey.IsNullOrEmpty(true))
            {
                return null;
            }

            if (!subjurisdictionKey.StartsWith("L"))
            {
                return null;
            }

            var result = _cachingRepository.TryGetByKey<Subjurisdiction>(subjurisdictionKey);
            return result;
        }

        protected override Subjurisdiction Handle(Request request)
        {
            return LoadSubjurisdiction(request.SubjurisdictionKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Subjurisdiction>
        {
            public Request(string subjurisdictionKey)
            {
                SubjurisdictionKey = subjurisdictionKey?.ToUpper();
            }

            public string SubjurisdictionKey { get; }
        }
    }
}
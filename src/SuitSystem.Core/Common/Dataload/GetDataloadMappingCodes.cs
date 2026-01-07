using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class GetDataloadMappingCodes : RequestHandler<GetDataloadMappingCodes.Request, JurisdictionDataloadMappingCodes>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDataloadMappingCodes(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private JurisdictionDataloadMappingCodes Get(string jurisdictionKey)
        {
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                return session.Load<JurisdictionDataloadMappingCodes>(jurisdictionKey.ToFullyQualifiedRavenDbId<JurisdictionDataloadMappingCodes>()) 
                       ?? new JurisdictionDataloadMappingCodes
                        {
                            JurisdictionKey = jurisdictionKey
                        };
            }
        }

        protected override JurisdictionDataloadMappingCodes Handle(Request request)
        {
            return Get(request.JurisdictionKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<JurisdictionDataloadMappingCodes>
        {
            public Request([NotNull] string jurisdictionKey)
            {
                JurisdictionKey = jurisdictionKey;
            }

            public string JurisdictionKey { get; }
        }
    }
}
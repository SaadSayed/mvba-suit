using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetCommonClaimsAgentById : RequestHandler<TryGetCommonClaimsAgentById.Request, RavenCommonClaimsAgent>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetCommonClaimsAgentById(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        [CanBeNull]
        protected override RavenCommonClaimsAgent Handle(Request request)
        {
            return _ravenDbRepository
                .Get<RavenCommonClaimsAgent>(request.CommonClaimsAgentId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenCommonClaimsAgent>
        {
            public Request(string commonClaimsAgentId)
            {
                CommonClaimsAgentId = commonClaimsAgentId;
            }

            public string CommonClaimsAgentId { get; }
        }
    }
}
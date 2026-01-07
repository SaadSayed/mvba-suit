using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetAllCommonClaimsAgents : RequestHandler<GetAllCommonClaimsAgents.Request, IList<RavenCommonClaimsAgent>>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAllCommonClaimsAgents(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private IEnumerable<RavenCommonClaimsAgent> Get()
        {
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                return _ravenDbRepository.Query<RavenCommonClaimsAgent>(session).ToList();
            }
        }

        protected override IList<RavenCommonClaimsAgent> Handle(Request request)
        {
            return Get().ToList();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<RavenCommonClaimsAgent>>
        {
        }
    }
}
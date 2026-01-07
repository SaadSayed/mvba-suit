using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class TryGetUserLastActionFromRavenDb : RequestHandler<TryGetUserLastActionFromRavenDb.Request, RavenUserLastAction>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetUserLastActionFromRavenDb(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        [CanBeNull]
        private RavenUserLastAction Get(string userKey)
        {
            var @case = _ravenDbRepository.Get<RavenUserLastAction>(userKey);
            return @case;
        }

        protected override RavenUserLastAction Handle(Request request)
        {
            return Get(request.UserKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenUserLastAction>
        {
            public Request(string userKey)
            {
                UserKey = userKey;
            }

            public string UserKey { get; }
        }
    }
}
using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Raven;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class TryGetRavenReferenceFirmAttorneyLocationFromRavenDb : RequestHandler<TryGetRavenReferenceFirmAttorneyLocationFromRavenDb.Request, RavenReferenceFirmAttorneyLocation>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetRavenReferenceFirmAttorneyLocationFromRavenDb(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private RavenReferenceFirmAttorneyLocation Get(RavenControlNumber ravenControlNumber)
        {
            var firmLocation = _ravenDbRepository.Get<RavenReferenceFirmAttorneyLocation>(ravenControlNumber);
            return firmLocation;
        }

        protected override RavenReferenceFirmAttorneyLocation Handle(Request request)
        {
            return Get(request.RavenControlNumber);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenReferenceFirmAttorneyLocation>
        {
            public Request(RavenControlNumber ravenControlNumber)
            {
                RavenControlNumber = ravenControlNumber;
            }

            public RavenControlNumber RavenControlNumber { get; }
        }
    }
}
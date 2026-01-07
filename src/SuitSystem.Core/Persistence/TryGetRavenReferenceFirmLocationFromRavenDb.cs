using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Raven;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class TryGetRavenReferenceFirmLocationFromRavenDb : RequestHandler<TryGetRavenReferenceFirmLocationFromRavenDb.Request, RavenReferenceFirmLocation>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetRavenReferenceFirmLocationFromRavenDb(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private RavenReferenceFirmLocation Get(RavenControlNumber ravenControlNumber)
        {
            var firmLocation = _ravenDbRepository.Get<RavenReferenceFirmLocation>(ravenControlNumber);
            return firmLocation;
        }

        protected override RavenReferenceFirmLocation Handle(Request request)
        {
            return Get(request.RavenControlNumber);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenReferenceFirmLocation>
        {
            public Request(RavenControlNumber ravenControlNumber)
            {
                RavenControlNumber = ravenControlNumber;
            }

            public RavenControlNumber RavenControlNumber { get; }
        }
    }
}
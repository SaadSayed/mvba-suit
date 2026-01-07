using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Raven;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class TryGetRavenReferenceFirmFromRavenDb : RequestHandler<TryGetRavenReferenceFirmFromRavenDb.Request, RavenReferenceFirm>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetRavenReferenceFirmFromRavenDb(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private RavenReferenceFirm Get(RavenControlNumber ravenControlNumber)
        {
            var firm = _ravenDbRepository.Get<RavenReferenceFirm>(ravenControlNumber);
            return firm;
        }

        protected override RavenReferenceFirm Handle(Request request)
        {
            return Get(request.RavenControlNumber);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenReferenceFirm>
        {
            public Request(RavenControlNumber ravenControlNumber)
            {
                RavenControlNumber = ravenControlNumber;
            }

            public RavenControlNumber RavenControlNumber { get; }
        }
    }
}
using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class TryGetRavenReferenceFirmAttorneyFromRavenDb : RequestHandler<TryGetRavenReferenceFirmAttorneyFromRavenDb.Request, RavenReferenceFirmAttorney>
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetRavenReferenceFirmAttorneyFromRavenDb(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        private RavenReferenceFirmAttorney Get(string barNumber)
        {
            var firmAttorney = _ravenDbRepository.Get<RavenReferenceFirmAttorney>(barNumber);
            return firmAttorney;
        }

        protected override RavenReferenceFirmAttorney Handle(Request request)
        {
            return Get(request.BarNumber);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenReferenceFirmAttorney>
        {
            public Request(string barNumber)
            {
                BarNumber = barNumber;
            }

            public string BarNumber { get; }
        }
    }
}
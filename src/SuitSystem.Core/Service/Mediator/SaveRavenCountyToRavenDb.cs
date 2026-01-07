using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveRavenCountyToRavenDb : RequestHandler<SaveRavenCountyToRavenDb.Request, Alert>
    {
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveRavenCountyToRavenDb(
            IRavenDbSaveService ravenDbSaveService)
        {
            _ravenDbSaveService = ravenDbSaveService;
        }

        protected override Alert Handle(Request request)
        {
            var ravenCounty = request.County;
            _ravenDbSaveService.Save(ravenCounty);
            return Alert.Empty();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(RavenCounty county)
            {
                County = county;
            }

            public RavenCounty County { get; }
        }
    }
}
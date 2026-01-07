using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveRavenSuitCaseTractToRavenDb : RequestHandler<SaveRavenSuitCaseTractToRavenDb.Request, Alert>
    {
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveRavenSuitCaseTractToRavenDb(
            IRavenDbSaveService ravenDbSaveService)
        {
            _ravenDbSaveService = ravenDbSaveService;
        }

        protected override Alert Handle(Request request)
        {
            var SuitCaseTract = request.Tract;
            _ravenDbSaveService.Save(SuitCaseTract);
            return Alert.Empty();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(RavenSuitCaseTract tract)
            {
                Tract = tract;
            }

            public RavenSuitCaseTract Tract { get; }
        }
    }
}
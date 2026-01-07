using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveRavenBankruptcyCaseTractToRavenDb : RequestHandler<SaveRavenBankruptcyCaseTractToRavenDb.Request, Alert>
    {
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveRavenBankruptcyCaseTractToRavenDb(
            IRavenDbSaveService ravenDbSaveService)
        {
            _ravenDbSaveService = ravenDbSaveService;
        }

        protected override Alert Handle(Request request)
        {
            var bankruptcyCaseTract = request.Tract;
            _ravenDbSaveService.Save(bankruptcyCaseTract);
            return Alert.Empty();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(RavenBankruptcyCaseTract tract)
            {
                Tract = tract;
            }

            public RavenBankruptcyCaseTract Tract { get; }
        }
    }
}
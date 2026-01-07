using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveRavenUserLastActionToRavenDb : RequestHandler<SaveRavenUserLastActionToRavenDb.Request, Alert>
    {
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveRavenUserLastActionToRavenDb(
            IRavenDbSaveService ravenDbSaveService)
        {
            _ravenDbSaveService = ravenDbSaveService;
        }

        protected override Alert Handle(Request request)
        {
            _ravenDbSaveService.Save(request.LastAction);
            return Alert.Empty();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(RavenUserLastAction lastAction)
            {
                LastAction = lastAction;
            }

            public RavenUserLastAction LastAction { get; }
        }
    }
}
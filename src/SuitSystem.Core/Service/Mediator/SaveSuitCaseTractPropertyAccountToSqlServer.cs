using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseTractPropertyAccountToSqlServer : RequestHandler<SaveSuitCaseTractPropertyAccountToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseTractPropertyAccountToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var tractPropertyAccount = request.TractPropertyAccount;
            tractPropertyAccount.Tract.SavedToRavenDb = false;  // stored on the Tract in ravendb

            var alert = _saveService
                .Save(tractPropertyAccount); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(TractPropertyAccount tractPropertyAccount)
            {
                TractPropertyAccount = tractPropertyAccount;
            }

            public TractPropertyAccount TractPropertyAccount { get; }
        }
    }
}
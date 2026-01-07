using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveBankruptcyCasePropertyAccountToSqlServer : RequestHandler<SaveBankruptcyCasePropertyAccountToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveBankruptcyCasePropertyAccountToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var bankruptcyPropertyAccount = request.BankruptcyPropertyAccount;
            bankruptcyPropertyAccount.BankruptcyTract.SavedToRavenDb = false;  // stored on the Tract in RavenDB

            var alert = _saveService.Save(bankruptcyPropertyAccount);

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(BankruptcyPropertyAccount bankruptcyPropertyAccount)
            {
                BankruptcyPropertyAccount = bankruptcyPropertyAccount;
            }

            public BankruptcyPropertyAccount BankruptcyPropertyAccount { get; }
        }
    }
}
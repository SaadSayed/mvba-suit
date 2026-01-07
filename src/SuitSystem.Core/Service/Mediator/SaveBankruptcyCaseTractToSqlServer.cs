using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveBankruptcyCaseTractToSqlServer : RequestHandler<SaveBankruptcyCaseTractToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveBankruptcyCaseTractToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var bankruptcyTract = request.BankruptcyTract;
            bankruptcyTract.SavedToRavenDb = false; // not stored on the Case in RavenDB

            var alert = _saveService
                .Save(bankruptcyTract); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(BankruptcyTract bankruptcyTract)
            {
                BankruptcyTract = bankruptcyTract;
            }

            public BankruptcyTract BankruptcyTract { get; }
        }
    }
}
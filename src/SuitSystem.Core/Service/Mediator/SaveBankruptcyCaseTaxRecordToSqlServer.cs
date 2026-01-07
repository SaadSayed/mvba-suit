using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveBankruptcyCaseTaxRecordToSqlServer : RequestHandler<SaveBankruptcyCaseTaxRecordToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveBankruptcyCaseTaxRecordToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var requestBankruptcyTaxRecord = request.BankruptcyTaxRecord;
            var bankruptcyTract = requestBankruptcyTaxRecord.BankruptcyPropertyAccount.BankruptcyTract;
            bankruptcyTract.SavedToRavenDb = false;  // stored on the Tract in RavenDB

            var alert = _saveService
                .Save(requestBankruptcyTaxRecord); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(BankruptcyTaxRecord bankruptcyTaxRecord)
            {
                BankruptcyTaxRecord = bankruptcyTaxRecord;
            }

            public BankruptcyTaxRecord BankruptcyTaxRecord { get; }
        }
    }
}
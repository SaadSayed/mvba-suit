using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveBankruptcyCaseClaimTaxRecordToSqlServer : RequestHandler<SaveBankruptcyCaseClaimTaxRecordToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveBankruptcyCaseClaimTaxRecordToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var requestBankruptcyClaimTaxRecord = request.BankruptcyClaimTaxRecord;
            var bankruptcyTract = requestBankruptcyClaimTaxRecord.BankruptcyPropertyAccount.BankruptcyTract;
            bankruptcyTract.SavedToRavenDb = false;  // stored on the Tract in RavenDB

            var alert = _saveService
                .Save(requestBankruptcyClaimTaxRecord); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(BankruptcyClaimTaxRecord bankruptcyClaimTaxRecord)
            {
                BankruptcyClaimTaxRecord = bankruptcyClaimTaxRecord;
            }

            public BankruptcyClaimTaxRecord BankruptcyClaimTaxRecord { get; }
        }
    }
}
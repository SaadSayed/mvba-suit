using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseTractTaxRecordToSqlServer : RequestHandler<SaveSuitCaseTractTaxRecordToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseTractTaxRecordToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var tractTaxRecord = request.TractTaxRecord;
            tractTaxRecord.TractPropertyAccount.Tract.SavedToRavenDb = false; // stored on the Tract in ravendb

            var alert = _saveService
                .Save(tractTaxRecord); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(TractTaxRecord tractTaxRecord)
            {
                TractTaxRecord = tractTaxRecord;
            }

            public TractTaxRecord TractTaxRecord { get; }
        }
    }
}
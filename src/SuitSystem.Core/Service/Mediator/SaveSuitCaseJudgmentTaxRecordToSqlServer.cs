using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseJudgmentTaxRecordToSqlServer : RequestHandler<SaveSuitCaseJudgmentTaxRecordToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseJudgmentTaxRecordToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var tract = request.JudgmentTaxRecord.TractPropertyAccount.Tract;
            tract.SavedToRavenDb = false; // stored on the Tract in ravendb
            var suitCase = tract.Case;
            suitCase.SavedToRavenDb = false; // some JudgmentTaxRecord info is stored on the Case in ravendb

            var alert = _saveService
                .Save(request.JudgmentTaxRecord); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(JudgmentTaxRecord judgmentTaxRecord)
            {
                JudgmentTaxRecord = judgmentTaxRecord;
            }

            public JudgmentTaxRecord JudgmentTaxRecord { get; }
        }
    }
}
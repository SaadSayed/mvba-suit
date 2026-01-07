using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseEFileTexasLeadDocumentOptionalServiceToSqlServer : RequestHandler<SaveSuitCaseEFileTexasLeadDocumentOptionalServiceToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseEFileTexasLeadDocumentOptionalServiceToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var suitCase = request.EFileTexasLeadDocumentOptionalService.EFileTexasDocument.EFileTexasDocumentFiling.EFileTexasCaseFilingEnvelope.Case;
            suitCase.SavedToRavenDb = false;

            var alert = _saveService
                .Save(request.EFileTexasLeadDocumentOptionalService); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(EFileTexasLeadDocumentOptionalService eFileTexasLeadDocumentOptionalService)
            {
                EFileTexasLeadDocumentOptionalService = eFileTexasLeadDocumentOptionalService;
            }

            public EFileTexasLeadDocumentOptionalService EFileTexasLeadDocumentOptionalService { get; }
        }
    }
}
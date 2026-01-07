using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseEFileTexasDocumentFilingToSqlServer : RequestHandler<SaveSuitCaseEFileTexasDocumentFilingToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseEFileTexasDocumentFilingToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var documentFiling = request.EFileTexasDocumentFiling;
            var suitCase = documentFiling.EFileTexasCaseFilingEnvelope.Case;
            suitCase.SavedToRavenDb = false;

            var alert = _saveService
                .Save(documentFiling); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(EFileTexasDocumentFiling eFileTexasDocumentFiling)
            {
                EFileTexasDocumentFiling = eFileTexasDocumentFiling;
            }

            public EFileTexasDocumentFiling EFileTexasDocumentFiling { get; }
        }
    }
}
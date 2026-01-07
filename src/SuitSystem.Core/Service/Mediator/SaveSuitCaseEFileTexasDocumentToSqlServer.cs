using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseEFileTexasDocumentToSqlServer : RequestHandler<SaveSuitCaseEFileTexasDocumentToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseEFileTexasDocumentToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var suitCase = request.EFileTexasDocument.EFileTexasDocumentFiling.EFileTexasCaseFilingEnvelope.Case;
            suitCase.SavedToRavenDb = false;

            var alert = _saveService
                .Save(request.EFileTexasDocument); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(EFileTexasDocument eFileTexasDocument)
            {
                EFileTexasDocument = eFileTexasDocument;
            }

            public EFileTexasDocument EFileTexasDocument { get; }
        }
    }
}
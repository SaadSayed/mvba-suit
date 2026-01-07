using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveLegalAssistantToSqlServer : RequestHandler<SaveLegalAssistantToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveLegalAssistantToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            return _saveService
                .Save(request.LegalAssistant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(LegalAssistant legalAssistant)
            {
                LegalAssistant = legalAssistant;
            }

            public LegalAssistant LegalAssistant { get; }
        }
    }
}
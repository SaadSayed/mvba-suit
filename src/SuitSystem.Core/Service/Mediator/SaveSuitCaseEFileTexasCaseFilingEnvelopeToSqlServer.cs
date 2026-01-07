using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveSuitCaseEFileTexasCaseFilingEnvelopeToSqlServer : RequestHandler<SaveSuitCaseEFileTexasCaseFilingEnvelopeToSqlServer.Request, Alert>
    {
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveSuitCaseEFileTexasCaseFilingEnvelopeToSqlServer(
            ISaveService saveService)
        {
            _saveService = saveService;
        }

        protected override Alert Handle(Request request)
        {
            var envelope = request.EFileTexasCaseFilingEnvelope;
            var suitCase = envelope.Case;
            suitCase.SavedToRavenDb = false;

            var alert = _saveService
                .Save(envelope); // .SavedToRavenDb might change

            return alert;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(EFileTexasCaseFilingEnvelope eFileTexasCaseFilingEnvelope)
            {
                EFileTexasCaseFilingEnvelope = eFileTexasCaseFilingEnvelope;
            }

            public EFileTexasCaseFilingEnvelope EFileTexasCaseFilingEnvelope { get; }
        }
    }
}
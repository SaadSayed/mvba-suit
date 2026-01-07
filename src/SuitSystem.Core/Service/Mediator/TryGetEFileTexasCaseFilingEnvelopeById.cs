using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetEFileTexasCaseFilingEnvelopeById : RequestHandler<TryGetEFileTexasCaseFilingEnvelopeById.Request, EFileTexasCaseFilingEnvelope>
    {

        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetEFileTexasCaseFilingEnvelopeById(
            IRepository repository)
        {
            _repository = repository;
        }

        protected override EFileTexasCaseFilingEnvelope Handle(Request request)
        {
            return _repository
                .TryGet<EFileTexasCaseFilingEnvelope>(request.EFileTexasCaseFilingEnvelopeId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasCaseFilingEnvelope>
        {
            public Request(int eFileTexasCaseFilingEnvelopeId)
            {
                EFileTexasCaseFilingEnvelopeId = eFileTexasCaseFilingEnvelopeId;
            }

            public int EFileTexasCaseFilingEnvelopeId { get; }
        }
    }
}
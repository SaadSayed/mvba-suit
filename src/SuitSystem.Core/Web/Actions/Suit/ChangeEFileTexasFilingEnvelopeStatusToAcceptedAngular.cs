using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class ChangeEFileTexasFilingEnvelopeStatusToAcceptedAngular : RequestHandler<ChangeEFileTexasFilingEnvelopeStatusToAcceptedAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ChangeEFileTexasFilingEnvelopeStatusToAcceptedAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Change(EFileTexasCaseFilingEnvelope envelope)
        {
            foreach (var filing in envelope.EFileTexasDocumentFilings)
            {
                filing.DateCompleted = _mediator.CurrentDateTime();
                filing.Reason = null;
                filing.Status = EFileTexasFilingStatus.Accepted;
                _mediator.SaveToSqlServer(filing);
            }

            var alert = _mediator.SaveToSqlServer(envelope);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var envelope = _mediator.GetEFileTexasCaseFilingEnvelope(request.Id); // checked

            return Change(envelope);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(EFileTexasCaseFilingEnvelope))]
            public string Id { get; set; } = "";
        }
    }
}
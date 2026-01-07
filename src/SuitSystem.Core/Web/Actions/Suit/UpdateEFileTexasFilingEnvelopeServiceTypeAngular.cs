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
    public sealed class UpdateEFileTexasFilingEnvelopeServiceTypeAngular : RequestHandler<UpdateEFileTexasFilingEnvelopeServiceTypeAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateEFileTexasFilingEnvelopeServiceTypeAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Update(EFileTexasCaseFilingEnvelope envelope, EFileTexasEnvelopeServiceType serviceType)
        {
            if (envelope.Status != EFileTexasEnvelopeStatus.Draft)
            {
                return Alert.Failure("Service type can only be changed on Draft filings.");
            }

            envelope.ServiceType = serviceType;
            var result = _mediator.SaveToSqlServer(envelope);
            return result.IsSuccess() 
                ? Alert.Success(envelope.ServiceType == EFileTexasEnvelopeServiceType.FileAndServe ? "Envelope will be sent to the court and service performed." : "Only service will be performed.")
                : Alert.Failure(result.ToString());
        }
        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var envelope = _mediator.GetEFileTexasCaseFilingEnvelope(request.EnvelopeId); // checked
            var serviceType = EFileTexasEnvelopeServiceType.GetFor(request.SelectedServiceTypeKey); // checked

            return Update(envelope, serviceType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(EFileTexasEnvelopeServiceType))]
            public string SelectedServiceTypeKey { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(EFileTexasCaseFilingEnvelope))]
            public string EnvelopeId { get; set; } = "";
        }
    }
}
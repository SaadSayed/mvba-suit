using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class ChangeEFileTexasFilingEnvelopeStatusToCancelledAngular : RequestHandler<ChangeEFileTexasFilingEnvelopeStatusToCancelledAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ChangeEFileTexasFilingEnvelopeStatusToCancelledAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Change(EFileTexasCaseFilingEnvelope eFileTexasCaseFilingEnvelope)
        {
            eFileTexasCaseFilingEnvelope.DateCancelled = _mediator.CurrentDateTime();
            eFileTexasCaseFilingEnvelope.LastUpdatedAt = _mediator.CurrentDateTime();
            eFileTexasCaseFilingEnvelope.LastUpdatedBy = _mediator.CurrentUser();
            var notification = new Notification();
            foreach (var filing in eFileTexasCaseFilingEnvelope.EFileTexasDocumentFilings)
            {
                filing.Status = EFileTexasFilingStatus.Cancelled;
                var result = _mediator.SaveToSqlServer(filing);
                notification.Add(result.ToNotification());
            }

            var saveResult = _mediator.SaveToSqlServer(eFileTexasCaseFilingEnvelope);
            notification.Add(saveResult.ToNotification());
            return notification.ToAlert();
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
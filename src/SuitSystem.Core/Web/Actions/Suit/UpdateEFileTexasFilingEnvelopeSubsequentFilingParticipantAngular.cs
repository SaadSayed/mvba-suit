using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class UpdateEFileTexasFilingEnvelopeSubsequentFilingParticipantAngular : RequestHandler<UpdateEFileTexasFilingEnvelopeSubsequentFilingParticipantAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateEFileTexasFilingEnvelopeSubsequentFilingParticipantAngular(
            IMediator mediator,
            ISaveService saveService)
        {
            _mediator = mediator;
            _saveService = saveService;
        }

        private Alert Update(Request request, EFileTexasCaseFilingEnvelope envelope)
        {
            if (envelope.Status != EFileTexasEnvelopeStatus.Draft)
            {
                return Alert.Failure("Subsequent Filing Participants can only be changed on Draft filings.");
            }

            return request.Selected
                ? AddSubsequentFilingParticipant(request, envelope)
                : RemoveSubsequentFilingParticipant(request, envelope);
        }

        private Alert AddSubsequentFilingParticipant(Request model, EFileTexasCaseFilingEnvelope envelope)
        {
            var filingParticipant = new EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant
            {
                ParticipantId = model.Id
            };
            envelope.SubsequentFilingParticipants.Add(filingParticipant);
            var result = _saveService.Save(filingParticipant);
            if (result.IsSuccess())
            {
                result = _mediator.SaveToSqlServer(envelope);
            }

            return result.IsSuccess() ? Alert.Success("Party will be included when the filing is submitted.") : Alert.Failure(result.Text);
        }

        private Alert RemoveSubsequentFilingParticipant(Request model, EFileTexasCaseFilingEnvelope envelope)
        {
            var match = envelope.SubsequentFilingParticipants.Where(x => x.ParticipantId == model.Id).ToList();
            foreach (var participantId in match)
            {
                _saveService.Delete<EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant>(participantId.Id);
                envelope.SubsequentFilingParticipants.Remove(participantId);
            }

            var result = _mediator.SaveToSqlServer(envelope);
            return result.IsSuccess() ? Alert.Success("Participant will not be included when the filing is submitted.") : Alert.Failure(result.Text);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var envelope = _mediator.GetEFileTexasCaseFilingEnvelope(request.EnvelopeId); // checked

            return Update(request, envelope);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public int Id { get; set; }
            public bool Selected { get; set; }
            [TsNotNull, NotNull, ValidationType(typeof(EFileTexasCaseFilingEnvelope))]
            public string EnvelopeId { get; set; } = "";
        }
    }
}
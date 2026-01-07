using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Utilities;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class CancelEFileTexasFilingEnvelopeAngular : RequestHandler<CancelEFileTexasFilingEnvelopeAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly string _suitMessageDirectory;

        [System.Diagnostics.DebuggerStepThrough]
        public CancelEFileTexasFilingEnvelopeAngular(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
            _ravenDbMessageRepository = ravenDbMessageRepository;
            _suitMessageDirectory = PathUtility.SuitMessages;
        }

        private Alert Cancel(EFileTexasCaseFilingEnvelope envelope)
        {
            var messageRequest = envelope.MessageId is null ? null : _ravenDbRepository.Get<MessageRequest>(envelope.MessageId);
            if (messageRequest is null)
            {
                envelope.Submitter = null;
                envelope.DateQueued = null;
                envelope.ErrorMessage = null;
                envelope.DateCancelled = _mediator.CurrentDateTime();
                foreach (var filing in envelope.EFileTexasDocumentFilings)
                {
                    ChangeStatusToCancelled(filing);
                }

                var Alert = _mediator.SaveToSqlServer(envelope);
                return Alert.ToAlert("Submission was cancelled.");
            }

            var liveHeaderFile = messageRequest.GetHeaderFileName(_suitMessageDirectory);
            var erroredHeaderFile = messageRequest.GetHeaderFileName(Path.Combine(_suitMessageDirectory, "Errors"));
            var dataFile = messageRequest.GetDataFileName(_suitMessageDirectory);

            var success = false;
            if (_mediator.DeleteFile(liveHeaderFile) || _mediator.DeleteFile(erroredHeaderFile))
            {
                _mediator.DeleteFile(dataFile);
                _ravenDbMessageRepository.Delete(messageRequest);
                success = true;
                envelope.Submitter = null;
                envelope.DateQueued = null;
                envelope.ErrorMessage = null;
                envelope.DateCancelled = _mediator.CurrentDateTime();
                foreach (var filing in envelope.EFileTexasDocumentFilings)
                {
                    ChangeStatusToCancelled(filing);
                }
            }

            if (!success)
            {
                return Alert.Failure("Unable to cancel the submission");
            }

            var result = _mediator.SaveToSqlServer(envelope);
            return result.ToAlert("Submission was cancelled");
        }

        private void ChangeStatusToCancelled(EFileTexasDocumentFiling filing)
        {
            var eFileTexasCaseFilingEnvelope = filing.EFileTexasCaseFilingEnvelope;
            eFileTexasCaseFilingEnvelope.DateCancelled = _mediator.CurrentDateTime();
            eFileTexasCaseFilingEnvelope.LastUpdatedAt = _mediator.CurrentDateTime();
            eFileTexasCaseFilingEnvelope.LastUpdatedBy = _mediator.CurrentUser();
            filing.Status = EFileTexasFilingStatus.Cancelled;
            _mediator.SaveToSqlServer(filing);
            _mediator.SaveToSqlServer(eFileTexasCaseFilingEnvelope);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var envelope = _mediator.GetEFileTexasCaseFilingEnvelope(request.Id); // checked

            return Cancel(envelope);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(EFileTexasCaseFilingEnvelope))]
            public string Id { get; set; } = "";
        }
    }
}
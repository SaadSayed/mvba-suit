using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class SubmitEFileTexasFilingEnvelopeAngular : RequestHandler<SubmitEFileTexasFilingEnvelopeAngular.Request, Alert>
    {
        private const string BaseDirectoryKey = "SuitSystem.UploadTexFilingsDirectory";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SubmitEFileTexasFilingEnvelopeAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Submit(EFileTexasCaseFilingEnvelope envelope)
        {
            var hasPendingFilings = envelope.Case.EFileTexasCaseFilingEnvelopes.Any(x => x.Status == EFileTexasEnvelopeStatus.Queued || (x.Status == EFileTexasEnvelopeStatus.Submitted && x.EFileTexasDocumentFilings.Any(y => y.DateCompleted is null && x.DateCancelled is null)));

            if (envelope.Case.IsInitialFiling && hasPendingFilings)
            {
                return Alert.Failure("Cannot submit an Envelope while waiting for the result of another Envelope. This can cause the case to be created twice in eFileTexas.");
            }

            if (envelope.Case.IsSubsequentFiling && hasPendingFilings)
            {
                var integratedResult = _mediator.Send(new GetIsIntegratedCourt.Request(envelope.Case)).Result;
                if (!integratedResult.Item2.IsValid)
                {
                    return Alert.Failure(integratedResult.Item2.ErrorsAndWarnings);
                }

                var isIntegratedCourt = integratedResult.Item1;
                if (!isIntegratedCourt)
                {
                    var eFileTexasCaseResult = _mediator.LookupCaseInEFileTexas(envelope.Case);
                    if (eFileTexasCaseResult.Item1 is null)
                    {
                        return Alert.Failure("Cannot submit an Envelope while waiting for the result of another Envelope. This can cause the case to be created twice in eFileTexas. (B)");
                    }
                }
            }

            var canSubmitFiling = _mediator.Send(new CanSubmitFiling.Request(envelope.Case)).Result;
            if (!canSubmitFiling.Item2.IsValid || !canSubmitFiling.Item1)
            {
                if (!canSubmitFiling.Item2.IsValid)
                {
                    return Alert.Failure(canSubmitFiling.Item2.ErrorsAndWarnings);
                }

                return Alert.Failure("Cannot submit the envelope.");
            }

            if (envelope.Case.IsInitialFiling)
            {
                var otherEnvelopes = envelope.Case.EFileTexasCaseFilingEnvelopes.Where(x => x.Id != envelope.Id).ToList();
                if (otherEnvelopes.SelectMany(x => x.EFileTexasDocumentFilings).Any(x => x.Status == EFileTexasFilingStatus.Accepted))
                {
                    return Alert.Failure("Cannot submit because the Case does not have a cause number.");
                }
            }

            var submitter = _mediator.CurrentUser();
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (submitter is null)
                // ReSharper disable HeuristicUnreachableCode
            {
                return Alert.Failure("iMPACT doesn't know who you are... are you logged in?");
            }
            // ReSharper restore HeuristicUnreachableCode

            var notification = _mediator.Send(new QueueRequestToSubmitEFileTexasFiling.Request(envelope, BaseDirectoryKey)).Result;
            if (notification.IsValid)
            {
                notification = _mediator.SaveToSqlServer(envelope).ToNotification();
                if (notification.IsValid)
                {
                    return Alert.Success("Successfully queued the Envelope for "+envelope.ServiceType.Description+".");
                }
            }

            return notification.ToAlert();
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var envelope = _mediator.GetEFileTexasCaseFilingEnvelope(request.Id); // checked

            return Submit(envelope);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(EFileTexasCaseFilingEnvelope))]
            public string Id { get; set; } = "";
        }
    }
}
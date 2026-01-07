using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{

	[UsedImplicitly]
	public sealed class GetEfileTexasCase : RequestHandler<GetEfileTexasCase.Request>
	{

		private readonly IMediator _mediator;
		private readonly IRavenDbMessageRepository _messageRepository;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
		public GetEfileTexasCase(
			IMediator mediator,
			IRavenDbMessageRepository messageRepository,
            IRavenDbMessageRepository ravenDbMessageRepository)
		{
			_mediator = mediator;
			_messageRepository = messageRepository;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

		private void EnqueueRequest(Case @case)
		{
			if (@case.Inactive)
			{
				return;
			}

			if (@case.FilingCourt is null)
			{
				return;
			}

			if (!@case.FilingCourt.EFileTexasConfigurations.Any() || string.IsNullOrEmpty(@case.FilingCourt.EFileTexasCourt(@case.FilingCounty)?.Code))
			{
				return;
			}

			if (@case.CauseNumber is null)
			{
				return;
			}

			if (_mediator.Send(new ClearCachedEFileTexasItemsForThisCase.Request(@case)).Result)
			{
				_mediator.Send(new AddEntryToSession.Request(nameof(GetEfileTexasCaseAsync), @case.Id)).Wait();
				var userLoginName = _mediator.CurrentUser().LoginName;

                EnqueueRequestsToFetchMissingNFRCs(@case, userLoginName); // queue these first so that they have a chance to complete before the case fetch

                _messageRepository.Save(new GetEfileTexasCaseAsync.Request(@case.Id, @case.CauseNumber, _mediator.CurrentDate(), userLoginName), userLoginName);
            }
        }

        private void EnqueueRequestsToFetchMissingNFRCs(Case @case, string userLoginName)
        {
            if (_mediator.GetEFilingApi() != EFilingApi.USLegalPro)
            {
                return; // we can't process this type of message if the default is not US Legal Pro => no longer using their service
            }

            var envelopes = @case.EFileTexasCaseFilingEnvelopes;
            var filings = envelopes.SelectMany(x => x.EFileTexasDocumentFilings).ToList();
            var envelopeWithMissingNFRCs = filings
                .Where(x => null != x.EFileTexasCaseFilingEnvelope.DateSent 
                            && (null == x.DateCompleted)
                            && null == x.EFileTexasCaseFilingEnvelope.DateCancelled
                            && null != x.EFileTexasCaseFilingEnvelope.FilingEnvelopeId)
                .Select(x => x.EFileTexasCaseFilingEnvelope)
                .Distinct()
                .ToList();
            var currentTime = _mediator.CurrentDateTime();
            foreach (var envelope in envelopeWithMissingNFRCs)
            {
                if (!TryFetchEnvelopeFromUsLegalPro.EnvelopeWasSentLongEnoughAgo(currentTime, envelope.DateSent))
                {
                    continue;
                }

                if (envelope.FilingEnvelopeId is null)
                {
                    continue;
                }
                var request = new UsLegalProNfrcRequest { EnvelopeId = envelope.FilingEnvelopeId };
                _ravenDbMessageRepository.Save(request, MessageSource.Suit, MessageTaskType.UpdateData, userLoginName, MessagePriority.EFileTexasHandleCaseFilingResponse);
            }
        }

        protected override void Handle(Request request)
        {
            EnqueueRequest(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }


}
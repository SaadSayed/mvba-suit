using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.Mediator;

using TexasCourtFiling.Domain.eFileTexas.Messages;

using TypeGen.Core.TypeAnnotations;

using USLegalPro;
using USLegalPro.MvbaApiObjects;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class RefreshEFileTexasFilingEnvelopeAngular : RequestHandler<RefreshEFileTexasFilingEnvelopeAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IUsLegalProClient _usLegalProClient;

        [System.Diagnostics.DebuggerStepThrough]
        public RefreshEFileTexasFilingEnvelopeAngular(
            IMediator mediator,
            IUsLegalProClient usLegalProClient)
        {
            _mediator = mediator;
            _usLegalProClient = usLegalProClient;
        }

        private Alert Refresh(Case @case)
        {
            _mediator.Send(new ClearCachedEFileTexasItemsForThisCase.Request(@case, true)).Wait();
            TryFetchMissingNFRCs(@case);

            var notification = _mediator.GetCaseFromEFileTexas(@case);


            return notification.Item2.ToAlert();
        }
        private void TryFetchMissingNFRCs(Case @case)
        {
            var envelopes = @case.EFileTexasCaseFilingEnvelopes;
            var filings = envelopes.SelectMany(x => x.EFileTexasDocumentFilings).ToList();

            TryToFixMissingEnvelopeIds(@case);

            var envelopeWithMissingNFRCs = filings
                .Where(x => null != x.EFileTexasCaseFilingEnvelope.DateSent
                            && null == x.DateCompleted
                            && null == x.EFileTexasCaseFilingEnvelope.DateCancelled
                            && null != x.EFileTexasCaseFilingEnvelope.FilingEnvelopeId)
                .Select(x => x.EFileTexasCaseFilingEnvelope)
                .Distinct()
                .ToList();


            var currentTime = _mediator.CurrentDateTime();
            foreach (var envelope in envelopeWithMissingNFRCs)
            {
                if (envelope.Status != EFileTexasEnvelopeStatus.Queued && 
                    !TryFetchEnvelopeFromUsLegalPro.EnvelopeWasSentLongEnoughAgo(currentTime, envelope.DateSent))
                {
                    continue;
                }

                try
                {
                    // wait a limited time for the Envelope fetch to complete
                    _mediator.Send(new TryProcessNfrcEnvelopeViaUsLegalPro.Request(DateTime.Now, envelope.FilingEnvelopeId, envelope.Id)).Wait(TimeSpan.FromSeconds(30));
                }
#pragma warning disable CS0168 // Variable is declared but never used
                catch (Exception _)
#pragma warning restore CS0168 // Variable is declared but never used
                {
                    // it is ok if the fetch does not complete in time, we just proceed
                    break;
                }
            }
        }

        private void TryToFixMissingEnvelopeIds(Case @case)
        {
            var efilingApi = _mediator.GetEFilingApi();
            if (efilingApi != EFilingApi.USLegalPro)
            {
                // we can't process this type of message if the default is not US Legal Pro => no longer using their service
                return;
            }

            var envelopes = @case.EFileTexasCaseFilingEnvelopes;

            var withoutEnvelopeIds = envelopes
                .Where(x => null == x.FilingEnvelopeId)
                .ToList();
            if (!withoutEnvelopeIds.Any())
            {
                return;
            }

            var serviceUserEmail = _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.SslServiceUserName);
            var serviceUserPassword = _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.SslServiceUserPassword);
            var authenticateUserResponse = _mediator.AuthenticateEFileTexasUser(serviceUserEmail, serviceUserPassword, "lookup envelope id", efilingApi);
            var webRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(authenticateUserResponse.Item1)).Result;

            var userLookup = _mediator.Send(new GetAllUsersResolveAliases.Request(ignoreCache: true)).Result
                .Where(x=>null != x.EFileTexasEmail)
                .GroupBy(x=>x.EFileTexasEmail)
                .Select(x=>x.First())
                .ToDictionary(x=>x.EFileTexasEmail);

            foreach (var envelope in withoutEnvelopeIds)
            {
                var document = envelope.EFileTexasDocumentFilings.First().LeadDocument;
                var uniqueId = ConvertCaseToCivilCaseFiling.GetUniqueId(document, @case);

                var lookupEnvelopeRequest = new LookupEnvelopeByReferenceIdRequest
                {
                    WebRequestInfo = webRequestInfo,
                    UniqueId = uniqueId
                };
                var lookupEnvelopeResponse = _usLegalProClient.LookupEnvelopeByReferenceId(lookupEnvelopeRequest);
                if (lookupEnvelopeResponse.EnvelopeId is null)
                {
                    continue;
                }

                var fetchEnvelopeRequest = new FetchEnvelopeRequest
                {
                    WebRequestInfo = lookupEnvelopeRequest.WebRequestInfo,
                    EnvelopeId = lookupEnvelopeResponse.EnvelopeId
                };
                var envelopeDetails = _usLegalProClient.FetchEnvelope(fetchEnvelopeRequest);

                if (envelopeDetails?.Envelope?.SubmitterEmail is null)
                {
                    continue; // need the Submitter
                }

                if (!userLookup.TryGetValue(envelopeDetails.Envelope.SubmitterEmail, out var user))
                {
                    continue;
                }
                envelope.Submitter = user;
                envelope.FilingEnvelopeId = lookupEnvelopeResponse.EnvelopeId;
                envelope.DateSent = envelopeDetails.Envelope.SubmittedOn.ConvertToLocalDateTimeIfTimeZoneIsUTC();
                envelope.DateCancelled = null;
                envelope.ErrorMessage = null;

                _mediator.SaveToSqlServer(envelope);
            }

            // update the problem list
            withoutEnvelopeIds = envelopes
                .Where(x => null == x.FilingEnvelopeId)
                .ToList();
            if (!withoutEnvelopeIds.Any())
            {
                return; // no more problem filings
            }

            // --------------------------- didn't get them all, try another way

            foreach (var envelope in withoutEnvelopeIds)
            {
                var listFilingsRequest = new ListFilingsRequest
                {
                    WebRequestInfo = webRequestInfo,
                    From = envelope.CreateDate,
                    To = envelope.LastUpdatedAt.AddDays(1)
                };
                var filings = _usLegalProClient.ListFilings(listFilingsRequest);
                if (filings.Filings is null)
                {
                    continue;
                }

                var matchingCaseFilings = filings.Filings.Where(x => x.CaseTrackingId == @case.CaseTrackingId).ToList();
                if (!matchingCaseFilings.Any())
                {
                    continue;
                }

                var document = envelope.EFileTexasDocumentFilings.First().LeadDocument;
                var uniqueId = ConvertCaseToCivilCaseFiling.GetUniqueId(document, @case);

                TryToOurEnvelopeToTheirFiling(matchingCaseFilings, webRequestInfo, uniqueId, userLookup, envelope);

            }

        }

        private void TryToOurEnvelopeToTheirFiling(List<FilingInfo> matchingCaseFilings, IHaveWebRequestInfo webRequestInfo, string uniqueId, IReadOnlyDictionary<string, User> userLookup, EFileTexasCaseFilingEnvelope envelope)
        {
            foreach (var potential in matchingCaseFilings)
            {
                var filingDetailRequest = new FilingDetailRequest
                {
                    WebRequestInfo = webRequestInfo,
                    FilingGuid = potential.FilingGuid
                };
                var filingDetails = _usLegalProClient.GetFilingDetails(filingDetailRequest);
                if (filingDetails.Case?.EnvelopeId is null)
                {
                    continue;
                }

                var fetchEnvelopeRequest = new FetchEnvelopeRequest
                {
                    WebRequestInfo = webRequestInfo,
                    EnvelopeId = filingDetails.Case.EnvelopeId
                };
                var envelopeDetails = _usLegalProClient.FetchEnvelope(fetchEnvelopeRequest);
                if (envelopeDetails.Envelope is null)
                {
                    continue;
                }

                if (envelopeDetails.Envelope.DocumentFileControlId != uniqueId)
                {
                    continue;
                }

                if (envelopeDetails.Envelope.SubmitterEmail is null)
                {
                    continue; // need the Submitter
                }
                if (!userLookup.TryGetValue(envelopeDetails.Envelope.SubmitterEmail, out var user))
                {
                    continue;
                }

                envelope.Submitter = user;
                envelope.FilingEnvelopeId = filingDetails.Case.EnvelopeId;
                envelope.DateSent = envelopeDetails.Envelope.SubmittedOn.ConvertToLocalDateTimeIfTimeZoneIsUTC();
                envelope.DateCancelled = null;
                envelope.ErrorMessage = null;

                _mediator.SaveToSqlServer(envelope);
                return; // found
            }
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var @case = _mediator.GetSuitCase(request.Id); // checked

            return Refresh(@case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string Id { get; set; } = "";
        }
    }
}
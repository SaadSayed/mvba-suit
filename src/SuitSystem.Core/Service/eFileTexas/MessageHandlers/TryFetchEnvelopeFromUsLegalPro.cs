using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using USLegalPro;
using USLegalPro.MvbaApiObjects;

namespace SuitSystem.Core.Service.eFileTexas.MessageHandlers
{
    [UsedImplicitly]
    public sealed class TryFetchEnvelopeFromUsLegalPro : RequestHandler<TryFetchEnvelopeFromUsLegalPro.Request, FetchEnvelopeResponse>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IRepository _repository;
        private readonly IMediator _mediator;
        private readonly IUsLegalProClient _usLegalProClient;

        [DebuggerStepThrough]
        public TryFetchEnvelopeFromUsLegalPro(
            IRepository repository,
            IMediator mediator,
            IUsLegalProClient usLegalProClient)
        {
            _repository = repository;
            _mediator = mediator;
            _usLegalProClient = usLegalProClient;
        }

        [CanBeNull]
        private FetchEnvelopeResponse TryFetchFromUsLegalPro(string envelopeId, int? envelopeDbId, bool ignoreCache)
        {
            var efilingApi = _mediator.GetEFilingApi();
            if (efilingApi != EFilingApi.USLegalPro)
            {
                // we can't process this type of message if the default is not US Legal Pro => no longer using their service
                return null;
            }
            try
            {
                var envelope = envelopeDbId.HasValue 
                    ? _repository.TryGet<EFileTexasCaseFilingEnvelope>(envelopeDbId.Value)
                    : _repository.TryGet(new GetEFileTexasCaseFilingEnvelopeByFilingEnvelopeId(envelopeId));

                if (envelope is null)
                {
                    return null;
                }

                if (envelopeId is null)
                {
                    if (envelope.FilingEnvelopeId is null)
                    {
                        return null;
                    }

                    envelopeId = envelope.FilingEnvelopeId;
                }
    
                var serviceUserEmail = _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.SslServiceUserName);
                var serviceUserPassword = _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.SslServiceUserPassword);
                var fetchEnvelopeRequest = new FetchEnvelopeRequest
                {
                    EnvelopeId = envelopeId,
                    DateFiled = envelope.DateSent
                };
                var authenticateUserResponse = _mediator.AuthenticateEFileTexasUser(serviceUserEmail, serviceUserPassword, "fetching envelope " + fetchEnvelopeRequest.EnvelopeId, efilingApi);
                fetchEnvelopeRequest.WebRequestInfo = _mediator.Send(new GetEFileTexasWebRequestInfo.Request(authenticateUserResponse.Item1)).Result;
                fetchEnvelopeRequest.WebRequestInfo.IgnoreCache = ignoreCache;

                var result = _usLegalProClient.FetchEnvelope(fetchEnvelopeRequest);
                var theirEnvelope = result.Envelope;
                if (theirEnvelope is null)
                {
                    if (EnvironmentExtensions.IsProductionServer())
                    {
                        aeridyAndDevLogger.Error("Unable to fetch NFRC from US Legal Pro for envelope " + envelopeId + " - " + (result.Errors.FirstOrDefault()?.ErrorText ?? ""));
                    }

                    // couldn't fetch it
                    return null;
                }
                if (theirEnvelope.DocumentFileControlId is null)
                {
                    aeridyAndDevLogger.Error("US Legal Pro returned envelope " + envelopeId + " without DocumentFileControlId");
                    return null;
                }
                var eFileTexasDocumentId = TryGetDocumentId(theirEnvelope.DocumentFileControlId+".pdf");
                if (eFileTexasDocumentId is null)
                {
                    aeridyAndDevLogger.Error("US Legal Pro returned envelope " + envelopeId + " with DocumentFileControlId ("+ theirEnvelope.DocumentFileControlId+ ") for which our document id could not be determined");
                    return null;
                }
                var eFileTexasDocument = _mediator.TryGetEFileTexasDocument(int.Parse(eFileTexasDocumentId));
                if (eFileTexasDocument is null)
                {
                    aeridyAndDevLogger.Error("US Legal Pro returned envelope " + envelopeId + " with DocumentFileControlId (" + theirEnvelope.DocumentFileControlId + ") for which our document could not be found");
                    return null;
                }
                var filingDocumentIdToFilingLookup = envelope.EFileTexasDocumentFilings.ToDictionary(x => x.LeadDocument.Id.ToString(), x => x);

                foreach (var reviewedLeadDocument in theirEnvelope.Filings)
                {
                    var filingId = TryGetDocumentId(reviewedLeadDocument.FileName);
                    if (filingId is null)
                    {
                        if (theirEnvelope.Filings.Count == 1)
                        {
                            // we can get the correct filing id from the DocumentFileControlId if there's only one filing
                            filingId = TryGetDocumentId(theirEnvelope.DocumentFileControlId + ".pdf");
                        }

                        if (filingId is null)
                        {
                            if (!"merged.pdf".Equals(reviewedLeadDocument.FileName ?? "", StringComparison.CurrentCultureIgnoreCase))
                            {
                                aeridyAndDevLogger.Error("US Legal Pro returned filing for envelope " + envelopeId + " with file name (" + reviewedLeadDocument.FileName + ") for which our filing id could not be determined");
                            }

                            continue;
                        }
                    }

                    if (!filingDocumentIdToFilingLookup.TryGetValue(filingId, out _))
                    {
                        aeridyAndDevLogger.Error("US Legal Pro returned filing for envelope " + envelopeId + " with file name (" + reviewedLeadDocument.FileName + ") for which our filing could not be found");
                        continue;
                    }
                    var filingStatusCode = reviewedLeadDocument.Status;
                    if (filingStatusCode.Equals("receipted", StringComparison.OrdinalIgnoreCase))
                    {
                        filingStatusCode = EFileTexasFilingStatus.Accepted.Key;
                    }
                    var status = EFileTexasFilingStatus.GetFor(filingStatusCode);
                    if (status is null)
                    {
                        aeridyAndDevLogger.Error("US Legal Pro returned document for envelope " + envelopeId + " with unsupported status code '" + filingStatusCode + "'");
                        return null;
                    }

                    if (!filingStatusCode.Equals(EFileTexasFilingStatus.Accepted.Key, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    var filing = eFileTexasDocument.EFileTexasDocumentFiling;
                    if (!DocumentsAreValid(envelopeId, filing, reviewedLeadDocument))
                    {
                        return null;
                    }
                }
                return result;
            }
            catch (Exception exception)
            {
                aeridyAndDevLogger.Error("US Legal Pro caught exception for envelope " + envelopeId + " -- " + exception);
                return null;
            }
        }

        public static bool EnvelopeWasSentLongEnoughAgo(DateTime currentDateTime, DateTime? dateSent)
        {
            if (dateSent is null)
            {
                return false;
            }
            // don't try to fetch the envelope for at least 15 minutes after sending
            return (currentDateTime - dateSent.Value).TotalMinutes > 15;
        }

        private static bool DocumentsAreValid(string envelopeId, EFileTexasDocumentFiling filing, EnvelopeFiling reviewedLeadDocument)
        {
            var documentIdToDocumentLookup = filing.EFileTexasCaseFilingEnvelope.EFileTexasDocumentFilings
                .SelectMany(x => x.EFileTexasDocuments)
                .ToDictionary(x => x.Id.ToString(), x => x);

            if (!DocumentIsValid(envelopeId, reviewedLeadDocument.StampedDocumentPath, reviewedLeadDocument.FileName, documentIdToDocumentLookup))
            {
                return false;
            }

            foreach (var document in reviewedLeadDocument.Attachments)
            {
                if (!DocumentIsValid(envelopeId, document.StampedDocumentPath, document.FileName, documentIdToDocumentLookup))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool DocumentIsValid(string envelopeId, string stampedDocumentPath, string fileName, IReadOnlyDictionary<string, EFileTexasDocument> documentIdToDocumentLookup)
        {
            if (stampedDocumentPath is null)
            {
                return true; // don't complain if there is no stamped document
            }

            var documentId = TryGetDocumentId(fileName);
            if (documentId is null)
            {
                aeridyAndDevLogger.Error("US Legal Pro response for envelope " + envelopeId + " document filename should have 3 "+ ConvertCaseToCivilCaseFiling.DocumentFileNameSeparator + "-separated parts (" + fileName + ")");
                return false;
            }

            if (!documentIdToDocumentLookup.TryGetValue(documentId, out _))
            {
                aeridyAndDevLogger.Error("US Legal Pro response for envelope " + envelopeId + " document filename (" + fileName + ") does not contain a valid db document id");
                return false;
            }

            return true;
        }

        [CanBeNull]
        public static string TryGetDocumentId([CanBeNull] string fileName)
        {
            if (fileName is null)
            {
                return null;
            }
            var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
            var parts = fileNameWithoutExtension.Split('.', '_', ConvertCaseToCivilCaseFiling.DocumentFileNameSeparator);
            if (parts.Length == 3)
            {
                return parts.Last();
            }

            if (fileNameWithoutExtension.Length < 7)
            {
                return null;
            }

            if (!char.IsDigit(fileNameWithoutExtension.Last()))
            {
                return null;
            }

            fileNameWithoutExtension = new string(fileNameWithoutExtension.Reverse().ToArray());
            var id = new string(fileNameWithoutExtension.TakeWhile(char.IsDigit).Reverse().ToArray());
            return id;
        }

        protected override FetchEnvelopeResponse Handle(Request request)
        {
            return TryFetchFromUsLegalPro(request.EnvelopeId, request.EnvelopeDbId, request.IgnoreCache);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<FetchEnvelopeResponse>
        {
            public Request(string envelopeId, int? envelopeDbId=null, bool ignoreCache=false)
            {
                EnvelopeId = envelopeId;
                EnvelopeDbId = envelopeDbId;
                IgnoreCache = ignoreCache;
            }

            public string EnvelopeId { get; }
            public int? EnvelopeDbId { get; }
            public bool IgnoreCache { get; }
        }
    }
}
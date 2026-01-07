using System;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using Newtonsoft.Json;

using NHibernate.Exceptions;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities.Json;

using TexasCourtFiling.Domain.eFileTexas.Messages;
using TexasCourtFiling.Services.eFileTexas;

namespace SuitSystem.Core.Service.eFileTexas.MessageHandlers
{
    [UsedImplicitly]
    public class EFileTexasCaseFilingResponseMessageHandler : IMessageHandler
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);
        private static readonly ILog eFileActivityLogger = LogManager.GetLogger(ChatEFileActivityAppender.ConfigLabel);
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private static readonly ILog messageProcessorLogger = LogManager.GetLogger(ChatMessageProcessorAppender.ConfigLabel);
        private readonly IMediator _mediator;

        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public EFileTexasCaseFilingResponseMessageHandler(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        public bool CanHandle(MessageRequest messageRequest)
        {
            return messageRequest.Priority == (int)MessagePriority.EFileTexasHandleCaseFilingResponse;
        }

        public Tuple<bool?,Notification> Handle(MessageRequest header, string dataFilePath)
        {
            if (header.TypeOfData == "json" || // came from endpoint
                header.TypeOfData.Contains(nameof(UsLegalProNfrcRequest))) // came from SystemHeartbeatMessageHandler
            {
                var envelopeId = JsonReaderWriter.DeserializeFromJsonFile<UsLegalProNfrcRequest>(dataFilePath)?.EnvelopeId;
                var ignoreCache = false;
                if (envelopeId is null)
                {
                    envelopeId = JsonReaderWriter.DeserializeFromJsonFile<UsLegalProNfrcRequestContainer>(dataFilePath)?.Item?.EnvelopeId;
                    if (envelopeId is null)
                    {
                        var message = nameof(EFileTexasCaseFilingResponseMessageHandler)+" - could not find envelopeId in: " +dataFilePath;
                        aeridyAndDevLogger.Error(message);
                        var notification = new Tuple<bool?,Notification>(null, Notification.ErrorFor(message));
                        return notification;
                    }

                    ignoreCache = true; // this is US Legal Pro NFRC
                }
                return HandleUsLegalProResponse(header, envelopeId, ignoreCache);
            }

            return HandleXml(header, dataFilePath);
        }

        private Tuple<bool?,Notification> HandleUsLegalProResponse(MessageRequest header, string envelopeId, bool ignoreCache)
        {
            return _mediator.Send(new TryProcessNfrcEnvelopeViaUsLegalPro.Request(header.TimeStamp, envelopeId, ignoreCache:ignoreCache)).Result;
        }

        private Tuple<bool?,Notification> HandleXml(MessageRequest header, string dataFilePath)
        {
            try
            {
                var notifyFilingCompleteRequest = Deserialize(dataFilePath);

                var filingStatusCode = notifyFilingCompleteRequest.FilingStatusCode ?? "";
                if (filingStatusCode.Equals("receipted", StringComparison.OrdinalIgnoreCase))
                {
                    filingStatusCode = EFileTexasFilingStatus.Accepted.Key;
                }

                var reviewedLeadDocument = notifyFilingCompleteRequest.ReviewedLeadDocument;
                var reviewedDocumentType1 = reviewedLeadDocument;

                var eFileTexasDocumentId = TryFetchEnvelopeFromUsLegalPro.TryGetDocumentId(reviewedLeadDocument.Attachments[0].FileName);
                if (eFileTexasDocumentId is null)
                {
                    // developer should look at it
                    return new Tuple<bool?,Notification>(true, Notification.WarningFor("Failed to get EFileTexasDocument id from (" + reviewedLeadDocument.Attachments[0].FileName + ")"));
                }
                var eFileTexasDocument = _mediator.TryGetEFileTexasDocument(int.Parse(eFileTexasDocumentId));
                if (eFileTexasDocument is null)
                {
                    // developer should look at it
                    return new Tuple<bool?,Notification>(true, Notification.WarningFor("Failed to find EFileTexasDocument with id " + eFileTexasDocumentId));
                }
                var filing = eFileTexasDocument.EFileTexasDocumentFiling;
                var envelope = filing.EFileTexasCaseFilingEnvelope;

                envelope.ErrorMessage = null; // in case the system reported an error on submission but actually succeeded
                var status = EFileTexasFilingStatus.GetFor(filingStatusCode);
                if (status is null)
                {
                    // ReSharper disable once PossibleNullReferenceException
                    var message = "received unsupported efiletexas filing status code '" + filingStatusCode + "' for filing " + filing.LeadDocument.LegalDocument.Name + " submitted by " + envelope.Submitter.LoginName + " -- api: " + EFilingApi.EFileTexas.Description;
                    aeridyAndDevLogger.Error(message);
                    efileErrorsLogger.Warn(message);
                    return new Tuple<bool?,Notification>(false, Notification.ErrorFor(message));
                }
                filing.Status = status;
                var @case = envelope.Case;
                if (_mediator.GetEFilingApi(@case.FilingCounty) == EFilingApi.USLegalPro)
                {
                    // if the county is configured for US Legal Pro then try to process the envelope via US Legal Pro
                    var result = HandleUsLegalProResponse(header, envelope.FilingEnvelopeId, true);
                    if (!result.Item2.HasErrors && result.Item1 == true)
                    {
                        return result;
                    }
                }
                var theirEnvelope = _mediator.Send(new TryFetchEnvelopeFromUsLegalPro.Request(envelope.FilingEnvelopeId, envelope.Id)).Result;

                filing.Reason = reviewedDocumentType1.RejectReason.EmptyToNull();
                var reviewComments = reviewedLeadDocument.ReviewerComments;
                filing.ReviewComments = reviewComments;

                if (!(filing.DateCompleted is null))
                {
                    // this is a duplicate/re-processed message
                    // save attachments if missing but don't update the envelope
                    SaveDocuments(filing, reviewedLeadDocument);
                    _mediator.SaveToSqlServer(filing); // should trigger export to ravendb
                    IoCUtility.GetInstance<ICaseIndexer>().UpdateIndex(new[] { filing }); // in case the filing didn't change
                    return new Tuple<bool?, Notification>(true, Notification.Empty);
                }

                // ReSharper disable once PossibleNullReferenceException
                eFileActivityLogger.Info("Processing court response to " + filing.LeadDocument.LegalDocument.Name + " submitted by " + envelope.Submitter.LoginName + " for " + @case.GetCaseNumber() + " in " + @case.FilingCounty?.Name + " -- api: " + EFilingApi.EFileTexas.Description);
                messageProcessorLogger.Info("Processing court response to " + filing.LeadDocument.LegalDocument.Name + " submitted by " + envelope.Submitter.LoginName + " for " + @case.GetCaseNumber() + " in " + @case.FilingCounty?.Name + " -- api: " + EFilingApi.EFileTexas.Description);

                _mediator.Send(new ClearCachedEFileTexasItemsForThisCase.Request(@case, true)).Wait();
                if (filingStatusCode.Equals(EFileTexasFilingStatus.Accepted.Key, StringComparison.OrdinalIgnoreCase))
                {
                    // ReSharper disable once PossibleNullReferenceException
                    eFileActivityLogger.Info("accepted filing " + filing.LeadDocument.LegalDocument.Name + " submitted by " + envelope.Submitter.LoginName + " for " + @case.GetCaseNumber() + " in " + @case.FilingCounty.Name + " -- " + (filing.ReviewComments ?? ""));
                    // ReSharper disable once EmptyGeneralCatchClause

                    if (!string.IsNullOrEmpty(notifyFilingCompleteRequest.CauseNumber))
                    {
                        var causeNumber = notifyFilingCompleteRequest.CauseNumber;
                        var eFileTexasCaseFilingEnvelope = envelope;
                        eFileTexasCaseFilingEnvelope.DocketId = causeNumber;
                        _mediator.SaveToSqlServer(eFileTexasCaseFilingEnvelope);
                    }

                    filing.DateCompleted = theirEnvelope?.Envelope?.LastStatusOn.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC() ?? header.TimeStamp; // prefer their status date
                    filing.Status = EFileTexasFilingStatus.Accepted;
                    _mediator.SaveToSqlServer(filing);
                    SaveDocuments(filing, reviewedLeadDocument);

                    _ravenDbMessageRepository.Save(new LinkSigningAttorneyToOurClientsInEFileTexasAsync.Request(@case.Id), header.CreatedBy);
                }
                else if (filingStatusCode.Equals(EFileTexasFilingStatus.Correction.Key, StringComparison.OrdinalIgnoreCase))
                {
                    // ReSharper disable once PossibleNullReferenceException
                    eFileActivityLogger.Warn("received 'correction' for filing " + filing.LeadDocument.LegalDocument.Name + " submitted by " + envelope.Submitter.LoginName + " for " + @case.GetCaseNumber() + " in " + @case.FilingCounty.Name + " -- " + (filing.Reason ?? "") + " - " + (filing.ReviewComments ?? ""));
                    filing.DateCompleted = theirEnvelope?.Envelope?.LastStatusOn.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC() ?? header.TimeStamp; // prefer their status date
                    _mediator.SaveToSqlServer(filing);
                }
                else if (filingStatusCode.Equals(EFileTexasFilingStatus.Rejected.Key, StringComparison.OrdinalIgnoreCase))
                {
// ReSharper disable once PossibleNullReferenceException
                    eFileActivityLogger.Warn("rejected filing " + filing.LeadDocument.LegalDocument.Name + " submitted by " + envelope.Submitter.LoginName + " for " + @case.GetCaseNumber() + " in " + @case.FilingCounty.Name + " -- " + (filing.Reason ?? "") + " - " + (filing.ReviewComments ?? ""));
                    filing.DateCompleted = theirEnvelope?.Envelope?.LastStatusOn.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC() ?? header.TimeStamp; // prefer their status date
                    _mediator.SaveToSqlServer(filing);
                }
                else if (filingStatusCode.Equals(EFileTexasFilingStatus.Failed.Key, StringComparison.OrdinalIgnoreCase))
                {
                    var message = "failed filing " + filing.LeadDocument.LegalDocument.Name + " submitted by " + envelope.Submitter.LoginName + " for " + @case.GetCaseNumber() + " in " + (@case.FilingCounty?.Name ?? "") + " -- " + (filing.Reason ?? "") + " - " + (filing.ReviewComments ?? "");
                    if (filing.Reason.IsNullOrEmpty(true) && EnvironmentExtensions.IsProductionServer())
                    {
                        var settings = _mediator.Send(new LoadEmailSettings.Request()).Result;
                        if (settings.Item2.IsValid)
                        {
                            // email it to Aeridy too
                            var aeridy = _mediator.Send(new TryGetUserByLoginNameResolveAlias.Request("aeridy")).Result;
                            _mediator.Send(new SendEmail.Request(new[] { aeridy.Email }, "Failed submitting filing for case " + @case.GetCaseNumber(), message, NotificationSeverity.Warning, string.Empty)).Wait();
                        }
                    }

// ReSharper disable once PossibleNullReferenceException
                    efileErrorsLogger.Warn(message);
                }
                else
                {
                    // ReSharper disable once PossibleNullReferenceException
                    var message = "received unhandled efiletexas filing status code '" + filingStatusCode + "' for filing " + filing.LeadDocument.LegalDocument.Name + " submitted by " + envelope.Submitter.LoginName + " for " + @case.GetCaseNumber() + " in " + @case.FilingCounty.Name + " -- api: " + EFilingApi.EFileTexas.Description;
                    aeridyAndDevLogger.Error(message);
                    efileErrorsLogger.Warn(message);
                    return new Tuple<bool?,Notification>(false, Notification.ErrorFor(message));
                }

                filing.DateCompleted = theirEnvelope?.Envelope?.LastStatusOn.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC() ?? header.TimeStamp; // prefer their status date

                _mediator.SaveToSqlServer(filing);
                IoCUtility.GetInstance<ICaseIndexer>().UpdateIndex(new[] { filing });

                _mediator.Send(new ClearCachedEFileTexasItemsForThisCase.Request(@case, true)).Wait();

                return new Tuple<bool?, Notification>(true, Notification.Empty);
            }
            catch (GenericADOException exception)
            {
                aeridyAndDevLogger.Error("Caught Exception in " + GetType().Name, exception);

                return new Tuple<bool?,Notification>(null, Notification.Empty);
            }
        }

        public void Quiesce()
        {
            // nothing to do
        }

        private void SaveDocuments(EFileTexasDocumentFiling filing, ReviewedDocument reviewedLeadDocument)
        {
            var fileIdToNameLookup = filing.EFileTexasCaseFilingEnvelope.EFileTexasDocumentFilings
                .SelectMany(x => x.EFileTexasDocuments)
                .ToDictionary(x => x.Id.ToString(), x => x);

            foreach (var document in reviewedLeadDocument.Attachments)
            {
                if (document.Bytes is null)
                {
                    continue;
                }

                var documentId = TryFetchEnvelopeFromUsLegalPro.TryGetDocumentId(document.FileName);
                if (documentId is null)
                {
                    continue;
                }

                if (!fileIdToNameLookup.TryGetValue(documentId, out var eFileTexasDocument))
                {
                    continue;
                }

                var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(eFileTexasDocument.FileName);
                var legalDocument = eFileTexasDocument.EFileTexasDocumentType == EFileTexasDocumentType.Attachment
                    ? _mediator.GetAllLegalDocuments().FirstOrDefault(x => string.Equals("attachment", x.Name)) ?? eFileTexasDocument.LegalDocument
                    : eFileTexasDocument.LegalDocument;
                var baseFileName = legalDocument.BaseFileName;
                var fileNameExtension = Path.GetExtension(document.FileName);
                var responseFileBytes = document.Bytes;
                _mediator.Send(new SaveStampedFile.Request(responseFileBytes, baseFileName, fileNameWithoutExtension, filing.EFileTexasCaseFilingEnvelope.Case, fileNameExtension ?? ".pdf")).Wait();
                if (!eFileTexasDocument.Stamped)
                {
                    eFileTexasDocument.Stamped = true;
                    _mediator.SaveToSqlServer(eFileTexasDocument);
                }
            }
        }

        private static CourtFilingResponse Deserialize(string filePath)
        {
            return UserMessages.DeserializeNFRC(filePath);
        }
    }

    public class UsLegalProNfrcRequest
    {
        [JsonProperty("envelope_id")]
        public string EnvelopeId { get; set; }
        [JsonProperty("status")]
        public string Status { get; set; }
    }

    public class UsLegalProNfrcRequestContainer
    {
        [JsonProperty("item")]
        public UsLegalProNfrcRequest Item { get; set; }
    }
}
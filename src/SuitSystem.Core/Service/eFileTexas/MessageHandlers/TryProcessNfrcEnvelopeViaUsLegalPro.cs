using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService;
using SuitSystem.Core.Service.Mediator;

using USLegalPro.MvbaApiObjects;

namespace SuitSystem.Core.Service.eFileTexas.MessageHandlers
{
    [UsedImplicitly]
    public sealed class TryProcessNfrcEnvelopeViaUsLegalPro : RequestHandler<TryProcessNfrcEnvelopeViaUsLegalPro.Request, Tuple<bool?,Notification>>
    {
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);
        private static readonly ILog eFileActivityLogger = LogManager.GetLogger(ChatEFileActivityAppender.ConfigLabel);
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private static readonly ILog messageProcessorLogger = LogManager.GetLogger(ChatMessageProcessorAppender.ConfigLabel);
        private readonly IMediator _mediator;

        private readonly IRepository _repository;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [DebuggerStepThrough]
        public TryProcessNfrcEnvelopeViaUsLegalPro(
            IMediator mediator,
            IRepository repository,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _repository = repository;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private Tuple<bool?,Notification> Process(DateTime? timeStamp, string envelopeId, int? envelopeDbId, bool ignoreCache)
        {
            if (_mediator.GetEFilingApi() != EFilingApi.USLegalPro)
            {
                // we can't process this type of message if the default is not US Legal Pro => no longer using their service
                return new Tuple<bool?,Notification>(true, Notification.Empty);
            }
            var ourEnvelope = envelopeDbId.HasValue 
                ? _repository.Get<EFileTexasCaseFilingEnvelope>(envelopeDbId.Value)
                : _repository.TryGet(new GetEFileTexasCaseFilingEnvelopeByFilingEnvelopeId(envelopeId));
            if (ourEnvelope is null)
            {
                // deleted from sql server
                return new Tuple<bool?,Notification>(true, Notification.Empty);
            }

            var result = _mediator.Send(new TryFetchEnvelopeFromUsLegalPro.Request(envelopeId, ourEnvelope.Id, ignoreCache)).Result;
            if (result is null)
            {
                // mark it true so that we don't try again with this message
                return new Tuple<bool?,Notification>(true, Notification.Empty);
            }

            var theirEnvelope = result.Envelope;
            var filingDocumentIdToFilingLookup = ourEnvelope.EFileTexasDocumentFilings.ToDictionary(x => x.LeadDocument.Id.ToString(), x => x);

            foreach (var reviewedLeadDocument in theirEnvelope.Filings)
            {
                var filingId = TryFetchEnvelopeFromUsLegalPro.TryGetDocumentId(reviewedLeadDocument.FileName);
                if (filingId is null)
                {
                    if (theirEnvelope.Filings.Count == 1)
                    {
                        // we can get the correct filing id from the DocumentFileControlId if there's only one filing
                        filingId = TryFetchEnvelopeFromUsLegalPro.TryGetDocumentId(theirEnvelope.DocumentFileControlId + ".pdf");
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

                if (!filingDocumentIdToFilingLookup.TryGetValue(filingId, out var filing))
                {
                    aeridyAndDevLogger.Error("US Legal Pro returned filing for envelope " + envelopeId + " with file name (" + reviewedLeadDocument.FileName + ") for which our filing could not be found");
                    continue;
                }

                if (string.IsNullOrEmpty(filing.FilingGuid) && !string.IsNullOrEmpty(reviewedLeadDocument.FilingGuid))
                {
                    filing.FilingGuid = reviewedLeadDocument.FilingGuid;
                    _mediator.SaveToSqlServer(filing); // should trigger export to ravendb
                }

                ourEnvelope.ErrorMessage = null; // in case the system reported an error on submission but actually succeeded
                eFileActivityLogger.Info("Processing court response to " + filing.LeadDocument.LegalDocument.Name + " submitted by " + ourEnvelope.Submitter.LoginName + " for " + ourEnvelope.Case.GetCaseNumber() + " in " + ourEnvelope.Case.FilingCounty?.Name + " -- api: " + EFilingApi.USLegalPro.Description);
                messageProcessorLogger.Info("Processing court response to " + filing.LeadDocument.LegalDocument.Name + " submitted by " + ourEnvelope.Submitter.LoginName + " for " + ourEnvelope.Case.GetCaseNumber() + " in " + ourEnvelope.Case.FilingCounty?.Name + " -- api: " + EFilingApi.USLegalPro.Description);

                var filingStatusCode = reviewedLeadDocument.Status;
                if (filingStatusCode.Equals("receipted", StringComparison.OrdinalIgnoreCase))
                {
                    filingStatusCode = EFileTexasFilingStatus.Accepted.Key;
                }
                var status = EFileTexasFilingStatus.GetFor(filingStatusCode);
                if (status is null)
                {
                    var message = "received unsupported filing status code '" + filingStatusCode + "' for filing " + filing.LeadDocument.LegalDocument.Name + " submitted by " + ourEnvelope.Submitter.LoginName + " for " + ourEnvelope.Case.GetCaseNumber() + " -- api: " + EFilingApi.USLegalPro.Description;
                    efileErrorsLogger.Warn(message);
                    return new Tuple<bool?,Notification>(false, Notification.ErrorFor(message));
                }
                filing.Status = status;

                if (status == EFileTexasFilingStatus.UnderReview || 
                    status == EFileTexasFilingStatus.Reviewed ||
                    status == EFileTexasFilingStatus.Submitted)
                {
                    _mediator.SaveToSqlServer(filing); // should trigger export to ravendb
                    IoCUtility.GetInstance<ICaseIndexer>().UpdateIndex(new[] { filing }); // in case the filing didn't change
                    continue; // there is nothing else to do with this document
                }

                filing.Reason = reviewedLeadDocument.RejectReason.EmptyToNull();
                var reviewComments = reviewedLeadDocument.ReviewerComments;
                filing.ReviewComments = reviewComments;

                if (!(filing.DateCompleted is null))
                {
                    // this is a duplicate/re-processed message
                    // save attachments if missing but don't update the envelope
                    SaveDocuments(filing, reviewedLeadDocument);

                    if (filing.Status == EFileTexasFilingStatus.Accepted || filing.Status == EFileTexasFilingStatus.Rejected || filing.Status == EFileTexasFilingStatus.Served)
                    {
                        filing.DateCompleted = timeStamp.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                    }

                    _mediator.SaveToSqlServer(filing); // should trigger export to ravendb
                    IoCUtility.GetInstance<ICaseIndexer>().UpdateIndex(new[] { filing }); // in case the filing didn't change
                    continue;
                }

                if (filingStatusCode.Equals(EFileTexasFilingStatus.Accepted.Key, StringComparison.OrdinalIgnoreCase))
                {
                    // ReSharper disable once PossibleNullReferenceException
                    eFileActivityLogger.Info("accepted filing " + filing.LeadDocument.LegalDocument.Name + " submitted by " + ourEnvelope.Submitter.LoginName + " for " + ourEnvelope.Case.GetCaseNumber() + " in " + ourEnvelope.Case.FilingCounty.Name + " -- " + (filing.ReviewComments ?? ""));
                    // ReSharper disable once EmptyGeneralCatchClause

                    if (!string.IsNullOrEmpty(theirEnvelope.CauseNumber))
                    {
                        var causeNumber = theirEnvelope.CauseNumber;
                        var eFileTexasCaseFilingEnvelope = ourEnvelope;
                        eFileTexasCaseFilingEnvelope.DocketId = causeNumber;
                        _mediator.SaveToSqlServer(eFileTexasCaseFilingEnvelope);
                    }

                    filing.DateCompleted = timeStamp.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                    filing.Status = EFileTexasFilingStatus.Accepted;
                    _mediator.SaveToSqlServer(filing);
                    SaveDocuments(filing, reviewedLeadDocument);

                    _ravenDbMessageRepository.Save(new LinkSigningAttorneyToOurClientsInEFileTexasAsync.Request(ourEnvelope.Case.Id), ourEnvelope.Submitter.LoginName);
                }
                else if (filingStatusCode.Equals(EFileTexasFilingStatus.Correction.Key, StringComparison.OrdinalIgnoreCase))
                {
                    // ReSharper disable once PossibleNullReferenceException
                    eFileActivityLogger.Warn("received 'correction' for filing " + filing.LeadDocument.LegalDocument.Name + " submitted by " + ourEnvelope.Submitter.LoginName + " for " + ourEnvelope.Case.GetCaseNumber() + " in " + ourEnvelope.Case.FilingCounty.Name + " -- " + (filing.Reason ?? "") + " - " + (filing.ReviewComments ?? ""));
                    filing.DateCompleted = timeStamp.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                    _mediator.SaveToSqlServer(filing);
                }
                else if (filingStatusCode.Equals(EFileTexasFilingStatus.Rejected.Key, StringComparison.OrdinalIgnoreCase))
                {
                    // ReSharper disable once PossibleNullReferenceException
                    eFileActivityLogger.Warn("rejected filing " + filing.LeadDocument.LegalDocument.Name + " submitted by " + ourEnvelope.Submitter.LoginName + " for " + ourEnvelope.Case.GetCaseNumber() + " in " + ourEnvelope.Case.FilingCounty.Name + " -- " + (filing.Reason ?? "") + " - " + (filing.ReviewComments ?? ""));
                    filing.DateCompleted = timeStamp.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                    _mediator.SaveToSqlServer(filing);
                }
                else if (filingStatusCode.Equals(EFileTexasFilingStatus.Served.Key, StringComparison.OrdinalIgnoreCase))
                {
                    // ReSharper disable once PossibleNullReferenceException
                    eFileActivityLogger.Warn("served filing " + filing.LeadDocument.LegalDocument.Name + " submitted by " + ourEnvelope.Submitter.LoginName + " for " + ourEnvelope.Case.GetCaseNumber() + " in " + ourEnvelope.Case.FilingCounty.Name + " -- " + (filing.Reason ?? "") + " - " + (filing.ReviewComments ?? ""));
                    filing.DateCompleted = timeStamp.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                    _mediator.SaveToSqlServer(filing);
                }
                else if (filingStatusCode.Equals(EFileTexasFilingStatus.Failed.Key, StringComparison.OrdinalIgnoreCase))
                {
                    var message = "failed filing " + filing.LeadDocument.LegalDocument.Name + " submitted by " + ourEnvelope.Submitter.LoginName + " for " + ourEnvelope.Case.GetCaseNumber() + " in " + (ourEnvelope.Case.FilingCounty?.Name ?? "") + " -- " + (filing.Reason ?? "") + " - " + (filing.ReviewComments ?? "");
                    if (filing.Reason.IsNullOrEmpty(true) && EnvironmentExtensions.IsProductionServer())
                    {
                        var settings = _mediator.Send(new LoadEmailSettings.Request()).Result;
                        if (settings.Item2.IsValid)
                        {
                            // email it to Aeridy too
                            var aeridy = _mediator.Send(new TryGetUserByLoginNameResolveAlias.Request("aeridy")).Result;
                            _mediator.Send(new SendEmail.Request(new[] { aeridy.Email }, "Failed submitting filing for case " + ourEnvelope.Case.GetCaseNumber(), message, NotificationSeverity.Warning, string.Empty)).Wait();
                        }
                    }

                    // ReSharper disable once PossibleNullReferenceException
                    efileErrorsLogger.Warn(message);
                }
                else if (filingStatusCode.Equals(EFileTexasFilingStatus.Cancelled.Key, StringComparison.OrdinalIgnoreCase))
                {
                    // ReSharper disable once PossibleNullReferenceException
                    eFileActivityLogger.Warn("court canceled filing " + filing.LeadDocument.LegalDocument.Name + " submitted by " + ourEnvelope.Submitter.LoginName + " for " + ourEnvelope.Case.GetCaseNumber() + " in " + ourEnvelope.Case.FilingCounty.Name + " -- " + (filing.Reason ?? "") + " - " + (filing.ReviewComments ?? ""));
                }
                else if (filingStatusCode.Equals(EFileTexasFilingStatus.Submitting.Key, StringComparison.OrdinalIgnoreCase))
                {
                    // ReSharper disable once PossibleNullReferenceException
                    eFileActivityLogger.Warn("filing " + filing.LeadDocument.LegalDocument.Name + " submitted by " + ourEnvelope.Submitter.LoginName + " for " + ourEnvelope.Case.GetCaseNumber() + " in " + ourEnvelope.Case.FilingCounty.Name + " -- still submitting");
                    return new Tuple<bool?,Notification>(true, Notification.Empty);
                }
                else
                {
                    // ReSharper disable once PossibleNullReferenceException
                    var message = "received unhandled filing status code '" + filingStatusCode + "' for filing " + filing.LeadDocument.LegalDocument.Name + " submitted by " + ourEnvelope.Submitter.LoginName + " for " + ourEnvelope.Case.GetCaseNumber() + " in " + ourEnvelope.Case.FilingCounty.Name + " -- api: " + EFilingApi.USLegalPro.Description;
                    aeridyAndDevLogger.Error(message);
                    efileErrorsLogger.Warn(message);
                    return new Tuple<bool?,Notification>(false, Notification.ErrorFor(message));
                }

                filing.DateCompleted = theirEnvelope.LastStatusOn.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC() ?? timeStamp;  // prefer their status date

                _mediator.SaveToSqlServer(filing);
                IoCUtility.GetInstance<ICaseIndexer>().UpdateIndex(new[] { filing });
            }

            _mediator.Send(new ClearCachedEFileTexasItemsForThisCase.Request(ourEnvelope.Case, true)).Wait();
            return new Tuple<bool?, Notification>(true, Notification.Empty);
        }

        private void SaveDocuments(EFileTexasDocumentFiling filing, EnvelopeFiling reviewedLeadDocument)
        {
            var documentIdToDocumentLookup = filing.EFileTexasCaseFilingEnvelope.EFileTexasDocumentFilings
                .SelectMany(x => x.EFileTexasDocuments)
                .ToDictionary(x => x.Id.ToString(), x => x);

            if (!(reviewedLeadDocument.StampedDocumentPath is null))
            {
                SaveDocument(filing, reviewedLeadDocument.StampedDocumentPath, reviewedLeadDocument.FileName, documentIdToDocumentLookup);
            }

            foreach (var document in reviewedLeadDocument.Attachments)
            {
                if (document.StampedDocumentPath is null)
                {
                    continue;
                }
                SaveDocument(filing, document.StampedDocumentPath, document.FileName, documentIdToDocumentLookup);
            }
        }

        private void SaveDocument(EFileTexasDocumentFiling filing, string stampedDocumentPath, string fileName, IReadOnlyDictionary<string, EFileTexasDocument> documentIdToDocumentLookup)
        {
            var eFileTexasDocument = TryGetDocument(fileName, documentIdToDocumentLookup);
            if (eFileTexasDocument is null)
            {
                return;
            }

            var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(eFileTexasDocument.FileName);
            var legalDocument = eFileTexasDocument.EFileTexasDocumentType == EFileTexasDocumentType.Attachment
                ? _mediator.GetAllLegalDocuments().FirstOrDefault(x => string.Equals("attachment", x.Name)) ?? eFileTexasDocument.LegalDocument
                : eFileTexasDocument.LegalDocument;
            var baseFileName = legalDocument.BaseFileName;
            var fileNameExtension = Path.GetExtension(fileName);
            var responseFileBytes = File.ReadAllBytes(stampedDocumentPath);
            _mediator.Send(new SaveStampedFile.Request(responseFileBytes, baseFileName, fileNameWithoutExtension, filing.EFileTexasCaseFilingEnvelope.Case, fileNameExtension ?? ".pdf")).Wait();
            if (!eFileTexasDocument.Stamped)
            {
                eFileTexasDocument.Stamped = true;
                _mediator.SaveToSqlServer(eFileTexasDocument);
            }
        }

        [CanBeNull]
        private static EFileTexasDocument TryGetDocument(string fileName, IReadOnlyDictionary<string, EFileTexasDocument> fileIdToNameLookup)
        {
            var documentId = TryFetchEnvelopeFromUsLegalPro.TryGetDocumentId(fileName);
            if (documentId is null)
            {
                return null;
            }

            if (!fileIdToNameLookup.TryGetValue(documentId, out var eFileTexasDocument))
            {
                return null;
            }

            return eFileTexasDocument;
        }

        protected override Tuple<bool?,Notification> Handle(Request request)
        {
            return Process(request.TimeStamp, request.EnvelopeId, request.EnvelopeDbId, request.IgnoreCache);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<bool?,Notification>>
        {
            public DateTime? TimeStamp { get; }
            public string EnvelopeId { get; }
            public int? EnvelopeDbId { get; }
            public bool IgnoreCache { get; }

            public Request(DateTime? timeStamp, string envelopeId, int? envelopeDbId=null, bool ignoreCache=false)
            {
                TimeStamp = timeStamp;
                EnvelopeId = envelopeId;
                EnvelopeDbId = envelopeDbId;
                IgnoreCache = ignoreCache;
            }
        }
    }
}
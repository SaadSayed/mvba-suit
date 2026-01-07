using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.Accumail;
using SuitSystem.Core.Service.CaseIndexWindowsService;

namespace SuitSystem.Core.Service.eFileTexas.MessageHandlers
{
    [UsedImplicitly]
    public class SystemHeartbeatMessageHandler : IMessageHandler
    {
        // private static readonly ILog eFileActivityLogger = LogManager.GetLogger(ChatEFileActivityAppender.ConfigLabel);
        private static readonly ILog efileErrorsLogger = LogManager.GetLogger(ChatEFileErrorsAppender.ConfigLabel);
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IAccumailService _accumailService;
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IUnitOfWork _unitOfWork;
        // private readonly IRavenDbSaveService _ravenDbSaveService;

        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public SystemHeartbeatMessageHandler(
            IRepository repository,
            IMediator mediator,
            IAccumailService accumailService,
            // IRavenDbSaveService ravenDbSaveService,
            IRavenDbRepository ravenDbRepository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _mediator = mediator;
            _accumailService = accumailService;
            // _ravenDbSaveService = ravenDbSaveService;
            _ravenDbRepository = ravenDbRepository;
            _unitOfWork = unitOfWork;
        }

        public bool CanHandle(MessageRequest messageRequest)
        {
            return messageRequest.Priority == (int)MessagePriority.Lowest &&
                   messageRequest.CreatedBy == "system" &&
                   messageRequest.TaskType == (int)MessageTaskType.UpdateData;
        }

        public Tuple<bool?,Notification> Handle(MessageRequest header, string dataFilePath)
        {
            NotifyOnLowDiskSpace();

            var currentDateTime = _mediator.CurrentDateTime();
            var todayAt5am = currentDateTime.Date.AddHours(5);
            var todayAt6AM = currentDateTime.Date.AddHours(6);
            if (currentDateTime < todayAt5am || currentDateTime > todayAt6AM)
            {
                return new Tuple<bool?, Notification>(true, Notification.Empty);
            }
            
            ClearEmailMessages();
            ReportExpiringAccumailService();
            ReportMissingAcceptRejectMessages();
            CaseIndexer.ForceExportSuitsWithRecentEFilingsToRavenDb();
            CaseIndexer.ExportBankruptciesToRavenDb();

            // ReSharper disable once AssignNullToNotNullAttribute
            // var cacheDirectory = _mediator.Send(new GetEFileTexasCodeCachePath.Request()).Result;
            // var files = Directory.GetFiles(cacheDirectory);
            // var anyOutOfDateFiles = files.Any(x => File.GetLastWriteTime(x) < todayAt5am);
            // if (files.Any() && !anyOutOfDateFiles)
            // {
            //     return true;
            // }
            //
            // var success = _mediator.Send(new PopulateEFileTexasCodeCache.Request()).Result;
            // if (!success)
            // {
            //     header.RunAfter = currentDateTime.AddMinutes(15).ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            //     eFileActivityLogger.Warn("Delaying the eFileTexas code cache update 15 minutes due to errors.");
            //     _ravenDbSaveService.Save(header);
            //     return Tuple<bool?,Notification>.Empty;
            // }

            return new Tuple<bool?, Notification>(true, Notification.Empty);
        }

        public void Quiesce()
        {
            // nothing to do
        }

        private void ClearEmailMessages()
        {
            IList<SentEmail> emails;
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = session.Query<SentEmail>();
                emails = session.GetAllFrom(query).ToList();
            }

            using (var session = _ravenDbRepository.OpenSessionForUpdate)
            {
                foreach (var item in emails)
                {
                    session.Delete(item);
                }

                session.SaveChanges("delete sent email hashes");
            }
        }

        private static void NotifyOnLowDiskSpace()
        {
            foreach (var drive in DriveInfo.GetDrives())
            {
                if (drive.IsReady && drive.DriveType == DriveType.Fixed)
                {
                    var availableFreeSpace = drive.AvailableFreeSpace;
                    const long ten_gigs = 10L * 1024 * 1024 * 1024;
                    if (availableFreeSpace < ten_gigs)
                    {
                        var measure = "bytes";
                        if (availableFreeSpace > 1024)
                        {
                            availableFreeSpace /= 1024;
                            measure = "KB";
                        }

                        if (availableFreeSpace > 1024)
                        {
                            availableFreeSpace /= 1024;
                            measure = "MB";
                        }

                        if (availableFreeSpace > 1024)
                        {
                            availableFreeSpace /= 1024;
                            measure = "GB";
                        }

                        aeridyAndDevLogger.Error(drive.Name + " has " + availableFreeSpace + " " + measure + " free. @wbinford");
                    }
                }
            }
        }

        private void ReportExpiringAccumailService()
        {
            try
            {
                var expirationDate = _accumailService.GetExpirationDate();
                if (!expirationDate.HasValue)
                {
                    aeridyAndDevLogger.Error("AccuMail status: " + "could not get expiration date.");
                    return;
                }

                var currentDate = _mediator.CurrentDateTime();
                if (expirationDate.Value < currentDate)
                {
                    aeridyAndDevLogger.Error("AccuMail status: " + "Expires " + expirationDate);
                    return;
                }

                if ((expirationDate.Value - currentDate).TotalDays < 10)
                {
                    aeridyAndDevLogger.Error("AccuMail status: " + "Expires " + expirationDate);
                }
            }
            catch (ApplicationException exception)
            {
                aeridyAndDevLogger.Error("Caught exception checking AccuMail expiration: " + exception.Message);
            }
        }

        private void ReportMissingAcceptRejectMessages()
        {
            var currentDateTime = _mediator.CurrentDateTime();
            if (currentDateTime.DayOfWeek == DayOfWeek.Saturday || currentDateTime.DayOfWeek == DayOfWeek.Sunday)
            {
                return; // the courts don't generally make changes on weekends
            }

            try
            {
                var filings = _repository.GetAll(new GetTwoDaysToFourMonthOldEFilingsMissingResponses(currentDateTime));
                var envelopes = filings.Select(x => x.EFileTexasCaseFilingEnvelope).Distinct().ToList();
                if (!envelopes.Any())
                {
                    return;
                }

                var message = new StringBuilder();
                message.AppendLine();
                message.AppendLine("We are missing accept/reject NFRC messages for the following:");

                if (_mediator.GetEFilingApi() == EFilingApi.USLegalPro)
                {
                    ReportUsingUsLegalPro(envelopes, currentDateTime, message);
                }
                else
                {
                    ReportUsingStored(envelopes, message);
                }

            }
            catch (Exception exception)
            {
                efileErrorsLogger.Error("Caught exception checking for filings missing NFRC messages: " + exception.Message, exception);
            }
        }

        private static void ReportUsingStored(IEnumerable<EFileTexasCaseFilingEnvelope> envelopes, StringBuilder message)
        {
            var groupedBySentDate = envelopes.GroupBy(x => x.DateSent).OrderBy(x => x.Key).ToList();
            if (!groupedBySentDate.Any())
            {
                return;
            }
            foreach (var group in groupedBySentDate)
            {
                message.AppendFormat(" on {0:yyyy-MM-dd} envelopes {1}", group.Key, string.Join(", ", group.Select(x => x.FilingEnvelopeId).OrderBy(x => x).ToArray()));
                message.AppendLine();
            }

            if (EnvironmentExtensions.IsProductionServer())
            {
                efileErrorsLogger.Error(message);
            }
        }

        private void ReportUsingUsLegalPro(List<EFileTexasCaseFilingEnvelope> envelopes, DateTime currentDateTime, StringBuilder message)
        {
            // first see if we can resolve any
            foreach (var envelope in envelopes)
            {
                _mediator.Send(new TryProcessNfrcEnvelopeViaUsLegalPro.Request(currentDateTime, envelope.FilingEnvelopeId)).Wait();
            }

            _unitOfWork.Commit();

            // get possibly reduced list from the db
            var filings = _repository.GetAll(new GetTwoDaysToFourMonthOldEFilingsMissingResponses(currentDateTime));
            envelopes = filings.Select(x => x.EFileTexasCaseFilingEnvelope).Distinct().ToList();
            if (!envelopes.Any())
            {
                return;
            }

            var groupedByStatus = envelopes
                .GroupBy(x => _mediator.Send(new TryFetchEnvelopeFromUsLegalPro.Request(x.FilingEnvelopeId, x.Id)).Result?.Envelope.Filings.FirstOrDefault()?.Status ?? "unknown")
                .Where(x=>x.Key != "unknown")
                .ToList();
            foreach (var statusGroup in groupedByStatus.OrderBy(x => x.Key))
            {
                message.AppendLine("status " + statusGroup.Key + ":");

                // ReSharper disable once PossibleInvalidOperationException
                var groupedBySentDate = statusGroup.GroupBy(x => x.DateSent?.Date).OrderBy(x => x.Key).ToList();
                foreach (var group in groupedBySentDate)
                {
                    var filingStatuses = group.Select(x =>
                            new
                            {
                                x.FilingEnvelopeId,
                                Statuses = x.EFileTexasDocumentFilings.Select(y => y.Status.Key).ToList()
                            })
                        .ToList();
                    var envelopeStatuses = filingStatuses
                        .Select(x => x.Statuses.Distinct().Count() == 1 ? x.FilingEnvelopeId : x.FilingEnvelopeId + " (" + x.Statuses.CombineAsEnglishSentence() + ")")
                        .ToList();
                    var envelopeNumbers = string.Join(", ", envelopeStatuses.OrderBy(x => x).ToArray());
                    message.AppendLine($" sent {group.Key:yyyy-MM-dd}: envelope{envelopeNumbers.ChooseSingularOrPlural("", "s")} {envelopeNumbers}");
                }
            }

            if (EnvironmentExtensions.IsProductionServer())
            {
                efileErrorsLogger.Error(message);
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using Raven.Client.Documents.Commands.Batches;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Common.Dataload
{
    [UsedImplicitly]
    public sealed class Load2000AccountsAndWaitForIndex : RequestHandler<Load2000AccountsAndWaitForIndex.Request, Notification>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private static readonly ILog dataloadLogger = LogManager.GetLogger(ChatDataLoadsAppender.ConfigLabel);
        private static readonly ILog messageProcessorLogger = LogManager.GetLogger(ChatMessageProcessorAppender.ConfigLabel);

        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [DebuggerStepThrough]
        public Load2000AccountsAndWaitForIndex(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository,
            IRavenDbSaveService ravenDbSaveService,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
            _ravenDbSaveService = ravenDbSaveService;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private Notification Import(IReadOnlyList<PropertyAccount> propertyAccounts, bool isPrimaryDataload, int setNumber, Jurisdiction jurisdiction, Service.EnterpriseData.Dataload dataload)
        {
            var entry = new DataloadLogEntry
            {
                Status = ProcessRunStatus.Running.Description,
                Name = "Loading set " + setNumber + " accounts...",
                Source = "iMPACT",
                StartTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss")
            };

            if (isPrimaryDataload)
            {
                return ImportPrimaryDataLoad(propertyAccounts, jurisdiction, entry, dataload);
            }

            return ImportOneOffDataLoad(propertyAccounts, jurisdiction, entry, dataload);
        }

        private Notification ImportOneOffDataLoad(IReadOnlyList<PropertyAccount> propertyAccounts, Jurisdiction jurisdiction, [CanBeNull] DataloadLogEntry entry, [NotNull] Service.EnterpriseData.Dataload dataload)
        {
            var currentTaxCalculationDate = _mediator.CurrentTaxCalculationDate();
            var nextTaxCalculationDate = currentTaxCalculationDate.NextMonth;
            var dataloadKey = dataload.Key;
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();

            if (propertyAccounts.Count == 1)
            {
                // one-off change, just store it
                var propertyAccount = propertyAccounts[0];
                if (propertyAccount.MessageAction == FilterDataloadAccounts.DataloadLastAccountOfLastSet)
                {
                    ChangeDataloadStatusToLoadedAndPutOnline(dataload, dataloadKey);

                    return Notification.Empty;
                }

                if (propertyAccount.OneOffDataLoad is null)
                {
                    propertyAccount.OneOffDataLoad = propertyAccount.PrimaryDataLoad;
                    propertyAccount.PrimaryDataLoad = null;
                }

                var notification = _mediator.Send(new ConvertToEnterprisePropertyAccount.Request(propertyAccount, subjurisdictionCache)).Result;
                if (!notification.Item2.IsValid)
                {
                    aeridyAndDevLogger.Error("Error converting property account - " + notification);
                }
                else
                {
                    var enterprisePropertyAccount = notification.Item1;

                    var oneOffEnterprisePropertyAccount = enterprisePropertyAccount.MapTo<OneOffEnterprisePropertyAccount>();
                    if (propertyAccount.MessageAction == MessageAction.Removed)
                    {
                        _ravenDbSaveService.Delete(oneOffEnterprisePropertyAccount);
                    }
                    else
                    {
                        _mediator.Send(new UpdateTaxRecordCurrentTotalDues.Request(enterprisePropertyAccount, currentTaxCalculationDate, subjurisdictionCache)).Wait();
                        _mediator.Send(new UpdateTaxRecordNextTotalDues.Request(enterprisePropertyAccount, nextTaxCalculationDate, subjurisdictionCache)).Wait();
                        if (propertyAccount.MessageAction == MessageAction.Added)
                        {
                            oneOffEnterprisePropertyAccount.EnterprisePropertyAccountId = null;
                            _ = oneOffEnterprisePropertyAccount.Id; // force the id to update

                            // oneOffEnterprisePropertyAccount.DateAdded = dataload.FileDate;
                        }
                        _ravenDbSaveService.Save(oneOffEnterprisePropertyAccount);
                    }
                }

                return Notification.Empty;
            }

            messageProcessorLogger.Info("updating " + propertyAccounts.Count + " accounts for one-off dataload in " + jurisdiction.ContractSortName);

            if (dataload.VerifyLog is null)
            {
                dataload.VerifyLog = new List<DataloadLogEntry>();
            }

            dataload.Status = "Loading...";
            dataload.VerifyLog.Add(entry);
            _mediator.SaveToRavenDb(dataload);

            var isLastMessageInGroup = false;
            var stats = new DataloadStatistics();
            try
            {
                // received batch containing differential property accounts for this jurisdiction, add/update/delete the old data

                using (var session = _ravenDbRepository.OpenSessionForUpdate)
                {
                    session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(2));

                    foreach (var propertyAccount in propertyAccounts)
                    {
                        if (propertyAccount.MessageAction == FilterDataloadAccounts.DataloadLastAccountOfLastSet)
                        {
                            isLastMessageInGroup = true;

                            continue;
                        }

                        if (propertyAccount.MessageAction == MessageAction.Removed)
                        {
                            session.Advanced.Defer(new DeleteCommandData(
                                propertyAccount.EnterprisePropertyAccountId.ToFullyQualifiedRavenDbId<OneOffEnterprisePropertyAccount>(),
                                null
                            ));
                            stats.Removed++;
                            continue;
                        }

                        if (propertyAccount.MessageAction == MessageAction.PreservedNoUpdate)
                        {
                            stats.Preserved++;
                            continue;
                        }

                        var notification = _mediator.Send(new ConvertToEnterprisePropertyAccount.Request(propertyAccount, subjurisdictionCache)).Result;
                        if (!notification.Item2.IsValid)
                        {
                            continue;
                        }

                        var converted = notification.Item1.MapTo<OneOffEnterprisePropertyAccount>();
                        _mediator.Send(new UpdateTaxRecordCurrentTotalDues.Request(converted, currentTaxCalculationDate, subjurisdictionCache)).Wait();
                        _mediator.Send(new UpdateTaxRecordNextTotalDues.Request(converted, nextTaxCalculationDate, subjurisdictionCache)).Wait();

                        switch (propertyAccount.MessageAction)
                        {
                            case MessageAction.Added:
                                converted.EnterprisePropertyAccountId = null;
                                _ = converted.Id; // force the id to update
                                stats.Added++;
                                // converted.DateAdded = dataload.FileDate;
                                break;
                            case MessageAction.Changed:
                                stats.Changed++;
                                break;
                            case MessageAction.Unchanged:
                                stats.Unchanged++;
                                break;
                            case MessageAction.PreservedUpdate:
                                converted.TaxRecords = new List<TaxRecord>();
                                if (converted.DateRemovedByClient is null)
                                {
                                    converted.DateRemovedByClient = dataload.FileDate;
                                }

                                stats.Preserved++;
                                break;
                        }

                        session.Store(converted);
                    }

                    session.SaveChanges("one off dataload chunk");
                }

                dataloadLogger.Info("Updated property accounts for one-off dataload in " + jurisdiction.ContractSortName);
            }
            finally
            {
                if (!(entry is null))
                {
                    entry.Name = "Updated " + stats.Sum + " property accounts -- " + stats.ToString().Replace("to be ", "");
                    entry.Status = ProcessRunStatus.Completed.Description;
                    entry.EndTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss");
                    if (!(dataload is null))
                    {
                        _mediator.SaveToRavenDb(dataload);
                        if (isLastMessageInGroup)
                        {
                            ChangeDataloadStatusToLoadedAndPutOnline(dataload, dataloadKey);
                        }
                    }
                }
            }

            return Notification.Empty;
        }

        private Notification ImportPrimaryDataLoad(IReadOnlyList<PropertyAccount> propertyAccounts, Jurisdiction jurisdiction, [CanBeNull] DataloadLogEntry entry, Service.EnterpriseData.Dataload dataload)
        {
            var bTotalsBucketPriorities = ConvertToEnterprisePropertyAccount.GetJurisdictionBTotalsBucketPriorities(jurisdiction);
            var currentTaxCalculationDate = _mediator.CurrentTaxCalculationDate();
            var nextTaxCalculationDate = currentTaxCalculationDate.NextMonth;
            var dataloadKey = dataload.Key;

            var manuallyEnteredSuitAccountsInJurisdiction = _mediator.Send(new GetManuallyEnteredSuitAccountsInJurisdictionLookup.Request(jurisdiction)).Result;
            var manuallyEnteredBankruptcyAccountsInJurisdiction = _mediator.Send(new GetManuallyEnteredBankruptcyAccountsInJurisdictionLookup.Request(jurisdiction)).Result;
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();

            if (propertyAccounts.Count == 1)
            {
                var propertyAccount = propertyAccounts[0];
                if (propertyAccount.MessageAction == FilterDataloadAccounts.DataloadLastAccountOfLastSet)
                {
                    ChangeDataloadStatusToLoadedAndPutOnline(dataload, dataloadKey);

                    return Notification.Empty;
                }

                // single change, just store it
                var notification = _mediator.Send(new ConvertToEnterprisePropertyAccount.Request(propertyAccount, subjurisdictionCache, bTotalsBucketPriorities)).Result;
                if (!notification.Item2.IsValid)
                {
                    aeridyAndDevLogger.Error("Error converting property account - " + notification);
                }
                else
                {
                    var enterprisePropertyAccount = notification.Item1;
                    if (propertyAccount.MessageAction == MessageAction.Removed)
                    {
                        _ravenDbSaveService.Delete(enterprisePropertyAccount);
                    }
                    else
                    {
                        _mediator.Send(new UpdateTaxRecordCurrentTotalDues.Request(enterprisePropertyAccount, currentTaxCalculationDate, subjurisdictionCache)).Wait();
                        _mediator.Send(new UpdateTaxRecordNextTotalDues.Request(enterprisePropertyAccount, nextTaxCalculationDate, subjurisdictionCache)).Wait();
                        if (propertyAccount.MessageAction == MessageAction.Added)
                        {
                            enterprisePropertyAccount.EnterprisePropertyAccountId = null;
                            _ = enterprisePropertyAccount.Id; // force the Id to update
                            // enterprisePropertyAccount.DateAdded = dataload.FileDate;
                        }

                        {
                            _mediator.Send(new TryUpdateSuitAndBankruptcyAccountsLinkedToDataloadAccount.Request(enterprisePropertyAccount, manuallyEnteredSuitAccountsInJurisdiction, manuallyEnteredBankruptcyAccountsInJurisdiction)).Wait();
                        }

                        _ravenDbSaveService.Save(enterprisePropertyAccount);
                    }
                }

                return Notification.Empty;
            }

            if (dataload.VerifyLog is null)
            {
                dataload.VerifyLog = new List<DataloadLogEntry>();
            }

            dataload.Status = "Loading...";
            dataload.VerifyLog.Add(entry);
            _mediator.SaveToRavenDb(dataload);

            // received batch containing differential property accounts for this jurisdiction, add/update/delete the old data

            var stats = new DataloadStatistics();
            var isLastMessageInGroup = false;

            string saveWaited;
            using (var session = _ravenDbRepository.OpenSessionForUpdate)
            {
                session.Advanced.WaitForIndexesAfterSaveChanges(TimeSpan.FromMinutes(2));

                foreach (var propertyAccount in propertyAccounts)
                {
                    if (propertyAccount.MessageAction == FilterDataloadAccounts.DataloadLastAccountOfLastSet)
                    {
                        isLastMessageInGroup = true;

                        continue;
                    }

                    if (propertyAccount.MessageAction == MessageAction.Removed)
                    {
                        session.Advanced.Defer(new DeleteCommandData(
                            propertyAccount.EnterprisePropertyAccountId.ToFullyQualifiedRavenDbId<EnterprisePropertyAccount>(),
                            null
                        ));
                        stats.Removed++;
                        continue;
                    }

                    if (propertyAccount.MessageAction == MessageAction.PreservedNoUpdate)
                    {
                        stats.Preserved++;
                        continue;
                    }

                    _mediator.Send(new UpdateTaxRecordCurrentTotalDues.Request(propertyAccount, currentTaxCalculationDate, subjurisdictionCache)).Wait();
                    _mediator.Send(new UpdateTaxRecordNextTotalDues.Request(propertyAccount, nextTaxCalculationDate, subjurisdictionCache)).Wait();
                    var notification = _mediator.Send(new ConvertToEnterprisePropertyAccount.Request(propertyAccount, subjurisdictionCache, bTotalsBucketPriorities)).Result;
                    if (!notification.Item2.IsValid)
                    {
                        continue;
                    }

                    var converted = notification.Item1;

                    switch (propertyAccount.MessageAction)
                    {
                        case MessageAction.Added:
                            converted.EnterprisePropertyAccountId = null; 
                            _ = converted.Id; // force the id to update
                            // converted.DateAdded = dataload.FileDate;
                            _mediator.Send(new TryUpdateSuitAndBankruptcyAccountsLinkedToDataloadAccount.Request(converted, manuallyEnteredSuitAccountsInJurisdiction, manuallyEnteredBankruptcyAccountsInJurisdiction)).Wait();
                            stats.Added++;
                            break;
                        case MessageAction.Changed:
                            _mediator.Send(new TryUpdateSuitAndBankruptcyAccountsLinkedToDataloadAccount.Request(converted, manuallyEnteredSuitAccountsInJurisdiction, manuallyEnteredBankruptcyAccountsInJurisdiction)).Wait();
                            stats.Changed++;
                            break;
                        case MessageAction.Unchanged:
                            _mediator.Send(new TryUpdateSuitAndBankruptcyAccountsLinkedToDataloadAccount.Request(converted, manuallyEnteredSuitAccountsInJurisdiction, manuallyEnteredBankruptcyAccountsInJurisdiction)).Wait();
                            stats.Unchanged++;
                            break;
                        case MessageAction.PreservedUpdate:
                            converted.TaxRecords = new List<TaxRecord>();
                            if (converted.DateRemovedByClient is null)
                            {
                                converted.DateRemovedByClient = dataload.FileDate;
                            }

                            stats.Preserved++;
                            break;
                    }

                    session.Store(converted);
                }

                var saveTimer = new Stopwatch();
                saveTimer.Start();
                session.SaveChanges("primary dataload chunk");
                saveWaited = saveTimer.Elapsed.TotalSeconds.ToString("0.00");
            }

            dataloadLogger.Info("Updated " + stats.Sum + " property accounts in " + jurisdiction.ContractSortName + ", waited " + saveWaited + " seconds (save)");

            if (!(entry is null))
            {
                entry.Name = "Updated " + stats.Sum + " property accounts -- " + stats.ToString().Replace("to be ", "");
                entry.Status = ProcessRunStatus.Completed.Description;
                entry.EndTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss");
                _mediator.SaveToRavenDb(dataload);
                if (isLastMessageInGroup)
                {
                    ChangeDataloadStatusToLoadedAndPutOnline(dataload, dataloadKey);
                }
            }

            return Notification.Empty;
        }

        private void ChangeDataloadStatusToLoadedAndPutOnline([CanBeNull] Service.EnterpriseData.Dataload dataload, string dataloadKey)
        {
            if (!(dataload is null))
            {
                dataload.Status = "Loaded";
                dataload.DateLoaded = _mediator.CurrentDateTime();
                if (!(dataload.VerifyLog is null))
                {
                    foreach (var item in dataload.VerifyLog.Where(x => x.Status != ProcessRunStatus.Completed.Description))
                    {
                        item.Status = ProcessRunStatus.Completed.Description;
                    }

                    var last = dataload.VerifyLog.LastOrDefault(x => x.EndTime is null && x.Name == StartDataloadLoadAsync.LoadDataIntoRavenDb);
                    if (!(last is null))
                    {
                        last.Status = ProcessRunStatus.Completed.Description;
                        last.EndTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss");
                    }
                }

                _mediator.SaveToRavenDb(dataload);
                _ravenDbMessageRepository.Save(new PutDataloadOnlineAsync.Request(dataloadKey), _mediator.CurrentUser().LoginName, runAfter:_mediator.CurrentDateTime().AddSeconds(30));
            }
        }

        protected override Notification Handle(Request request)
        {
            return Import(request.PropertyAccounts, request.IsPrimaryDataload, request.SetNumber, request.Jurisdiction, request.Dataload);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(List<PropertyAccount> propertyAccounts, bool isPrimaryDataload, int setNumber, Jurisdiction jurisdiction, Service.EnterpriseData.Dataload dataload)
            {
                PropertyAccounts = propertyAccounts;
                IsPrimaryDataload = isPrimaryDataload;
                SetNumber = setNumber;
                Jurisdiction = jurisdiction;
                Dataload = dataload;
            }

            public List<PropertyAccount> PropertyAccounts { get; }
            public bool IsPrimaryDataload { get; }
            public int SetNumber { get; }
            public Jurisdiction Jurisdiction { get; }
            public Service.EnterpriseData.Dataload Dataload { get; }
        }
    }
}
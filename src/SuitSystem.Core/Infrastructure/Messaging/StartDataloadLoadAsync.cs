using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;
using MvbaCore.Extensions;
using MvbaCore.Services;

using NHibernate;

using Raven.Client.Documents;

using SuitSystem.Accumail.Common.AccuMail;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Mediator;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Accumail;
using SuitSystem.Core.Service.BTotalsReport;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities;

using DateTimeExtensions = SuitSystem.Core.Extensions.DateTimeExtensions;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Core.Infrastructure.Messaging
{
    [UsedImplicitly]
    public sealed class StartDataloadLoadAsync : RequestHandler<StartDataloadLoadAsync.Request, Notification<ResultType>>
    {
        private static readonly ILog messageProcessorLogger = LogManager.GetLogger(ChatMessageProcessorAppender.ConfigLabel);
        public const string LoadDataIntoRavenDb = "Loading data into RavenDB.";
        private static readonly ILog dataloadLogger = LogManager.GetLogger(ChatDataLoadsAppender.ConfigLabel);
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IAccumailService _accumailService;
        private readonly ICachingRepository _cachingRepository;
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRepository _repository;

        private readonly IUnitOfWork _unitOfWork;

        [System.Diagnostics.DebuggerStepThrough]
        public StartDataloadLoadAsync(
            IUnitOfWork unitOfWork,
            IMediator mediator,
            IFileSystemService fileSystemService,
            IAccumailService accumailService,
            IRavenDbRepository ravenDbRepository,
            IRepository repository,
            ICachingRepository cachingRepository,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
            _fileSystemService = fileSystemService;
            _accumailService = accumailService;
            _ravenDbRepository = ravenDbRepository;
            _repository = repository;
            _cachingRepository = cachingRepository;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private Notification<ResultType> Create(string mapoutFileNameWithDataloadKey, string originalMapoutFileName, string dataloadEventKey, bool isPrimaryDataload)
        {
            var dataload = _mediator.TryGetDataload(dataloadEventKey);
            if (dataload is null)
            {
                return new Notification<ResultType>(Notification.ErrorFor("Dataload '" + dataloadEventKey + "' not found."))
                {
                    Item = ResultType.Error
                };
            }

            var messageDirectory = PathUtility.SuitMessages;
            var mapoutFilePathInMessageDir = Path.Combine(messageDirectory, mapoutFileNameWithDataloadKey);

            if (!_mediator.FileExists(mapoutFilePathInMessageDir))
            {
                // File.Exists won't tell you why...
                try
                {
                    // ReSharper disable once UnusedVariable
                    using (var stream = File.OpenRead(mapoutFilePathInMessageDir))
                    {
                    }
                }
                catch (Exception ex)
                {
                    aeridyAndDevLogger.Error("Error loading dataload data from file " + originalMapoutFileName + " -- ", ex);
                    return new Notification<ResultType>(Notification.ErrorFor("Could not find file " + mapoutFilePathInMessageDir))
                    {
                        Item = ResultType.Error
                    };
                }
            }

            if (dataload.VerifyLog is null)
            {
                dataload.VerifyLog = new List<DataloadLogEntry>();
            }

            var dataloadLogEntry = dataload.VerifyLog.FirstOrDefault(x => x.Name == "Preparing mapout data for load.");
            if (dataloadLogEntry is null)
            {
                dataloadLogEntry = new DataloadLogEntry
                {
                    Name = "Preparing mapout data for load.",
                    Source = "iMPACT"
                };
                dataload.VerifyLog.Add(dataloadLogEntry);
            }

            try
            {
                dataloadLogEntry.StartTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss");
                dataloadLogEntry.EndTime = null;
                dataloadLogEntry.Status = ProcessRunStatus.Running.Description;
                _mediator.SaveToRavenDb(dataload);
                Notification result;
                try
                {
                    result = ProcessMapoutFile(dataload, mapoutFilePathInMessageDir, isPrimaryDataload);
                }
                catch (LazyInitializationException)
                {
                    _unitOfWork.Reinitialize();
                    result = ProcessMapoutFile(dataload, mapoutFilePathInMessageDir, isPrimaryDataload);
                }

                if (!result.IsValid)
                {
                    aeridyAndDevLogger.Error("Error loading dataload data from file " + originalMapoutFileName + " -- " + result);
                    dataloadLogEntry.Status = ProcessRunStatus.Error.Description;
                    return new Notification<ResultType>(Notification.ErrorFor("Error loading dataload data from file " + originalMapoutFileName + " -- " + result))
                    {
                        Item = ResultType.Error
                    };
                }
                else
                {
                    if (isPrimaryDataload)
                    {
                        _ravenDbMessageRepository.Save(new PopulateRavenDbBTotalsReportAsync.Request(dataload.JurisdictionKey, dataload.Key), _mediator.CurrentUser().LoginName, DateTime.Now.AddMinutes(30), nameof(PopulateRavenDbBTotalsReportAsync) + "_" + dataload.Key);
                    }

                    // get the message archive path
                    var messageArchiveDir = Path.Combine(messageDirectory, "archive");
                    var destinationFilePath = Path.Combine(messageArchiveDir, mapoutFileNameWithDataloadKey);
                    try
                    {
                        // copy the mapout_dataload_key.txt file to messages/archive
                        _mediator.DeleteFile(destinationFilePath);
                        _mediator.CopyFile(mapoutFilePathInMessageDir, destinationFilePath);

                        var mapoutArchiveDir = _mediator.Send(new GetDataloadArchivePath.Request()).Result;
                        mapoutArchiveDir = Path.Combine(mapoutArchiveDir, dataload.JurisdictionKey);
                        _fileSystemService.CreateDirectory(mapoutArchiveDir);
                        destinationFilePath = Path.Combine(mapoutArchiveDir, mapoutFileNameWithDataloadKey);

                        // zip the mapout_dataload_key.txt file to dataload/archive/Lxxx
                        var zipCreatePath = destinationFilePath + ".7z";
                        _mediator.DeleteFile(zipCreatePath);
                        var compressor = SevenZipHelper.CreateCompressor();

                        using (var streamWriter = _fileSystemService.CreateFile(zipCreatePath))
                        {
                            using (var inStream = _fileSystemService.OpenRead(mapoutFilePathInMessageDir))
                            {
                                compressor.DefaultItemName = mapoutFileNameWithDataloadKey;
                                compressor.CompressStream(inStream, streamWriter.BaseStream);
                            }

                            streamWriter.Flush();
                        }

                        if (isPrimaryDataload)
                        {
                            _ravenDbMessageRepository.Save(new PopulateDataloadSummaryAsync.Request(zipCreatePath), _mediator.CurrentUser().LoginName, DateTime.Now.AddMinutes(5), nameof(PopulateDataloadSummaryAsync) + "_" + Path.GetFileNameWithoutExtension(zipCreatePath));
                        }

                        // remove mapout_dataload_key.txt file from messages
                        _mediator.DeleteFile(mapoutFilePathInMessageDir);

                        var dataloadFileDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
                        var mapoutExistingDir = Path.Combine(dataloadFileDirectory, "existing");
                        try
                        {
                            // try move mapout_dataload.txt from dataload to dataload/existing
                            var source = Path.Combine(dataloadFileDirectory, originalMapoutFileName);
                            if (_mediator.FileExists(source))
                            {
                                _mediator.Send(new MoveFileToDirectory.Request(source, mapoutExistingDir, true)).Wait();
                            }
                        }
                        catch (Exception e)
                        {
                            aeridyAndDevLogger.Error("Error copying mapout file to existing folder - " + originalMapoutFileName + " -- ", e);
                            dataloadLogEntry.Status = ProcessRunStatus.Error.Description;
                            return new Notification<ResultType>(Notification.ErrorFor("Error copying mapout file to existing folder - " + originalMapoutFileName + " -- " + e.Message))
                            {
                                Item = ResultType.Error
                            };
                        }
                    }
                    catch (Exception e)
                    {
                        aeridyAndDevLogger.Error("Error copying mapout file to message archive - " + originalMapoutFileName + " -- ", e);
                        dataloadLogEntry.Status = ProcessRunStatus.Error.Description;
                        return new Notification<ResultType>(Notification.ErrorFor("Error copying mapout file to message archive - " + originalMapoutFileName + " -- " + result))
                        {
                            Item = ResultType.Error
                        };
                    }
                }

                _mediator.SaveToRavenDb(dataload);
            }
            catch (Exception exception)
            {
                aeridyAndDevLogger.Error("Error loading dataload data from file " + originalMapoutFileName, exception);
                dataloadLogEntry.Status = ProcessRunStatus.Error.Description;
                _mediator.SaveToRavenDb(dataload);
                return new Notification<ResultType>(Notification.ErrorFor("Error loading dataload data from file " + originalMapoutFileName + " -- " + exception.Message))
                {
                    Item = exception.Message.Contains("Version store out of memory") ? ResultType.DelayProcessing : ResultType.Error
                };
            }
            finally
            {
                dataloadLogEntry.EndTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss");
                if (dataloadLogEntry.Status != ProcessRunStatus.Error.Description)
                {
                    dataloadLogEntry.Status = ProcessRunStatus.Completed.Description;
                }

                _mediator.SaveToRavenDb(dataload);
            }

            return new Notification<ResultType>
            {
                Item = ResultType.Processed
            };
        }

        private Notification ProcessMapoutFile(Dataload dataload, string mapoutFilePathInMessageDir, bool isPrimaryDataload)
        {
            _mediator.Send(new TakeDataloadOffline.Request(dataload.Key, dataload)).Wait();

            var dataloadAccountTaxRecords = GetAccumailedRecords(dataload, mapoutFilePathInMessageDir).OrderBy(x => x.AccountNumber).ThenBy(x => x.SubjurisdictionCode).ThenBy(x => x.TaxYear).ToList();

            var archiveDir = _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.Dataload.CsvArchiveDir);
            if (!_fileSystemService.DirectoryExists(archiveDir))
            {
                return Notification.ErrorFor(ApplicationConfigurationKeys.Dataload.CsvArchiveDir+" file path '" + archiveDir + "' does not exist.");
            }

            var messageDirectory = PathUtility.SuitMessages;
            if (!_fileSystemService.DirectoryExists(messageDirectory))
            {
                _fileSystemService.CreateDirectory(messageDirectory);
            }

            {
                // *all* dataloads for this jurisdiction that have same primary/oneoff that are not purged
                List<Dataload> allForThisJurisdiction;
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<Dataload, DataloadSearchIndex>()
                        .Where(x => x.JurisdictionKey == dataload.JurisdictionKey);

                    allForThisJurisdiction = session.GetAllFrom(query)
                        .Where(x => x.IsOneOff == dataload.IsOneOff)
                        .Where(x => x.Key != dataload.Key)
                        .Where(x => x.Status != "Purged")
                        .ToList();
                }

                // set status ... to purged
                using (var session = _ravenDbRepository.OpenSessionForUpdate)
                {
                    if (allForThisJurisdiction.Any())
                    {
                        foreach (var item in allForThisJurisdiction)
                        {
                            item.Status = "Purged";
                            session.Store(item);
                        }

                        session.SaveChanges("set all dataloads for jurisdiction " + dataload.JurisdictionKey + " to purged");
                    }
                }
            }

            // ReSharper disable once AssignNullToNotNullAttribute
            ConvertToChunkMessages(dataloadAccountTaxRecords, isPrimaryDataload, dataload);

            return Notification.Empty;
        }

        private IEnumerable<DataloadAccountTaxRecord> GetAccumailedRecords(Dataload dataload, string filePath)
        {
            return AccumailAddresses(dataload, GetTaxRecordsGroupedByAccountNumber(filePath)).SelectMany(x => x);
        }

        private IEnumerable<List<DataloadAccountTaxRecord>> AccumailAddresses(Dataload dataload, IEnumerable<List<DataloadAccountTaxRecord>> taxRecordsGroupedByAccountNumber)
        {
            var dataloadLogEntry = new DataloadLogEntry
            {
                Name = "Accumailing addresses.",
                StartTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss"),
                Status = ProcessRunStatus.Running.Description,
                Source = "iMPACT"
            };
            // ReSharper disable once PossibleNullReferenceException
            dataload.VerifyLog.Add(dataloadLogEntry);
            try
            {
                foreach (var group in taxRecordsGroupedByAccountNumber.InSetsOf(1000))
                {
                    var addresses = group
                        .Select(x => x.OrderByDescending(y => y.MailingStreet?.Length ?? 0 + y.MailingCity?.Length ?? 0 + y.MailingState?.Length ?? 0 + y.MailingZipCode?.Length ?? 0).First())
                        .Select(GetAccuMailableAddress)
                        .ToArray();

                    var accumailedAddresses = _accumailService.GetAccumailedAddresses(addresses);
                    if (!accumailedAddresses.Item2.IsValid || (accumailedAddresses.Item1.All(x => !x.IsValid) && accumailedAddresses.Item1.Any(x => !string.IsNullOrEmpty(x.Street) && !string.IsNullOrEmpty(x.City) && !string.IsNullOrEmpty(x.State))))
                    {
                        accumailedAddresses = _accumailService.GetAccumailedAddresses(addresses);
                        if (!accumailedAddresses.Item2.IsValid && !Common.EnvironmentExtensions.IsBuildServer() && !Common.EnvironmentExtensions.IsProgrammerBox())
                        {
                            throw new Exception(accumailedAddresses.Item2.ErrorsAndWarnings);
                        }
                    }

                    for (var i = 0; i < group.Count; i++)
                    {
                        var rowSet = group[i];
                        if (!accumailedAddresses.Item2.IsValid)
                        {
                            yield return group[i];
                            continue;
                        }

                        var accumailedAddressWithDeliveryPointAndCheckDigit = accumailedAddresses.Item1[i];
                        foreach (var row in rowSet)
                        {
                            var anyChanged = row.MailingStreet != accumailedAddressWithDeliveryPointAndCheckDigit.Street ||
                                             row.MailingCity != accumailedAddressWithDeliveryPointAndCheckDigit.City ||
                                             row.MailingState != accumailedAddressWithDeliveryPointAndCheckDigit.State ||
                                             row.MailingZipCode != accumailedAddressWithDeliveryPointAndCheckDigit.ZipCode ||
                                             (!string.IsNullOrEmpty(accumailedAddressWithDeliveryPointAndCheckDigit.ZipPlus) && row.MailingZipPlus != accumailedAddressWithDeliveryPointAndCheckDigit.ZipPlus);
                            if (anyChanged) // accumail improved something
                            {
                                row.MailingStreet = accumailedAddressWithDeliveryPointAndCheckDigit.Street;
                                row.MailingCity = accumailedAddressWithDeliveryPointAndCheckDigit.City;
                                row.MailingState = accumailedAddressWithDeliveryPointAndCheckDigit.State;
                                row.MailingZipCode = accumailedAddressWithDeliveryPointAndCheckDigit.ZipCode;
                                row.MailingZipPlus = accumailedAddressWithDeliveryPointAndCheckDigit.ZipPlus;
                            }
                        }

                        yield return group[i];
                    }
                }

                dataloadLogEntry.Status = ProcessRunStatus.Completed.Description;
            }
            finally
            {
                if (dataloadLogEntry.Status != ProcessRunStatus.Completed.Description)
                {
                    dataloadLogEntry.Status = ProcessRunStatus.Error.Description;
                }

                dataloadLogEntry.EndTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss");
            }
        }

        private static AccuMailableAddress GetAccuMailableAddress(DataloadAccountTaxRecord parent)
        {
            return new AccuMailableAddress
            {
                Street = parent.MailingStreet,
                City = parent.MailingCity,
                State = parent.MailingState,
                ZipCode = parent.MailingZipCode,
            };
        }

        private IEnumerable<List<DataloadAccountTaxRecord>> GetTaxRecordsGroupedByAccountNumber(string filePath)
        {
            return _mediator.Send(new GetDataloadTaxRecordsFromMapoutFile.Request(_mediator.Send(new ReadFromMapoutFile.Request(filePath)).Result, Path.GetFileName(filePath))).Result
                .GroupBy(x => new
                {
                    x.DataloadPipId,
                    x.AccountNumber,
                    x.JurisdictionCode,
                    x.SubjurisdictionCode,
                    x.TaxYear
                })
                .Select(MergeDataloadRows)
                .GroupBy(x => new
                {
                    x.DataloadPipId,
                    x.AccountNumber
                })
                .Select(x => x.ToList());
        }

        public static DataloadAccountTaxRecord MergeDataloadRows(IEnumerable<DataloadAccountTaxRecord> dataloadRows)
        {
            var rows = dataloadRows.ToArray();
            var row = rows[0];
            // based on DataLoadProcessCommandHandler.InsertNewTaxRecords in enterprise
            row.CancelIndicator = rows.Select(x => x.CancelIndicator).OrderByDescending(x => x).First();
            var ci = CancelIndicatorType.GetFor(row.CancelIndicator);
            if (!(ci is null))
            {
                row.CancelIndicator = ci.Key;
            }

            var paidIndicators = rows.Select(x => x.PaidIndicator).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();
            var anyQuarter = paidIndicators.Any(x => x == PaidIndicatorType.Quarter.DataloadFileCode);
            var anyHalf = paidIndicators.Any(x => x == PaidIndicatorType.Half.DataloadFileCode);
            if (anyHalf && anyQuarter)
            {
                throw new ArgumentException(row.AccountNumber + " " + row.SubjurisdictionCode + " " + row.TaxYear + " has both half and quarter paid indicators.");
            }

            var anyYes = paidIndicators.Any(x => x == PaidIndicatorType.Yes.DataloadFileCode);
            if (paidIndicators.Count > 1 && anyYes)
            {
                throw new ArgumentException(row.AccountNumber + " " + row.SubjurisdictionCode + " " + row.TaxYear + " has both yes and non-yes paid indicators.");
            }

            if (anyQuarter)
            {
                row.PaidIndicator = PaidIndicatorType.Quarter.DataloadFileCode;
            }
            else if (anyHalf)
            {
                row.PaidIndicator = PaidIndicatorType.Half.DataloadFileCode;
            }
            else if (anyYes)
            {
                row.PaidIndicator = PaidIndicatorType.Yes.DataloadFileCode;
            }
            else
            {
                row.PaidIndicator = PaidIndicatorType.No.DataloadFileCode;
            }

            var pi = PaidIndicatorType.GetFor(row.PaidIndicator);
            if (!(pi is null))
            {
                row.PaidIndicator = pi.Key;
            }

            row.RollbackIndicator = rows.Select(x => x.RollbackIndicator).OrderByDescending(x => x).First();
            row.OriginalTax = rows.Sum(x => x.OriginalTax);
            row.BaseTax = rows.Sum(x => x.BaseTax);
            row.InterestSinkingTax = rows.Sum(x => x.InterestSinkingTax);
            row.MaintenanceOperationsTax = rows.Sum(x => x.MaintenanceOperationsTax);
            var delinquencyDates = rows.Select(x => x.DelinquencyDate).Distinct().ToList();
            row.DelinquencyDate = delinquencyDates.Max(x => x);
            return row;
        }

        private void ConvertToChunkMessages(IEnumerable<DataloadAccountTaxRecord> dataloadAccountTaxRecords, bool isPrimaryDataLoad, Dataload dataload)
        {
            // ReSharper disable once PossibleNullReferenceException
            var jurisdictionKey = dataload.JurisdictionKey;

            var jurisdiction = _mediator.GetJurisdiction(jurisdictionKey);
            Dictionary<string, PropertyAccountHashIndexRow> existing;
            if (isPrimaryDataLoad)
            {
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<PropertyAccountHashIndexRow, PropertyAccountHashIndex>()
                        .Where(x => x.JurisdictionKey == jurisdictionKey)
                        .ProjectInto<PropertyAccountHashIndexRow>();

                    existing = session.GetAllFrom(query).ToDictionary(x => x.AccountNumber, x => x);
                }

                if (jurisdiction.DataLoadFileDate.HasValue && !string.IsNullOrEmpty(jurisdiction.DataLoadFileName))
                {
                    var oldDataloadKey = jurisdiction.Key + "_" + jurisdiction.DataLoadFileDate.Value.Year + GetDataLoadFileNameSuffix(jurisdiction.DataLoadFileName);
                    MarkOldDataloadAsPurged(dataload, oldDataloadKey);
                }
            }
            else
            {
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<OneOffEnterprisePropertyAccount, OneOffPropertyAccountIndex>()
                        .Where(x => x.JurisdictionKey == jurisdictionKey)
                        .ProjectInto<PropertyAccountHashIndexRow>();

                    existing = session.GetAllFrom(query).ToDictionary(x => x.AccountNumber, x => x);
                }

                if (jurisdiction.OneOffDataLoadFileDate.HasValue && !string.IsNullOrEmpty(jurisdiction.OneOffDataLoadFileName))
                {
                    var oldDataloadKey = jurisdiction.Key + "_" + jurisdiction.OneOffDataLoadFileDate.Value.Year + GetDataLoadFileNameSuffix(jurisdiction.OneOffDataLoadFileName);
                    MarkOldDataloadAsPurged(dataload, oldDataloadKey);
                }
            }

            // var isDifferential = existing.Any();

            var messageDataload = new Common.Messaging.SuitSystem.Messages.DataLoad
            {
                FileDate = dataload.FileDate,
                DataLoadFileName = dataload.FileName,
                JurisdictionKey = jurisdiction.Key,
                DateLoaded = dataload.DateLoaded,
                DataloadKey = dataload.Key
            };
            if (dataload.DateReceived.HasValue)
            {
                messageDataload.DateReceived = dataload.DateReceived.Value;
            }

            var setNumber = 1;
            var accountsInSuitOrBankruptcy = GetAccountsInSuitOrBankruptcy(jurisdictionKey);
            var propertyAccounts = ConvertFile(dataloadAccountTaxRecords, isPrimaryDataLoad, existing, messageDataload, accountsInSuitOrBankruptcy).InSetsOf(2000);
            var totalBaseTax = 0m;

            dataload.TotalBaseTax = totalBaseTax;
            foreach (var setOf2000 in propertyAccounts)
            {
                var toLoad = new List<PropertyAccount>();
                foreach (var account in setOf2000)
                {
                    if (account.MessageAction == MessageAction.Added || account.MessageAction == MessageAction.Changed || account.MessageAction == MessageAction.Unchanged)
                    {
                        totalBaseTax += account.TaxRecords.Sum(x => x.BaseTax);
                    }

                    if (isPrimaryDataLoad && account.PrimaryDataLoad is null)
                    {
                        account.PrimaryDataLoad = messageDataload;
                    }
                    else if (!isPrimaryDataLoad && account.OneOffDataLoad is null)
                    {
                        account.OneOffDataLoad = messageDataload;
                    }

                    toLoad.Add(account);
                }

                dataload.TotalBaseTax = totalBaseTax;
                _mediator.SaveToRavenDb(dataload);

                if (toLoad.Count > 0)
                {
                    // not just the marker record
                    _mediator.Send(new Load2000AccountsAndWaitForIndex.Request(toLoad, isPrimaryDataLoad, setNumber, jurisdiction, dataload)).Wait();
                }

                setNumber++;
            }
        }

        private static string GetDataLoadFileNameSuffix(string dataloadFileName)
        {
            var lastDigitIdx = dataloadFileName.LastIndexOfAny(new[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' });
            if (lastDigitIdx == -1)
            {
                return "";
            }

            var suffix = dataloadFileName.Substring(1 + lastDigitIdx);
            return suffix;
        }

        private void MarkOldDataloadAsPurged(Dataload dataload, string oldDataloadKey)
        {
            var oldDataload = _mediator.TryGetDataload(oldDataloadKey);
            if (!(oldDataload is null) && !(dataload is null) && oldDataload.Key != dataload.Key && oldDataload.Status != "Purged")
            {
                if (dataload.VerifyLog is null)
                {
                    dataload.VerifyLog = new List<DataloadLogEntry>();
                }

                var logEntry = new DataloadLogEntry
                {
                    Name = "Purging old dataload " + oldDataload.Key + ".",
                    Status = ProcessRunStatus.Running.Description,
                    StartTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss"),
                    Source = "iMPACT"
                };
                dataload.VerifyLog.Add(logEntry);
                _mediator.SaveToRavenDb(dataload);
                var result = _mediator.Send(new MarkDataloadPurged.Request(oldDataloadKey)).Result;

                logEntry.EndTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss");
                if (!result.Item2.IsValid)
                {
                    logEntry.Name += " - " + result;
                    logEntry.Status = ProcessRunStatus.Error.Description;
                }
                else
                {
                    logEntry.Status = ProcessRunStatus.Completed.Description;
                }

                _mediator.SaveToRavenDb(dataload);
            }
        }

        private HashSet<string> GetAccountsInSuitOrBankruptcy(string jurisdictionKey)
        {
            var linkedSuitAccountsInJurisdiction = _repository
                .ExecuteRawSqlQuery(new LinkedSuitAccountsInJurisdictionRawSqlQuery(jurisdictionKey))
                .Select(x => x["AccountNumber"].Replace("-", "").TrimStart('0', '-'))
                .GroupBy(x => x.ToUpper())
                .Select(x => x.Key)
                .ToHashSet();

            var linkedBankruptcyAccountsInJurisdiction = _repository
                .ExecuteRawSqlQuery(new LinkedBankruptcyAccountsInJurisdictionRawSqlQuery(jurisdictionKey))
                .Select(x => x["AccountNumber"].Replace("-", "").TrimStart('0', '-'))
                .GroupBy(x => x.ToUpper())
                .Select(x => x.Key)
                .ToHashSet();
            return new HashSet<string>(linkedBankruptcyAccountsInJurisdiction.Concat(linkedSuitAccountsInJurisdiction));
        }

        private IEnumerable<PropertyAccount> ConvertFile(IEnumerable<DataloadAccountTaxRecord> dataloadAccountTaxRecords, bool isPrimaryDataLoad, Dictionary<string, PropertyAccountHashIndexRow> existing, Common.Messaging.SuitSystem.Messages.DataLoad messageDataload, HashSet<string> accountsInSuitOrBankruptcy)
        {
            // ReSharper disable once PossibleNullReferenceException
            var jurisdictionKey = messageDataload.JurisdictionKey;
            var accounts = GetAccounts(dataloadAccountTaxRecords, messageDataload, isPrimaryDataLoad);
            return _mediator.Send(new FilterDataloadAccounts.Request(isPrimaryDataLoad, existing, false, jurisdictionKey, accounts, true, accountsInSuitOrBankruptcy)).Result;
        }

        private IEnumerable<PropertyAccount> GetAccounts(IEnumerable<DataloadAccountTaxRecord> dataloadAccountTaxRecords, Common.Messaging.SuitSystem.Messages.DataLoad messageDataload, bool isPrimaryDataload)
        {
            var combinedChanges = CreateAccounts(dataloadAccountTaxRecords, messageDataload, isPrimaryDataload);
            foreach (var combinedChange in combinedChanges)
            {
                yield return combinedChange;
            }
        }

        private IEnumerable<PropertyAccount> CreateAccounts(IEnumerable<DataloadAccountTaxRecord> dataloadAccountTaxRecords, Common.Messaging.SuitSystem.Messages.DataLoad messageDataload, bool isPrimaryDataload)
        {
            var jurisdictions = _mediator.GetAllJurisdictions().Where(x => !x.Inactive).Select(x => x.JurisdictionCode).ToHashSet();
            var allSubjurisdictions = _mediator.GetAllSubjurisdictions().ToArray();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(allSubjurisdictions);
            var subjurisdictionKeys = allSubjurisdictions.Select(x => x.Key).ToHashSet();
            var holdKeyLookup = _mediator.GetAllHolds()
                .Where(x => !x.ReportingOnly)
                .Where(x => x.IsDataload)
                .Where(x => !x.HoldCode.IsNullOrEmpty(true))
                .ToDictionary(x => x.HoldCode, x => x);

            var currentDateUtc = _mediator.CurrentDateTime().ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            var currentDateTime = _mediator.CurrentDateTime();
            var currentDueDate = new DateTime(currentDateTime.Year, currentDateTime.Month, 1);
            var nextDueDate = currentDueDate.AddMonths(1);

            foreach (var taxesForAccount in dataloadAccountTaxRecords.Group((x, y) => x.AccountNumber.Equals(y.AccountNumber)))
            {
                var items = taxesForAccount.ToList();

                var orderedTaxRecords = OrderRecords(items, subjurisdictionCache);
                var common = orderedTaxRecords.First();

                var propertyAccount = ConvertToPropertyAccount(common, items.ToList(), jurisdictions, subjurisdictionKeys, messageDataload, isPrimaryDataload, currentDueDate, nextDueDate);
                if (propertyAccount is null)
                {
                    // invalid or unsupported jurisdiction id
                    var message = "Ignoring tax record with invalid/unrecognized Jurisdiction " + messageDataload.JurisdictionKey + " on account " + common.AccountNumber;
                    dataloadLogger.Warn(message);
                    throw new Exception(message);
                }

                if (propertyAccount.PrimaryDataLoad is null)
                {
                    propertyAccount.PrimaryDataLoad = messageDataload;
                }

                SetSuitFields(orderedTaxRecords, propertyAccount);
                SetBankruptcyFields(orderedTaxRecords, propertyAccount);

                var dataLoad = propertyAccount.PrimaryDataLoad ?? propertyAccount.OneOffDataLoad ?? new Common.Messaging.SuitSystem.Messages.DataLoad { FileDate = _mediator.CurrentDateTime().ConvertToUTCDateTimeIfTimeZoneIsNotUTC() };
                var dataloadFileDate = dataLoad.FileDate;
                if (propertyAccount.TaxRollOwner.Address?.ReturnDate.HasValue ?? false)
                {
                    // need to add a history record for the return that came from the tax office

                    var propertyAccountHistory = new PropertyAccountHistory
                    {
                        User = Common.Messaging.Constants.DataloadUserLoginName,
                        TypeCode = PropertyAccountHistoryType.AddressHistory.Description,
                        CreateDate = currentDateUtc.AddSeconds(5), // so returns come after updates
                        Description = "Return|"
                                      + (propertyAccount.TaxRollOwner.Name ?? "") + "|"
                                      + (propertyAccount.TaxRollOwner.Address?.CareOf ?? "") + "|" +
                                      (propertyAccount.TaxRollOwner.Address?.Street ?? "") + "|" +
                                      (propertyAccount.TaxRollOwner.Address?.City ?? "") + "|" +
                                      (propertyAccount.TaxRollOwner.Address?.State ?? "") + "|" +
                                      (propertyAccount.TaxRollOwner.Address?.ZipCode ?? "") + "|" +
                                      (propertyAccount.TaxRollOwner.Address?.ZipPlus ?? "") + "|" +
                                      (propertyAccount.TaxRollOwner.Address?.ReturnDate.Value.ToString("MM/dd/yyyy") ?? "") + "|manual|tax office|",
                        EventDate = dataloadFileDate
                    };
                    propertyAccount.History.Add(propertyAccountHistory);
                }

                var mapoutHolds = items.Select(r => r.HoldIndicator).Distinct().Where(x => !string.IsNullOrEmpty(x)).ToList();

                if (mapoutHolds.Any())
                {
                    foreach (var hold in mapoutHolds)
                    {
                        var holdType = holdKeyLookup[hold];
                        propertyAccount.Holds.Add(new PropertyAccountHold
                        {
                            HoldKey = holdType.Key,
                            AlteringUser = Common.Messaging.Constants.DataloadUserLoginName,
                            Date = dataloadFileDate,
                            Source = Common.Messaging.Constants.DataloadUserLoginName
                        });
                    }
                }

                var mapoutComments = items.Select(r => r.PropertyLoadComment).Distinct().Where(x => !string.IsNullOrEmpty(x)).ToList();
                if (mapoutComments.Any())
                {
                    foreach (var mapoutComment in mapoutComments)
                    {
                        var propertyAccountHistory = new PropertyAccountHistory
                        {
                            Description = mapoutComment,
                            TypeCode = PropertyAccountHistoryType.TaxOfficeComment.Description,
                            CreateDate = dataloadFileDate,
                            EventDate = dataloadFileDate,
                            User = Common.Messaging.Constants.DataloadUserLoginName
                        };
                        propertyAccount.History.Add(propertyAccountHistory);
                    }
                }

                propertyAccount.PropertyType = PropertyAccountType.GetFor(propertyAccount.PropertyType).OrDefault().Key;
                IoCUtility.GetInstance<ConvertToEnterprisePropertyAccount>().MarkClientTaxRecords(propertyAccount, subjurisdictionCache);
                ConvertToEnterprisePropertyAccount.ConvertTimeZonesToUTC(propertyAccount);
                yield return propertyAccount;
            }
        }

        public static List<DataloadAccountTaxRecord> OrderRecords(IEnumerable<DataloadAccountTaxRecord> dataloadAccountTaxRecords, SubjurisdictionCache subjurisdictionCache)
        {
            // if an account number has multiple property types, take the one with the lowest display order number,
            // then most recent tax year, then with lowest subjurisdiction display order number
            return dataloadAccountTaxRecords
                .OrderBy(x => PropertyAccountType.GetFor(x.PropertyType).DisplayOrderNumber)
                .ThenByDescending(x => x.TaxYear)
                .ThenBy(x =>
                {
                    var subjurisdictionKey = Subjurisdiction.CreateKey(x.JurisdictionCode, x.SubjurisdictionCode);
                    return subjurisdictionCache.ContainsKey(subjurisdictionKey) ? subjurisdictionCache.Get(subjurisdictionKey).DisplayOrderNumber : int.MaxValue;
                })
                .ToList();
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        public static void SetSuitFields(IEnumerable<DataloadAccountTaxRecord> orderedRecords, PropertyAccount propertyAccount)
        {
            var causeNumberRow = orderedRecords.FirstOrDefault(x => !string.IsNullOrEmpty(x.CauseNumber));
            if (!(causeNumberRow is null))
            {

                propertyAccount.SetJudgmentDate(causeNumberRow.TryParseDateTime(causeNumberRow.JudgmentDate), InformationSource.TaxOffice);
                messageProcessorLogger.Info("SetSuitFields updated ClientJudgmentDate on account " + propertyAccount.EnterprisePropertyAccountId + " to " + causeNumberRow.JudgmentDate);

                propertyAccount.SetSuitCauseNumber(causeNumberRow.CauseNumber.EmptyToNull(), InformationSource.TaxOffice);
                messageProcessorLogger.Info("SetSuitFields updated ClientSuitCauseNumber on account " + propertyAccount.EnterprisePropertyAccountId + " to " + causeNumberRow.CauseNumber);
            }
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        public static void SetBankruptcyFields(IEnumerable<DataloadAccountTaxRecord> orderedRecords, PropertyAccount propertyAccount)
        {
            var bankruptcyCaseNumberRow = orderedRecords.FirstOrDefault(x => !string.IsNullOrEmpty(x.Bankruptcy));
            if (!(bankruptcyCaseNumberRow is null))
            {
                messageProcessorLogger.Info("SetBankruptcyFields updated ClientBankruptcyCaseNumber on account " + propertyAccount.EnterprisePropertyAccountId + " to " + bankruptcyCaseNumberRow.Bankruptcy);
                propertyAccount.SetBankruptcyCaseNumber(bankruptcyCaseNumberRow.Bankruptcy.EmptyToNull(), InformationSource.TaxOffice);
            }
        }

        [CanBeNull]
        private static PropertyAccount ConvertToPropertyAccount(DataloadAccountTaxRecord common, IReadOnlyCollection<DataloadAccountTaxRecord> taxRecords, ICollection<string> validJurisdictionCodes, ICollection<string> subjurisdictionKeys, Common.Messaging.SuitSystem.Messages.DataLoad messageDataload, bool isPrimaryDataload, DateTime currentDueDate, DateTime nextDueDate)
        {
            var jurisdictionCode = common.JurisdictionCode;
            if (jurisdictionCode is null)
            {
                return null; // blank line
            }

            if (!validJurisdictionCodes.Contains(jurisdictionCode))
            {
                return null; // invalid or unsupported jurisdiction id
            }

            var recordSet = taxRecords;
            var propertyAccount = MapPropertyAccountFields(common);

            if (isPrimaryDataload)
            {
                propertyAccount.PrimaryDataLoad = messageDataload;
            }
            else
            {
                propertyAccount.OneOffDataLoad = messageDataload;
            }

            if (!(propertyAccount.TaxRollOwner.Address is null))
            {
                var dl = propertyAccount.PrimaryDataLoad ?? propertyAccount.OneOffDataLoad;
                if (!(dl is null) && !propertyAccount.TaxRollOwner.Address.EffectiveDate.HasValue)
                {
                    propertyAccount.TaxRollOwner.Address.EffectiveDate =
                        dl.FileDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                }
            }

            propertyAccount.History = new List<PropertyAccountHistory>();
            propertyAccount.Holds = new List<PropertyAccountHold>();
            propertyAccount.JurisdictionKey = jurisdictionCode;
            propertyAccount.TaxRecords = recordSet
                .Where(r => r.SubjurisdictionCode != "")
                .Select(x => BuildTaxRecord(x, subjurisdictionKeys, currentDueDate, nextDueDate))
                .Where(x => !(x is null))
                .OrderBy(r => r.TaxYear)
                .ThenBy(r => r.SubjurisdictionKey)
                .ToList();
            propertyAccount.MessageAction = MessageAction.Added;
            return propertyAccount;
        }

        private static PropertyAccount MapPropertyAccountFields(DataloadAccountTaxRecord r)
        {
            var pa = new PropertyAccount
            {
                AccountNumber = r.AccountNumber,
                GeoNumber = r.GeoNumber,
                PropertyType = r.PropertyType,
                TaxRollOwner = BuildOwner(r, r.Name1),
                LegalDescription = r.LegalDescription
            };

            var legalInfo = pa.LegalInfo;
            if (legalInfo is null)
            {
                legalInfo = new LegalInfo();
                pa.LegalInfo = legalInfo;
            }

            {
                legalInfo.Acres = r.Acres;
                legalInfo.Tract = r.Tract.EmptyToNull();
                legalInfo.Block = r.Block.EmptyToNull();
                legalInfo.Lot = r.Lot.EmptyToNull();
                legalInfo.Addition = r.Addition.EmptyToNull();
                legalInfo.MineralInterest = r.MineralInterest;
                legalInfo.TypeInterest = r.TypeInterest.EmptyToNull();
                legalInfo.DecimalInterest = r.DecimalInterest;
                legalInfo.LeaseType = r.LeaseType.EmptyToNull();
                legalInfo.MineralLeaseNumber = r.MineralLeaseNumber;
            }

            pa.SetBankruptcyCaseNumber(r.Bankruptcy.EmptyToNull(), InformationSource.TaxOffice);
            pa.SetJudgmentDate(r.TryParseDateTime(r.JudgmentDate), InformationSource.TaxOffice);
            pa.SetJudgmentFromYear(r.ParseInt(r.JudgmentFromYear), InformationSource.TaxOffice);
            pa.SetJudgmentToYear(r.ParseInt(r.JudgmentToYear), InformationSource.TaxOffice);
            pa.SetSuitCauseNumber(r.CauseNumber.EmptyToNull(), InformationSource.TaxOffice);
            pa.SetSitusAddress(BuildAddress(r, SitusAddressFieldMapper.GetAll()), AddressType.TaxOffice.Key);

            return pa;

            Address BuildAddress(DataloadAccountTaxRecord record, IEnumerable<IAddressFieldMapper> addressFieldMappers)
            {
                var address = new Address();
                foreach (var converter in addressFieldMappers)
                {
                    converter.Populate(record, address);
                }

                return address;
            }

            Owner BuildOwner(DataloadAccountTaxRecord record, string name = null)
            {
                return new Owner
                {
                    Address = BuildAddress(record, TaxRollAddressFieldMapper.GetAll()),
                    Name = name.EmptyToNull()
                };
            }
        }

        [CanBeNull]
        private static TaxRecord BuildTaxRecord(DataloadAccountTaxRecord r, ICollection<string> subjurisdictionKeys, DateTime currentDueDate, DateTime nextDueDate)
        {
            var jurisdictionCode = r.JurisdictionCode?.Trim();
            var subjurisdictionCode = r.SubjurisdictionCode.Trim();
            var subjurisdictionKey = Subjurisdiction.CreateKey(jurisdictionCode, subjurisdictionCode);
            if (!subjurisdictionKeys.Contains(subjurisdictionKey))
            {
                Console.Error.WriteLine("Ignoring tax record with subjurisdiction code '" + subjurisdictionCode + "' and jurisdiction code '" + jurisdictionCode + "' because that combination is missing from the lookup files. Are they current?");
                return null;
            }

            var tr = new TaxRecord
            {
                BaseTax = Math.Round(r.BaseTax, 2, MidpointRounding.AwayFromZero),
                TaxYear = int.Parse(r.TaxYear),
                CancelIndicator = r.CancelIndicator,
                InterestSinkingTax = Math.Round(r.InterestSinkingTax ?? 0, 2, MidpointRounding.AwayFromZero),
                MaintenanceOperationsTax = Math.Round(r.MaintenanceOperationsTax ?? 0, 2, MidpointRounding.AwayFromZero),
                CurrentDueDate = currentDueDate,
                NextDueDate = nextDueDate,
                PaidIndicator = r.PaidIndicator,
                RollbackIndicator = r.RollbackIndicator,
                SubjurisdictionKey = subjurisdictionKey
            };
            SetDelinquencyDate(r, tr);
            return tr;
        }

        public static void SetDelinquencyDate(DataloadAccountTaxRecord r, TaxRecord tr)
        {
            tr.DelinquencyDate = string.IsNullOrEmpty(r.DelinquencyDate) ? DateTimeExtensions.GetDelinquencyDate(tr.TaxYear) : r.TryParseDateTime(r.DelinquencyDate);

            if (tr.DelinquencyDate.HasValue && r.PaidIndicator == "Half" && tr.DelinquencyDate.Value.Month == 2)
            {
                // half pays go delinquent in July not February
                tr.DelinquencyDate = tr.DelinquencyDate.Value.AddMonths(5);
            }
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            _cachingRepository.EvictAll();
            ThreadExtensions.ClearSessionKeys(); // try to ensure that any newly created/modified Sub/Jurisdiction will be available in the mp for the dataload
            return Create(request.MapoutFileNameWithDataloadKey, request.OriginalMapoutFileName, request.DataloadEventKey, request.IsPrimaryDataload);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public Request(string mapoutFileNameWithDataloadKey, string originalMapoutFileName, string dataloadEventKey, bool isPrimaryDataload, string userLoginName)
            {
                IsPrimaryDataload = isPrimaryDataload;
                UserLoginName = userLoginName;
                MapoutFileNameWithDataloadKey = mapoutFileNameWithDataloadKey;
                OriginalMapoutFileName = originalMapoutFileName;
                DataloadEventKey = dataloadEventKey;
            }

            public string MapoutFileNameWithDataloadKey { get; }
            public string OriginalMapoutFileName { get; }
            public string DataloadEventKey { get; }
            public bool IsPrimaryDataload { get; }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            // ReSharper disable once MemberCanBePrivate.Global
            public string UserLoginName { get; }
            public MessagePriority Priority => MessagePriority.StartDataloadLoadAsync;
        }
    }
}
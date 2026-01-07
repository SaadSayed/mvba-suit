using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Service.YearTotalsReport;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Service.BTotalsReport
{
    [UsedImplicitly]
    public sealed class PopulateRavenDbBTotalsReportAsync : RequestHandler<PopulateRavenDbBTotalsReportAsync.Request, Notification<ResultType>>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public PopulateRavenDbBTotalsReportAsync(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Generate(string jurisdictionKey, string dataloadKey)
        {
            var jurisdiction = _mediator.GetJurisdiction(jurisdictionKey);
            if (jurisdiction.HasDataloadKey)
            {
                _mediator.Send(new PutDataloadOnline.Request(dataloadKey)).Wait();
                jurisdiction.DataLoadKey = dataloadKey;
            }

            var bTotalsReportRequest = new GenerateBTotalsReport.Request(
                jurisdiction.BTotalPriorities
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(x => x.BTotalsBucketType)
                    .ToArray(),
                jurisdiction,
                false,
                jurisdiction.ActiveSubjurisdictions
                    .Where(x => x.IsClient)
                    .ToArray(),
                ReportOutputType.StoreToRavenDb,
                PropertyAccountType.GetAll().ToList(),
                dataloadKey
            );
            _mediator.Send(bTotalsReportRequest).Wait();
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            Generate(request.JurisdictionKey, request.DataloadKey);
            return new Notification<ResultType>
            {
                Item = ResultType.Processed
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public Request(string jurisdictionKey, string dataloadKey)
            {
                JurisdictionKey = jurisdictionKey;
                DataloadKey = dataloadKey;
            }

            public string JurisdictionKey { get; }
            public string DataloadKey { get; }
            public MessagePriority Priority => MessagePriority.PopulateRavenDbBTotalsReportAsync;
        }
    }

    [RavenDbCollectionName("BTotalsReport")]
    public class BTotalsReport : IHaveStringId
    {
        public string JurisdictionKey { get; set; }
        public string DataloadKey { get; set; }
        public IList<YearTotalClient> YearTotalClients { get; set; }
        public string Id => DataloadKey.ToFullyQualifiedRavenDbId<BTotalsReport>();
    }

    [UsedImplicitly]
    public sealed class GenerateBTotalsReport : RequestHandler<GenerateBTotalsReport.Request, string>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [DebuggerStepThrough]
        public GenerateBTotalsReport(
            IRepository repository,
            IRavenDbRepository ravenDbRepository,
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private string GenerateReport(Request request)
        {
            IList<YearTotalClient> yearTotalClients = null;
            if (!(request.DataloadKey is null) && request.ReportOutputType != ReportOutputType.StoreToRavenDb)
            {
                BTotalsReport historicalReport;
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    historicalReport = session.Load<BTotalsReport>(request.DataloadKey.ToFullyQualifiedRavenDbId<BTotalsReport>());
                }

                if (!(historicalReport is null))
                {
                    yearTotalClients = historicalReport.YearTotalClients;
                    if (request.OutputSubjurisdictions)
                    {
                        yearTotalClients = OnlyKeepDataForRequestedSubjurisdictions(request, historicalReport.YearTotalClients);
                    }
                }
            }

            if (yearTotalClients is null)
            {
                var priorityLookup = request.BTotalsBucketsByPriority
                    .Select((x, i) => new
                    {
                        Index = i,
                        x.Key
                    })
                    .ToDictionary(x => x.Key, x => x.Index);
                var descriptionLookup = request.BTotalsBucketsByPriority.ToDictionary(x => x.Key, x => x.Description);

                IList<EnterprisePropertyAccount> updatedEnterpriseAccounts;
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
                        .Where(x => x.JurisdictionKey == request.Jurisdiction.Key);

                    var enterprisePropertyAccounts = session.GetAllFrom(query);
                    updatedEnterpriseAccounts = UpdateBucketPriorities(request.BTotalsBucketsByPriority, enterprisePropertyAccounts).ToList();
                }

                var bTotalsBySubjurisdictionKey = request.SelectedSubjurisdictions.ToDictionary(
                    x => x.Key,
                    x => GetBreakDownTotalsForSubjurisdiction(x.Key, MapReduce(updatedEnterpriseAccounts), priorityLookup, descriptionLookup));

                yearTotalClients = BuildYearTotalsList(request, bTotalsBySubjurisdictionKey, updatedEnterpriseAccounts);
                yearTotalClients = OnlyKeepDataForRequestedPropertyTypes(request, yearTotalClients);
                yearTotalClients = OnlyKeepDataForRequestedSubjurisdictions(request, yearTotalClients);
                yearTotalClients = UpdateTotalRow(yearTotalClients);
                yearTotalClients = MergeRowsByTypeAndYear(yearTotalClients);
                yearTotalClients = AddTotalsRows(request, yearTotalClients, priorityLookup);
            }

            var bTotalsFormData = Convert(request);

            if (request.ReportOutputType == ReportOutputType.Docx)
            {
                yearTotalClients = KeepSubjurisdictionDetailOrJurisdictionDetailOrBoth(request, yearTotalClients);
                var yearTotalsTemplateData = _mediator.Send(new ConvertToBTotalsTemplateData.Request(yearTotalClients, bTotalsFormData)).Result;
                var tempFilePath = GenerateTemplate(yearTotalsTemplateData, bTotalsFormData, _mediator.CurrentUser());

                return tempFilePath;
            }

            if (request.ReportOutputType == ReportOutputType.Csv)
            {
                yearTotalClients = KeepSubjurisdictionDetailOrJurisdictionDetailOrBoth(request, yearTotalClients);
                var tempFilePath = GenerateCsv(yearTotalClients, bTotalsFormData);

                return tempFilePath;
            }

            if (request.ReportOutputType == ReportOutputType.StoreToRavenDb)
            {
                // store both jurisdiction AND subjurisdiction details or all subjurisdictions, all property types
                var dataloadKey = request.DataloadKey;
                if (dataloadKey is null)
                {
                    throw new ArgumentException(nameof(request.DataloadKey) + " not specified for BTotalsReport");
                }

                var report = new BTotalsReport
                {
                    JurisdictionKey = request.Jurisdiction.Key,
                    DataloadKey = request.DataloadKey,
                    YearTotalClients = yearTotalClients
                };
                _ravenDbSaveService.Save(report);
                return report.Id;
            }

            throw new ArgumentException(nameof(request.ReportOutputType) + " not specified for BTotalsReport");
        }

        private static IList<YearTotalClient> KeepSubjurisdictionDetailOrJurisdictionDetailOrBoth(Request request, IList<YearTotalClient> yearTotalCollection)
        {
            var result = yearTotalCollection;

            var jurisdictionTotal = yearTotalCollection.FirstOrDefault(x => null == x.SubjurisdictionKey);
            if (!(jurisdictionTotal is null)) // not offline
            {
                if (!request.OutputSubjurisdictions)
                {
                    // if user doesn't want the subjurisdiction details, only output the jurisdiction totals
                    result = new List<YearTotalClient>
                    {
                        jurisdictionTotal
                    };
                }

                else if (request.OutputSubjurisdictions && (request.SelectedSubjurisdictions.Count == 1 || !(request.DataloadKey is null)))
                {
                    // if including subjurisdiction details and
                    // -- only 1 subjurisdiction, don't output the jurisdiction totals == it would be the same
                    // -- have dataload key, using historical data so user gets either jurisdiction total OR selected subjurisdictions, NOT BOTH
                    result = yearTotalCollection.Where(x => null != x.SubjurisdictionKey).ToList();
                }

                // else keep both
            }

            return result;
        }

        private static IList<YearTotalClient> MergeRowsByTypeAndYear(IList<YearTotalClient> yearTotalClients)
        {
            foreach (var ytc in yearTotalClients.Where(x => null != x.BreakDownTotals))
            {
                var grouped = ytc.BreakDownTotals
                    .GroupBy(x => new
                    {
                        x.TaxYear,
                        x.BreakdownTypeName
                    })
                    .Select(group =>
                    {
                        // we're merging away different records for different property types
                        var distinctTaxRecords = group.SelectMany(x => x.TaxRecordIds).Distinct().ToList();
                        var distinctPropertyAccounts = distinctTaxRecords.Select(x => x.EnterprisePropertyAccountId).Distinct().ToList();
                        return new BreakDownTotal
                        {
                            TaxYear = group.Key.TaxYear,
                            BaseTax = group.Sum(x => x.BaseTax),
                            BreakdownTypeName = group.Key.BreakdownTypeName,
                            ItemCount = distinctTaxRecords.Count,
                            TaxRecordIds = distinctTaxRecords,
                            Priority = group.First().Priority,
                            PropertyCount = distinctPropertyAccounts.Count,
                            EnterprisePropertyAccountIds = distinctPropertyAccounts,

                            IsTotal = false
                        };
                    })
                    .OrderBy(x => x.Priority)
                    .ThenBy(x => x.TaxYear)
                    .ToList();
                ytc.BreakDownTotals = grouped;
            }

            return yearTotalClients;
        }

        private static IList<YearTotalClient> OnlyKeepDataForRequestedPropertyTypes(Request request, IList<YearTotalClient> yearTotalClients)
        {
            var selectedAccountTypesLookup = request
                .SelectedPropertyAccountTypes.Select(x => x.Key)
                .ToHashSet();
            if (selectedAccountTypesLookup.Count != PropertyAccountType.GetAll().Count())
            {
                foreach (var ytc in yearTotalClients.Where(x => null != x.BreakDownTotals))
                {
                    ytc.BreakDownTotals = ytc.BreakDownTotals.Where(x => selectedAccountTypesLookup.Contains(x.PropertyTypeKey)).ToList();
                }
            }

            return yearTotalClients;
        }

        private static IList<YearTotalClient> OnlyKeepDataForRequestedSubjurisdictions(Request request, IList<YearTotalClient> yearTotalClients)
        {
            var filteredSubjurisdictions = request
                .SelectedSubjurisdictions.Select(x => x.Key)
                .ToHashSet();

            var totalRow = yearTotalClients.SingleOrDefault(x => null == x.SubjurisdictionCode);

            // filter out the unwanted subjurisdictions
            var subj = yearTotalClients
                .Where(x => filteredSubjurisdictions.Contains(x.SubjurisdictionKey))
                .ToList();

            // retain the total row to be updated
            var result = subj;
            if (!(totalRow is null))
            {
                result.Add(totalRow);
            }

            return result;
        }

        private static IList<YearTotalClient> UpdateTotalRow(IList<YearTotalClient> yearTotalClients)
        {
            var totalRow = yearTotalClients.SingleOrDefault(x => null == x.BreakDownTotals);
            var subj = yearTotalClients
                .Where(x => null != x.BreakDownTotals)
                .ToList();
            if (totalRow is null)
            {
                // if missing create one to prevent exception here
                totalRow = new YearTotalClient();
            }

            // update the total row
            foreach (var yearRow in totalRow.YearTotals)
            {
                var toSum = subj
                    .SelectMany(x => x.YearTotals)
                    .Where(x => x.TaxYear == yearRow.TaxYear)
                    .ToList();
                yearRow.OutstandingBaseTax = toSum.Sum(x => x.OutstandingBaseTax);
            }

            // total row must be last
            var result = subj.Concat(new[] { totalRow }).ToList();
            return result;
        }

        public static IList<YearTotalClient> AddTotalsRows(Request request, IList<YearTotalClient> yearTotalsClients, IReadOnlyDictionary<string, int> priorityLookup)
        {
            var yearTotalCollection = yearTotalsClients.Where(x => !(x.SubjurisdictionKey is null)).ToList();

            foreach (var yearTotals in yearTotalCollection)
            {
                var totalRecords = yearTotals.BreakDownTotals
                    .GroupBy(x => x.BreakdownTypeName)
                    .Select(group =>
                    {
                        var distinctTaxRecords = group.SelectMany(x => x.TaxRecordIds).Distinct().ToList();
                        var distinctPropertyAccounts = distinctTaxRecords.Select(x => x.EnterprisePropertyAccountId).Distinct().ToList();
                        return new BreakDownTotal
                        {
                            TaxYear = 0,
                            BaseTax = group.Sum(x => x.BaseTax),
                            BreakdownTypeName = group.Key,
                            ItemCount = distinctTaxRecords.Count,
                            TaxRecordIds = distinctTaxRecords,
                            Priority = group.First().Priority,
                            PropertyCount = distinctPropertyAccounts.Count,
                            EnterprisePropertyAccountIds = distinctPropertyAccounts,

                            IsTotal = true
                        };
                    })
                    .OrderBy(x => x.Priority)
                    .ThenBy(x => x.TaxYear)
                    .ToList();

                var ids = totalRecords.Select(x => x.Priority).ToHashSet();

                var blankTotalRecords = request.BTotalsBucketsByPriority
                    .Where(x => !ids.Contains(priorityLookup[x.Key]))
                    .Select(x => new BreakDownTotal
                    {
                        BreakdownTypeName = x.Description,
                        Priority = priorityLookup[x.Key],
                        IsTotal = true
                    })
                    .OrderBy(x => x.Priority);

                var list = new List<BreakDownTotal>();
                list.AddRange(yearTotals.BreakDownTotals);
                list.AddRange(totalRecords);
                list.AddRange(blankTotalRecords);
                yearTotals.BreakDownTotals = list;
            }

            var jurisdictionTotal = yearTotalsClients.FirstOrDefault(x => null == x.BreakDownTotals);
            if (!(jurisdictionTotal is null)) // not offline
            {
                jurisdictionTotal.BreakDownTotals = SumBTotalsAcrossTheJurisdiction(yearTotalCollection);
            }

            return yearTotalsClients;
        }

        private string GenerateCsv(IEnumerable<YearTotalClient> yearTotalClients, BTotalsFormData bTotalsFormData)
        {
            var wroteHeader = false;
            var outFileName = bTotalsFormData.ClientName.Replace(": ", ".") + "." + bTotalsFormData.CreateDate.ToString("yyyyMMdd.HHmmss") + ".B-Totals.csv";
            var (writer, outputFilePath) = _mediator.Send(new CreateFileInTempDir.Request(outFileName)).Result;
            using (writer)
            {
                foreach (var yearTotalsClient in yearTotalClients.Where(x => !bTotalsFormData.OutputSubjurisdictions || !(x.SubjurisdictionCode is null)))
                {
                    var restOfHeadingsInOrder = yearTotalsClient.BreakDownTotals.Where(x => x.TaxYear == 0).OrderBy(x => x.Priority).Select(x => x.BreakdownTypeName).ToList();
                    if (!wroteHeader)
                    {
                        writer.Write("Jurisdiction Code,Jurisdiction Name");
                        if (bTotalsFormData.OutputSubjurisdictions)
                        {
                            writer.Write(",Subjurisdiction Code,Subjurisdiction Name");
                        }

                        writer.WriteLine(",Tax Year,Outstanding," + restOfHeadingsInOrder.Join(","));
                        wroteHeader = true;
                    }

                    foreach (var yearGroup in yearTotalsClient.BreakDownTotals.Where(x => x.TaxYear > 0).GroupBy(x => x.TaxYear).OrderBy(x => x.Key))
                    {
                        writer.Write(Csv.Escape(bTotalsFormData.JurisdictionCode));
                        writer.Write(',');
                        writer.Write(Csv.Escape(bTotalsFormData.JurisdictionName));
                        if (bTotalsFormData.OutputSubjurisdictions)
                        {
                            writer.Write(',');
                            writer.Write(Csv.Escape(" " + yearTotalsClient.SubjurisdictionCode));
                            writer.Write(',');
                            writer.Write(Csv.Escape(yearTotalsClient.SubjurisdictionName.Split(':').Last()));
                        }

                        writer.Write(',');
                        writer.Write(yearGroup.Key);
                        var yearTotalsForThisYear = yearTotalsClient.YearTotals.FirstOrDefault(x => x.TaxYear == yearGroup.Key.ToString());
                        writer.Write(',');
                        if (!(yearTotalsForThisYear is null))
                        {
                            writer.Write(Csv.Escape(yearTotalsForThisYear.OutstandingBaseTax.FormatAsTwoDigitDecimalValue().ToEmptyIfDoesNotContainNonZeroDigits()));
                        }

                        var yearGroupLookup = yearGroup.ToDictionary(x => x.BreakdownTypeName, x => x);
                        foreach (var heading in restOfHeadingsInOrder)
                        {
                            writer.Write(',');
                            if (!yearGroupLookup.TryGetValue(heading, out var column))
                            {
                                continue;
                            }

                            writer.Write(Csv.Escape(column.BaseTax.FormatAsTwoDigitDecimalValue().ToEmptyIfDoesNotContainNonZeroDigits()));
                        }

                        writer.WriteLine();
                    }
                }

                writer.Flush();
            }

            return outputFilePath;
        }

        [NotNull]
// ReSharper disable once ReturnTypeCanBeEnumerable.Local
        private IList<YearTotalClient> BuildYearTotalsList(Request request, IReadOnlyDictionary<string, IList<BreakDownTotal>> bTotalsBySubjurisdictionKey, IList<EnterprisePropertyAccount> propertyAccounts = null)
        {
            var selectedAccountTypesLookup = request
                .SelectedPropertyAccountTypes.Select(x => x.Key)
                .ToHashSet();

            var propertyAccountsForYearTotals = propertyAccounts?
                .Where(x => selectedAccountTypesLookup.Contains(x.PropertyType))
                .ToList();

            var yearTotals = _mediator.Send(new GetYearTotalsReportData.Request(new YearTotalsReportRequest
                {
                    Jurisdiction = request.Jurisdiction,
                    InsolvencyFilterType = Option_IncludeExcludeOnly.Include,
                    SelectedSubjurisdictions = request.SelectedSubjurisdictions,
                    OutputSubjurisdictions = true,
                    SelectedPropertyAccountTypes = request.SelectedPropertyAccountTypes,
                    DataloadKey = request.DataloadKey
                },
                propertyAccountsForYearTotals)).Result;

            var yearTotalCollection = yearTotals.Where(x => !(x.SubjurisdictionKey is null)).ToList();
            foreach (var yearTotal in yearTotalCollection)
            {
                yearTotal.BreakDownTotals = bTotalsBySubjurisdictionKey[yearTotal.SubjurisdictionKey];
            }

            return yearTotals;
        }

        private BTotalsFormData Convert(Request request)
        {
            var currentDateTime = _mediator.CurrentDateTime();
            var dataLoad = request.DataloadKey is null ? null : _ravenDbRepository.Get<Dataload>(request.DataloadKey);
            var dataLoadFileDate = dataLoad?.FileDate ?? request.Jurisdiction.DataLoadFileDate;
            return new BTotalsFormData
            {
                CreateDate = currentDateTime,
                CalculationMonth = currentDateTime,
                JurisdictionCode = request.Jurisdiction.JurisdictionCode,
                JurisdictionName = request.Jurisdiction.ContractSortName,
                ClientName = request.Jurisdiction.JurisdictionCode + ": " + request.Jurisdiction.ContractSortName,
                CreatedBy = _mediator.CurrentUser(),
                SelectedSubjurisdictions = request.SelectedSubjurisdictions
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(x => x.SubjurisdictionCode + ": " + x.ContractSortName)
                    .ToList(),
                DataLoadFileDate = dataLoadFileDate,
                HoldsByPriority = request.BTotalsBucketsByPriority
                    .Select(x => x.Description)
                    .ToList(),
                InsolventType = IncludeExcludeOnly.Include.Description,
                OutputSubjurisdictions = request.OutputSubjurisdictions,
                SelectedPropertyAccountTypes = request.SelectedPropertyAccountTypes.Select(x => x.Description).ToArray().CombineAsEnglishSentence()
            };
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private string GenerateTemplate(BTotalsTemplateData yearTotalsTemplateData, BTotalsFormData bTotalsFormData, User user)
        {
            var outputFileName = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, bTotalsFormData.ClientName.Replace(": ", ".") + "." + bTotalsFormData.CreateDate.ToString("yyyyMMdd.HHmmss") + ".B-Totals.docx");

            var notification = _mediator.Send(new QueueTemplateGeneration.Request(yearTotalsTemplateData, ReportType.BTotals.TemplateClassName, "B-Totals", outputFileName, user, true)).Result;
            if (!notification.IsValid)
            {
                throw new Exception(notification.ToString());
            }

            return outputFileName;
        }

        public static IList<BreakDownTotal> GetBreakDownTotalsForSubjurisdiction(string subjurisdictionKey, IEnumerable<BTotalsRow> bTotals, IReadOnlyDictionary<string, int> priorityLookup, IReadOnlyDictionary<string, string> descriptionLookup)
        {
            var list = bTotals
                .Where(x => x.SubjurisdictionKey == subjurisdictionKey)
                .GroupBy(x => new
                {
                    x.Bucket,
                    x.TaxYear,
                    x.PropertyTypeKey
                })
                .Select(x =>
                {
                    var distinctTaxRecordIds = x.SelectMany(y => y.TaxRecordsIds).Distinct().ToList();
                    var distinctPropertyAccountIds = distinctTaxRecordIds.Select(y => y.EnterprisePropertyAccountId).Distinct().ToList();
                    return new BreakDownTotal
                    {
                        TaxYear = x.Key.TaxYear,
// ReSharper disable once PossibleNullReferenceException
                        Priority = priorityLookup[x.Key.Bucket],
                        BreakdownTypeName = descriptionLookup[x.Key.Bucket],
                        BaseTax = x.Sum(y => y.TotalBaseTax),
                        ItemCount = distinctTaxRecordIds.Count,
                        TaxRecordIds = distinctTaxRecordIds,
                        PropertyCount = distinctPropertyAccountIds.Count,
                        PropertyTypeKey = x.Key.PropertyTypeKey,
                        EnterprisePropertyAccountIds = distinctPropertyAccountIds,
                        IsTotal = false
                    };
                })
                .OrderBy(x => x.Priority)
                .ToList();

            return list.OrderBy(x => x.TaxYear).ThenBy(x => x.Priority).ToList();
        }

        private static List<BreakDownTotal> SumBTotalsAcrossTheJurisdiction(IList<YearTotalClient> yearTotalCollection)
        {
            var breakDownTotals = new List<BreakDownTotal>();
            foreach (var group in yearTotalCollection
                         .SelectMany(x => x.BreakDownTotals)
                         .Where(x => !x.IsTotal)
                         .GroupBy(x => new
                         {
                             x.Priority,
                             x.TaxYear
                         })
                         .OrderBy(x => x.Key.Priority)
                         .ThenBy(x => x.Key.TaxYear))
            {
                var distinctTaxRecords = group.Where(x => !(x.TaxRecordIds is null)).SelectMany(x => x.TaxRecordIds).Distinct().ToList();
                var distinctPropertyAccounts = distinctTaxRecords.Select(x => x.EnterprisePropertyAccountId).Distinct().ToList();
                var row = new BreakDownTotal
                {
                    BaseTax = group.Sum(x => x.BaseTax),
                    BreakdownTypeName = group.First().BreakdownTypeName,
                    ItemCount = distinctTaxRecords.Count,
                    Priority = group.Key.Priority,
                    PropertyCount = distinctPropertyAccounts.Count,
                    TaxYear = group.Key.TaxYear
                };
                breakDownTotals.Add(row);
            }

            foreach (var group in yearTotalCollection
                         .SelectMany(x => x.BreakDownTotals)
                         .Where(x => x.IsTotal)
                         .GroupBy(x => x.Priority)
                         .OrderBy(x => x.Key))
            {
                var distinctTaxRecords = group.Where(x => !(x.TaxRecordIds is null)).SelectMany(x => x.TaxRecordIds).Distinct().ToList();
                var distinctPropertyAccounts = distinctTaxRecords.Select(x => x.EnterprisePropertyAccountId).Distinct().ToList();
                var row = new BreakDownTotal
                {
                    BaseTax = group.Sum(x => x.BaseTax),
                    BreakdownTypeName = group.First().BreakdownTypeName,
                    IsTotal = true,
                    ItemCount = distinctTaxRecords.Count,
                    Priority = group.Key,
                    PropertyCount = distinctPropertyAccounts.Count,
                    TaxYear = 0
                };
                breakDownTotals.Add(row);
            }

            return breakDownTotals
                .OrderBy(x => x.TaxYear)
                .ThenBy(x => x.Priority)
                .ToList();
        }

        public static IEnumerable<EnterprisePropertyAccount> UpdateBucketPriorities(IReadOnlyList<BTotalsBucketType> bTotalsBucketsByPriority, IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts)
        {
            foreach (var propertyAccount in enterprisePropertyAccounts)
            {
                propertyAccount.BTotalsBucket = bTotalsBucketsByPriority.First(x => x.IsMatch(propertyAccount)).Key;
                yield return propertyAccount;
            }
        }

        public static IEnumerable<BTotalsRow> MapReduce(IEnumerable<EnterprisePropertyAccount> items)
        {
            var mapped = Map(items);
            var mapReduced = Reduce(mapped);
            return mapReduced;
        }

        private static IEnumerable<BTotalsRow> Map(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts)
        {
            return from propertyAccount in enterprisePropertyAccounts
                from taxRecord in propertyAccount.TaxRecords
                select new BTotalsRow
                {
                    EnterprisePropertyAccountIds = new List<string>
                    {
                        propertyAccount.EnterprisePropertyAccountId
                    },
                    TaxYear = taxRecord.TaxYear,
                    SubjurisdictionKey = taxRecord.SubjurisdictionKey,
                    TotalBaseTax = taxRecord.BaseTax,
                    Bucket = propertyAccount.BTotalsBucket,
                    PropertyTypeKey = propertyAccount.PropertyType,
                    TaxRecordsIds = new List<TaxRecordIdentifier>
                    {
                        new TaxRecordIdentifier
                        {
                            EnterprisePropertyAccountId = propertyAccount.EnterprisePropertyAccountId,
                            SubjurisdictionKey = taxRecord.SubjurisdictionKey,
                            TaxYear = taxRecord.TaxYear
                        }
                    }
                };
        }

        private static IEnumerable<BTotalsRow> Reduce(IEnumerable<BTotalsRow> results)
        {
            return from result in results
                group result by new
                {
                    SubjurisdictionId = result.SubjurisdictionKey,
                    result.TaxYear,
                    result.Bucket,
                    result.PropertyTypeKey
                }
                into g
                let enterprisePropertyAccountIds = g.SelectMany(x => x.EnterprisePropertyAccountIds).Distinct().ToList()
                let taxRecordIds = g.SelectMany(x => x.TaxRecordsIds).Distinct().ToList()
                let totalBaseTax = g.Sum(y => y.TotalBaseTax)
                select new BTotalsRow
                {
                    TaxYear = g.Key.TaxYear,
                    SubjurisdictionKey = g.Key.SubjurisdictionId,
                    Bucket = g.Key.Bucket,
                    TotalBaseTax = totalBaseTax,
                    TaxRecordsIds = taxRecordIds,
                    PropertyTypeKey = g.Key.PropertyTypeKey,
                    EnterprisePropertyAccountIds = enterprisePropertyAccountIds
                };
        }

        protected override string Handle(Request request)
        {
            return GenerateReport(request);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(
                IReadOnlyList<BTotalsBucketType> bTotalsBucketsByPriority,
                Jurisdiction jurisdiction,
                bool outputSubjurisdictions,
                IReadOnlyList<Subjurisdiction> selectedSubjurisdictions,
                ReportOutputType reportOutputType,
                IReadOnlyList<PropertyAccountType> selectedPropertyAccountTypes,
                string dataloadKey = null)
            {
                BTotalsBucketsByPriority = bTotalsBucketsByPriority;
                Jurisdiction = jurisdiction;
                OutputSubjurisdictions = outputSubjurisdictions;
                SelectedSubjurisdictions = selectedSubjurisdictions;
                ReportOutputType = reportOutputType;
                SelectedPropertyAccountTypes = selectedPropertyAccountTypes;
                DataloadKey = dataloadKey;
            }

            public IReadOnlyList<BTotalsBucketType> BTotalsBucketsByPriority { get; }
            public Jurisdiction Jurisdiction { get; }
            public bool OutputSubjurisdictions { get; }
            public IReadOnlyList<Subjurisdiction> SelectedSubjurisdictions { get; }

            public ReportOutputType ReportOutputType { get; }
            public IReadOnlyList<PropertyAccountType> SelectedPropertyAccountTypes { get; }
            public string DataloadKey { get; }
        }

        public class BTotalsRow
        {
            public string PropertyTypeKey { get; set; }
            public string Bucket { get; set; }
            public List<string> EnterprisePropertyAccountIds { get; set; }
            public string SubjurisdictionKey { get; set; }
            public List<TaxRecordIdentifier> TaxRecordsIds { get; set; }
            public int TaxYear { get; set; }
            public decimal TotalBaseTax { get; set; }
        }

        public struct TaxRecordIdentifier
        {
            public string EnterprisePropertyAccountId;
            public string SubjurisdictionKey;
            public int TaxYear;

            public TaxRecordIdentifier(string enterprisePropertyAccountId, string subjurisdictionKey, int taxYear)
            {
                EnterprisePropertyAccountId = enterprisePropertyAccountId;
                SubjurisdictionKey = subjurisdictionKey;
                TaxYear = taxYear;
            }

            public override bool Equals(object obj)
            {
                if (!(obj is TaxRecordIdentifier other))
                {
                    return false;
                }

                if (other.EnterprisePropertyAccountId != EnterprisePropertyAccountId)
                {
                    return false;
                }

                if (other.SubjurisdictionKey != SubjurisdictionKey)
                {
                    return false;
                }

                return other.TaxYear == TaxYear;
            }

            public bool Equals(TaxRecordIdentifier other)
            {
                return EnterprisePropertyAccountId == other.EnterprisePropertyAccountId && SubjurisdictionKey == other.SubjurisdictionKey && TaxYear == other.TaxYear;
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(EnterprisePropertyAccountId, SubjurisdictionKey, TaxYear);
            }
        }
    }
}
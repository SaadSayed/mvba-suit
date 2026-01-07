using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Xpertdoc;
using SuitSystem.Core.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetTeaData : RequestHandler<GetTeaData.Request, TeaSummaryReportTemplateData>
    {
        private const int MaxAcceptableError = 3;
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetTeaData(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private TeaSummaryReportTemplateData Get(TeaReportRequest teaReportRequest)
        {
            var teaReport = new TeaSummaryReportTemplateData();
            foreach (var schoolDistrict in teaReportRequest.SchoolDistricts)
            {
                var teaSchoolDistrictReport = CreateSchoolDistrictReport(schoolDistrict, teaReportRequest.Year);
                var schoolDistrictId = schoolDistrict.Id;
                // ReSharper disable once MergeConditionalExpression
                teaSchoolDistrictReport.FiscalYearsWithErrors = Enumerable.Range(teaReportRequest.Year is null ? _mediator.CurrentDateTime().Year : teaReportRequest.Year.Value - 4, 5)
                    .Where(x => HasValidationErrors(_mediator.Send(new GetTeaDataSchoolDistrictEntry.Request(schoolDistrictId, x)).Result))
                    .Select(x => x.ToString())
                    .ToList();

                teaReport.SchoolDistrictReports.Add(teaSchoolDistrictReport);
            }

            return teaReport;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private static int GetAmountForFiscalYear(IEnumerable<TeaData> localGroup, TeaDataType type, int fiscalYear, ITeaReportEntry teaReportEntry)
        {
            var values = localGroup
                .Where(x => x.FiscalYearEndingDate.Year == fiscalYear)
                .Where(x => x.Type == type.Key)
                .ToList();
            if (!values.Any())
            {
                teaReportEntry.IsValid = false;
            }

            return values.Any() ? values.Sum(x => x.Amount) : 0;
        }

        private static DateTime GetCollectionPeriodEnd(int fiscalYear, IEnumerable<ITeaDataFiscalYear> entries)
        {
            var closestEntry = entries
                .OrderBy(x => Math.Abs(x.FiscalYearEndingDate.Year - fiscalYear))
                .FirstOrDefault();
            if (!(closestEntry is null))
            {
                return new DateTime(fiscalYear, closestEntry.FiscalYearEndingDate.Month, closestEntry.FiscalYearEndingDate.Day);
            }

            return new DateTime(fiscalYear, 8, 31);
        }

        private static IList<LevyCollectedStatisticModelForTemplates> CreateLevyEntries(IReadOnlyList<TeaData> entries, int maxFiscalYear)
        {
            var fiscalYears = entries
                .Select(x => x.FiscalYearEndingDate)
                .Distinct()
                .ToDictionary(x => x.Year);

            var entriesByYear = entries
                .GroupBy(x => x.Year)
                .OrderByDescending(x => x.Key)
                .ToList();

            var levyEntries = Enumerable.Range(maxFiscalYear - 4, 5)
                .Select(x => new LevyCollectedStatisticModelForTemplates
                {
                    Year = x - 1
                })
                .ToDictionary(x => x.Year, x => x);

            foreach (var group in entriesByYear.Where(x => levyEntries.ContainsKey(x.Key)))
            {
                var first = group.First();
                var taxYear = group.Key;
                var currentYearEntry = levyEntries[taxYear];
                var fiscalYear = taxYear + 1;
                currentYearEntry.Date = (fiscalYears.TryGetValue(fiscalYear, out var year) ? year : new DateTime(fiscalYear, first.FiscalYearEndingDate.Month, first.FiscalYearEndingDate.Day)).ToShortDateString();
                currentYearEntry.OriginalLevy = GetAmountForFiscalYear(group, TeaDataType.Levy, fiscalYear, currentYearEntry);
                currentYearEntry.NetAdjustments = GetAmountForFiscalYear(group, TeaDataType.Adjustment, fiscalYear, currentYearEntry);
            }

            foreach (var group in entriesByYear.Where(x => levyEntries.ContainsKey(x.Key - 1)))
            {
                var fiscalYear = group.Key;
                var taxYear = fiscalYear - 1;
                var previousYearEntry = levyEntries[taxYear];
                previousYearEntry.MaintenanceCollectionsCurrentAndDelinquent = GetAmountForFiscalYear(group, TeaDataType.TotalMaintenanceCollection, fiscalYear, previousYearEntry);
                previousYearEntry.DebtServiceCollectionsCurrentAndDelinquent = GetAmountForFiscalYear(group, TeaDataType.TotalDebtServiceCollection, fiscalYear, previousYearEntry);
            }

            return levyEntries.Values.OrderByDescending(x => x.Year).ToList();
        }

        private TeaSchoolDistrictReport CreateSchoolDistrictReport(SchoolDistrict schoolDistrict, int? maxFiscalYear)
        {
            var queryParameters = new List<KeyValuePair<string, object>>
            {
                new KeyValuePair<string, object>("schoolDistrictId", schoolDistrict.Id)
            };

            var query = "select * from TeaData where SchoolDistrict_Id = :schoolDistrictId";
            if (maxFiscalYear is null)
            {
                maxFiscalYear = _mediator.CurrentDateTime().Year;
            }

            queryParameters.Add(new KeyValuePair<string, object>("maxFiscalYear", new DateTime(maxFiscalYear.Value, 12, 12)));
            query += " and FiscalYearEndingDate < :maxFiscalYear";

            var entries = _repository.GetAll<TeaData>(query, queryParameters.ToArray());
            var fiscalYearEnding = GetCollectionPeriodEnd(maxFiscalYear.Value, entries);

            var teaSchoolDistrictReport = new TeaSchoolDistrictReport
            {
                Name = schoolDistrict.Name,
                Number = schoolDistrict.Number,
                County = schoolDistrict.County.Name,
                FiscalYearEndingDate = fiscalYearEnding.DisplayAs_9_23_1976(),
                LevyEntries = CreateLevyEntries(entries, maxFiscalYear.Value),
                CumulativeDelinquentCollectionEntries = CreateCumulativeDelinquentCollectionEntries(entries, maxFiscalYear.Value),
                FirstYearDelinquentCollectionEntries = CreateFirstYearDelinquentCollectionEntries(entries, maxFiscalYear.Value),
                TotalDelinquentCollectionEntries = CreateTotalDelinquentCollectionEntries(entries, maxFiscalYear.Value),
                HasComments = !string.IsNullOrEmpty(schoolDistrict.Comments),
                IsInactive = schoolDistrict.Inactive
            };
            return teaSchoolDistrictReport;
        }

        private static IList<TotalDelinquentCollectionStatisticModelForTemplates> CreateTotalDelinquentCollectionEntries(IReadOnlyList<TeaData> entries, int maxFiscalYear)
        {
            var entriesByYear = entries
                .GroupBy(x => x.Year)
                .ToDictionary(x => x.Key);

            var collectionEntries = Enumerable.Range(maxFiscalYear - 4, 5)
                .Select(x => new TotalDelinquentCollectionStatisticModelForTemplates
                {
                    FiscalYearEnding = GetCollectionPeriodEnd(x, entries),
                    IsValid = false
                })
                .ToDictionary(x => x.FiscalYearEnding.Year, x => x);

            foreach (var group in entriesByYear.Where(x => collectionEntries.ContainsKey(x.Key)).Select(x => x.Value))
            {
                var localGroup = group;
                var year = localGroup.Key;
                var entry = collectionEntries[year];
                entry.IsValid = true;

                entry.BeginningDelinquentBalance = GetAmount(localGroup, TeaDataType.TotalBeginningBalance);
                entry.NetAdjustments = GetAmountForFiscalYear(localGroup, TeaDataType.TotalAdjustment, year, entry) - GetAmountForFiscalYear(entriesByYear[year - 1], TeaDataType.Adjustment, year, entry);
                entry.MaintenanceCollections = GetAmountForFiscalYear(localGroup, TeaDataType.TotalMaintenanceCollection, year, entry) - GetAmountForFiscalYear(entriesByYear[year - 1], TeaDataType.MaintenanceCollection, year, entry);
                entry.DebtServiceCollections = GetAmountForFiscalYear(localGroup, TeaDataType.TotalDebtServiceCollection, year, entry) - GetAmountForFiscalYear(entriesByYear[year - 1], TeaDataType.DebtServiceCollection, year, entry);
            }

            foreach (var entry in collectionEntries)
            {
                var year = entry.Key;
                var collectionStart = GetCollectionPeriodStart(year - 1, entries);
                var collectionEnd = GetCollectionPeriodEnd(year, entries);

                entry.Value.CollectionPeriod = collectionStart.ToShortDateString() + " thru " + collectionEnd.ToShortDateString();
            }

            return collectionEntries.Values.OrderByDescending(x => x.FiscalYearEnding).ToList();
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private static int GetAmount(IEnumerable<TeaData> localGroup, TeaDataType teaDataType)
        {
            var teaData = localGroup.Where(x => x.Type == teaDataType.Key).ToList();
            switch (teaData.Count)
            {
                case 1:
                    return teaData.First().Amount;
                case 0:
                    return 0;
            }

            throw new InvalidOperationException("Unexpected multiple matches getting tea data by type."); // bugz 51021
        }

        private static IList<DelinquentCollectionStatisticModelForTemplates> CreateFirstYearDelinquentCollectionEntries(IReadOnlyList<TeaData> entries, int maxFiscalYear)
        {
            var entriesByYear = entries
                .GroupBy(x => x.Year)
                .OrderByDescending(x => x.Key)
                .ToList();

            var collectionEntries = Enumerable.Range(maxFiscalYear - 4, 5)
                .Select(x => new DelinquentCollectionStatisticModelForTemplates
                {
                    Year = x - 2
                })
                .ToDictionary(x => x.Year, x => x);

            foreach (var group in entriesByYear.Where(x => collectionEntries.ContainsKey(x.Key)))
            {
                var localGroup = group;
                var year = localGroup.Key;
                var fiscalYear = year + 2;
                var entry = collectionEntries[year];

                entry.BeginningDelinquentBalance = GetAmountForFiscalYear(localGroup, TeaDataType.BeginningBalance, fiscalYear, entry);
                entry.NetAdjustments = GetAmountForFiscalYear(localGroup, TeaDataType.Adjustment, fiscalYear, entry);
                entry.MaintenanceCollections = GetAmountForFiscalYear(localGroup, TeaDataType.MaintenanceCollection, fiscalYear, entry);
                entry.DebtServiceCollections = GetAmountForFiscalYear(localGroup, TeaDataType.DebtServiceCollection, fiscalYear, entry);
            }

            foreach (var entry in collectionEntries)
            {
                var fiscalYear = entry.Key + 2;
                var collectionStart = GetCollectionPeriodStart(fiscalYear - 1, entries);
                var collectionEnd = GetCollectionPeriodEnd(fiscalYear, entries);

                entry.Value.CollectionPeriod = collectionStart.ToShortDateString() + " thru " + collectionEnd.ToShortDateString();
            }

            return collectionEntries.Values.OrderByDescending(x => x.Year).ToList();
        }

        private static IList<DelinquentCollectionStatisticModelForTemplates> CreateCumulativeDelinquentCollectionEntries(IReadOnlyList<TeaData> entries, int maxFiscalYear)
        {
            var entriesByYear = entries
                .GroupBy(x => x.Year)
                .OrderByDescending(x => x.Key)
                .ToList();

            var collectionEntries = Enumerable.Range(maxFiscalYear - 4, 5)
                .Select(x => new DelinquentCollectionStatisticModelForTemplates
                {
                    Year = x - 2
                })
                .ToDictionary(x => x.Year, x => x);
            var maxYear = collectionEntries.Keys.Max() + 2;

            foreach (var group in entriesByYear.Where(x => collectionEntries.ContainsKey(x.Key)))
            {
                var localGroup = group;
                var year = localGroup.Key;
                var fiscalYear = year + 2;
                var entry = collectionEntries[year];

                entry.BeginningDelinquentBalance = GetAmountForFiscalYear(localGroup, TeaDataType.BeginningBalance, fiscalYear, entry);
                entry.NetAdjustments = GetHistoricalSumSinceFiscalYear(localGroup, TeaDataType.Adjustment, fiscalYear, entry);
                entry.MaintenanceCollections = GetHistoricalSumSinceFiscalYear(localGroup, TeaDataType.MaintenanceCollection, fiscalYear, entry);
                entry.DebtServiceCollections = GetHistoricalSumSinceFiscalYear(localGroup, TeaDataType.DebtServiceCollection, fiscalYear, entry);

                var collectionStart = GetCollectionPeriodStart(year + 1, entries);
                var collectionEnd = GetCollectionPeriodEnd(maxYear, entries);

                entry.CollectionPeriod = collectionStart.ToShortDateString() + " thru " + collectionEnd.ToShortDateString();
            }

            return collectionEntries.Values.OrderByDescending(x => x.Year).ToList();
        }

        private static DateTime GetCollectionPeriodStart(int fiscalYear, IEnumerable<ITeaDataFiscalYear> entries)
        {
            return GetCollectionPeriodEnd(fiscalYear, entries).AddDays(1);
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private static int GetHistoricalSumSinceFiscalYear(IEnumerable<TeaData> localGroup, TeaDataType type, int fiscalYear, ITeaReportEntry teaReportEntry)
        {
            var values = localGroup
                .Where(x => x.FiscalYearEndingDate.Year >= fiscalYear)
                .Where(x => x.Type == type.Key)
                .ToList();
            if (!values.Any())
            {
                teaReportEntry.IsValid = false;
            }

            return values.Any() ? values.Sum(x => x.Amount) : 0;
        }

        private static bool DifferenceExceedsAcceptableError(int sum, int total)
        {
            if (total > 0 && sum > 0)
            {
                return Math.Abs(total - sum) > MaxAcceptableError;
            }

            if (total < 0 && sum < 0)
            {
                return Math.Abs(-total + sum) > MaxAcceptableError;
            }

            return Math.Abs(total + sum) > MaxAcceptableError;
        }

        private static int GetAmountForYear(IEnumerable<TeaData> entries,
            // ReSharper disable once SuggestBaseTypeForParameter
            TeaDataType type,
            int year)
        {
            return entries.FirstOrDefault(x => x.Type == type.Key && x.Year == year).ConvertIfNotNull(x => x.Amount, 0);
        }

        private static int GetYearSum(IReadOnlyCollection<TeaData> entries, int year)
        {
            var beginningBalance = GetAmountForYear(entries, TeaDataType.BeginningBalance, year);
            var maintenance = GetAmountForYear(entries, TeaDataType.MaintenanceCollection, year);
            var debtService = GetAmountForYear(entries, TeaDataType.DebtServiceCollection, year);
            var adjustment = GetAmountForYear(entries, TeaDataType.Adjustment, year);

            return beginningBalance - maintenance - debtService + adjustment;
        }

        private static bool HasValidationErrors(TeaDataSchoolDistrictEntry teaDataSchoolDistrictEntry)
        {
            // check columns
            var beginningBalanceSum = teaDataSchoolDistrictEntry.Entries.Where(x => x.Type == TeaDataType.BeginningBalance.Key).Sum(y => y.Amount);
            var beginningBalanceTotal = teaDataSchoolDistrictEntry.Entries.FirstOrDefault(x => x.Type == TeaDataType.TotalBeginningBalance.Key).ConvertIfNotNull(x => x.Amount, 0);
            if (DifferenceExceedsAcceptableError(beginningBalanceSum, beginningBalanceTotal))
            {
                return true;
            }

            var levySum = teaDataSchoolDistrictEntry.Entries.Where(x => x.Type == TeaDataType.Levy.Key).Sum(y => y.Amount);
            var levyTotal = teaDataSchoolDistrictEntry.Entries.FirstOrDefault(x => x.Type == TeaDataType.TotalLevy.Key).ConvertIfNotNull(x => x.Amount, 0);
            if (DifferenceExceedsAcceptableError(levySum, levyTotal))
            {
                return true;
            }

            var maintenanceCollectionSum = teaDataSchoolDistrictEntry.Entries.Where(x => x.Type == TeaDataType.MaintenanceCollection.Key).Sum(y => y.Amount);
            var maintenanceCollectionTotal = teaDataSchoolDistrictEntry.Entries.FirstOrDefault(x => x.Type == TeaDataType.TotalMaintenanceCollection.Key).ConvertIfNotNull(x => x.Amount, 0);
            if (DifferenceExceedsAcceptableError(maintenanceCollectionSum, maintenanceCollectionTotal))
            {
                return true;
            }

            var debtServiceCollectionSum = teaDataSchoolDistrictEntry.Entries.Where(x => x.Type == TeaDataType.DebtServiceCollection.Key).Sum(y => y.Amount);
            var debtServiceCollectionTotal = teaDataSchoolDistrictEntry.Entries.FirstOrDefault(x => x.Type == TeaDataType.TotalDebtServiceCollection.Key).ConvertIfNotNull(x => x.Amount, 0);
            if (DifferenceExceedsAcceptableError(debtServiceCollectionSum, debtServiceCollectionTotal))
            {
                return true;
            }

            var adjustmentBalanceSum = teaDataSchoolDistrictEntry.Entries.Where(x => x.Type == TeaDataType.Adjustment.Key).Sum(y => y.Amount);
            var adjustmentTotal = teaDataSchoolDistrictEntry.Entries.FirstOrDefault(x => x.Type == TeaDataType.TotalAdjustment.Key).ConvertIfNotNull(x => x.Amount, 0);
            if (DifferenceExceedsAcceptableError(adjustmentBalanceSum, adjustmentTotal))
            {
                return true;
            }

            var endingBalanceSum = teaDataSchoolDistrictEntry.Entries.Where(x => x.Type == TeaDataType.EndingBalance.Key).Sum(y => y.Amount);
            var endingBalanceTotal = teaDataSchoolDistrictEntry.Entries.FirstOrDefault(x => x.Type == TeaDataType.TotalEndingBalance.Key).ConvertIfNotNull(x => x.Amount, 0);
            if (DifferenceExceedsAcceptableError(endingBalanceSum, endingBalanceTotal))
            {
                return true;
            }

            // check rows
            var fiscalYear = teaDataSchoolDistrictEntry.FiscalYearEndingDate.Year;

            for (var i = 2; i <= 10; i++)
            {
                var sum = GetYearSum(teaDataSchoolDistrictEntry.Entries, fiscalYear - i);
                var total = GetAmountForYear(teaDataSchoolDistrictEntry.Entries, TeaDataType.EndingBalance, fiscalYear - i);
                if (DifferenceExceedsAcceptableError(sum, total))
                {
                    return true;
                }
            }

            // levy row
            var levyRowSum = levySum
                             - GetAmountForYear(teaDataSchoolDistrictEntry.Entries, TeaDataType.MaintenanceCollection, fiscalYear - 1)
                             - GetAmountForYear(teaDataSchoolDistrictEntry.Entries, TeaDataType.DebtServiceCollection, fiscalYear - 1)
                             + GetAmountForYear(teaDataSchoolDistrictEntry.Entries, TeaDataType.Adjustment, fiscalYear - 1);
            var levyRowTotal = GetAmountForYear(teaDataSchoolDistrictEntry.Entries, TeaDataType.EndingBalance, fiscalYear - 1);
            if (DifferenceExceedsAcceptableError(levyRowSum, levyRowTotal))
            {
                return true;
            }

            // total row
            var totalRowSum = GetAmountForYear(teaDataSchoolDistrictEntry.Entries, TeaDataType.TotalBeginningBalance, fiscalYear)
                              + GetAmountForYear(teaDataSchoolDistrictEntry.Entries, TeaDataType.TotalLevy, fiscalYear)
                              - GetAmountForYear(teaDataSchoolDistrictEntry.Entries, TeaDataType.TotalMaintenanceCollection, fiscalYear)
                              - GetAmountForYear(teaDataSchoolDistrictEntry.Entries, TeaDataType.TotalDebtServiceCollection, fiscalYear)
                              + GetAmountForYear(teaDataSchoolDistrictEntry.Entries, TeaDataType.TotalAdjustment, fiscalYear);
            var totalRowTotal = GetAmountForYear(teaDataSchoolDistrictEntry.Entries, TeaDataType.TotalEndingBalance, fiscalYear);
            if (DifferenceExceedsAcceptableError(totalRowSum, totalRowTotal))
            {
                return true;
            }

            return false;
        }

        protected override TeaSummaryReportTemplateData Handle(Request request)
        {
            return Get(request.TeaReportRequest);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TeaSummaryReportTemplateData>
        {
            public Request(TeaReportRequest teaReportRequest)
            {
                TeaReportRequest = teaReportRequest;
            }

            public TeaReportRequest TeaReportRequest { get; }
        }
    }
}
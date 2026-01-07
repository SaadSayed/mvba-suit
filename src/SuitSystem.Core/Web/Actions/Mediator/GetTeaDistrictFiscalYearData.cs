using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Models;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetTeaDistrictFiscalYearData : RequestHandler<GetTeaDistrictFiscalYearData.Request, List<TeaDistrictFiscalYearData>>
    {
        private const int MaxAcceptableError = 3;
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetTeaDistrictFiscalYearData(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private List<TeaDistrictFiscalYearData> Get(TeaReportRequest teaReportRequestModel)
        {
            var queryParameters = new List<KeyValuePair<string, object>>();
            var query = new StringBuilder(@"
							select 
									SchoolDistrict_Id, 
									FiscalYearEndingDate, 
									s.Name,
									s.Number,
									MAX(t.Id) as Id, 
									c.Name as CountyName
							from TeaData t
							join SchoolDistrict s on s.Id = t.SchoolDistrict_Id 
							join County c on c.Id = s.County_Id ");
            var haveWhere = false;
            if (!(teaReportRequestModel is null))
            {
                if (teaReportRequestModel.Counties.Any())
                {
                    var counties = teaReportRequestModel.Counties;
                    query.Append("where s.County_Id in (");
                    queryParameters.AddRange(Enumerable.Range(0, counties.Count)
                        .Select(x => new KeyValuePair<string, object>("countyId" + x, counties[x].Id)));
                    query.Append(queryParameters.Where(x => x.Key.StartsWith("countyId")).Select(x => ":" + x.Key).Join(","));
                    query.Append(")");
                    haveWhere = true;
                }

                if (teaReportRequestModel.SchoolDistricts.Any())
                {
                    query.Append(haveWhere ? " and " : " where ");
                    query.Append("t.SchoolDistrict_Id in (");
                    queryParameters.AddRange(Enumerable.Range(0, teaReportRequestModel.SchoolDistricts.Count)
                        .Select(x => new KeyValuePair<string, object>("schoolDistrictId" + x, teaReportRequestModel.SchoolDistricts[x].Id)));
                    query.Append(queryParameters.Where(x => x.Key.StartsWith("schoolDistrictId")).Select(x => ":" + x.Key).Join(","));
                    query.Append(")");
                    haveWhere = true;
                }

                if (!(teaReportRequestModel.Year is null))
                {
                    query.Append(haveWhere ? " and " : " where ");
                    queryParameters.Add(new KeyValuePair<string, object>("teaListRequestModelYear", teaReportRequestModel.Year));
                    query.Append("YEAR(FiscalYearEndingDate) = :teaListRequestModelYear");
                }
            }

            query.Append(@" group by SchoolDistrict_Id, FiscalYearEndingDate, s.Name, s.Number, c.Name
						order by s.Name, FiscalYearEndingDate");

            var allSubjurisdictionFiscalYearCombinations = _repository.GetAll<TeaDistrictFiscalYearData>(query.ToString(), queryParameters.ToArray());

            var combinationsWithDataErrors = allSubjurisdictionFiscalYearCombinations
                .Where(x => HasValidationErrors(GetTeaDataSchoolDistrictEntry(x.SchoolDistrict_Id, x.FiscalYearEndingDate.Year)))
                .ToList();

            if (!(teaReportRequestModel is null))
            {
                var foundSchoolDistrictLookup = allSubjurisdictionFiscalYearCombinations.Select(x => x.SchoolDistrict_Id).ToHashSet();
                var currentYear = _mediator.CurrentDateTime().Year;
                var missingSchoolDistricts = teaReportRequestModel.SchoolDistricts
                    .Where(x => !foundSchoolDistrictLookup.Contains(x.Id))
                    .Select(x => GetTeaDistrictFiscalYearData2(teaReportRequestModel, currentYear, x))
                    .ToList();
                combinationsWithDataErrors.AddRange(missingSchoolDistricts);
            }

            return combinationsWithDataErrors;
        }

        private TeaDistrictFiscalYearData GetTeaDistrictFiscalYearData2(TeaReportRequest teaReportRequestModel, int currentYear, SchoolDistrict x)
        {
            var data = new TeaDistrictFiscalYearData
            {
                FiscalYearEndingDate = GetCollectionPeriodEnd(teaReportRequestModel.Year ?? currentYear, GetFiscalYearsForSchoolDistrict(x.Id)),
                SchoolDistrict_Id = x.Id,
                Name = x.Name,
                Number = x.Number,
                CountyName = x.County.Name
            };
            return data;
        }

        private IReadOnlyList<TeaData> GetAllTeaDataForSchoolDistrictAndFiscalYear(int schoolDistrictId, int fiscalYear)
        {
            return _repository.GetAll<TeaData>(
                "select * from TeaData where SchoolDistrict_Id = :schoolDistrictId and year(FiscalYearEndingDate) = :fiscalYear order by FiscalYearEndingDate desc, Year desc",
                new KeyValuePair<string, object>("schoolDistrictId", schoolDistrictId),
                new KeyValuePair<string, object>("fiscalYear", fiscalYear));
        }

        private TeaDataSchoolDistrictEntry GetTeaDataSchoolDistrictEntry(int schoolDistrictId, int fiscalYear)
        {
            var schoolDistrict = _mediator.GetSchoolDistrict(schoolDistrictId);
            var entries = GetAllTeaDataForSchoolDistrictAndFiscalYear(schoolDistrictId, fiscalYear);
            var teaDataSchoolDistrictEntry = new TeaDataSchoolDistrictEntry
            {
                SchoolDistrict = schoolDistrict,
                Entries = entries,
                FiscalYearEndingDate = GetCollectionPeriodEnd(fiscalYear,
                    entries.Any()
                        ? entries
                        : GetFiscalYearsForSchoolDistrict(schoolDistrictId))
            };
            return teaDataSchoolDistrictEntry;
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

        private IReadOnlyList<ITeaDataFiscalYear> GetFiscalYearsForSchoolDistrict(int schoolDistrictId)
        {
            return _repository.GetAll<TeaDataYear>(@"
select FiscalYearEndingDate
from TeaData where SchoolDistrict_Id = :schoolDistrictId
group by FiscalYearEndingDate ",
                new KeyValuePair<string, object>("schoolDistrictId", schoolDistrictId));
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

        protected override List<TeaDistrictFiscalYearData> Handle(Request request)
        {
            return Get(request.TeaReportRequest);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<TeaDistrictFiscalYearData>>
        {
            public Request(TeaReportRequest teaReportRequest)
            {
                TeaReportRequest = teaReportRequest;
            }

            public TeaReportRequest TeaReportRequest { get; }
        }
    }
}
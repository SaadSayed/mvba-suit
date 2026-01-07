using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents;
using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.YearTotalsReport;

namespace SuitSystem.Core.Service.Mediator
{

    [UsedImplicitly]
    public sealed class GetYearTotalsReportData : RequestHandler<GetYearTotalsReportData.Request, IList<YearTotalClient>>
    {

        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetYearTotalsReportData(
	        IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        public static List<Subjurisdiction> FilterSelectedSubjurisdictions(IEnumerable<Subjurisdiction> selectedSubjurisdictions)
        {
            return selectedSubjurisdictions.Where(x => x.IsClient).ToList();
        }

        public static IEnumerable<DataloadSummaryRow> FilterSummaryRows(Option_IncludeExcludeOnly insolvencyFilterType, ICollection<string> selectedSubjurisdictionKeys, IEnumerable<DataloadSummaryRow> summaryRows, string dataloadKey)
        {
            if (dataloadKey is null)
            {
                yield break;
            }

            foreach (var summaryRow in summaryRows)
            {
	            if (!selectedSubjurisdictionKeys.Contains(summaryRow.SubjurisdictionKey))
	            {
					continue;
	            }
                if (insolvencyFilterType == Option_IncludeExcludeOnly.Exclude)
                {
	                if (summaryRow.IsInsolvent)
	                {
		                continue;
	                }
                }
                else if (insolvencyFilterType == Option_IncludeExcludeOnly.Only)
                {
	                if (!summaryRow.IsInsolvent)
	                {
						continue;
	                }
                }
                yield return summaryRow;
            }
        }

        public static YearTotalDetail GetJurisdictionGrandTotal(ICollection<DataloadSummaryRow> jurisdictionSummaryRows, IEnumerable<YearTotalDetail> subjurisdictionYearTotals)
        {
            var jurisdictionTotal = new YearTotalDetail
            {
                TaxYear = "TOTAL",
                IsTotal = true
            };

            foreach (var subjurisdictionYearTotal in subjurisdictionYearTotals)
            {
                jurisdictionTotal.PaidBaseTax += subjurisdictionYearTotal.PaidBaseTax;
                jurisdictionTotal.PaidTaxRecordCount += subjurisdictionYearTotal.PaidTaxRecordCount;
                jurisdictionTotal.CanceledTaxRecordCount += subjurisdictionYearTotal.CanceledTaxRecordCount;
                jurisdictionTotal.CanceledBaseTax += subjurisdictionYearTotal.CanceledBaseTax;

                jurisdictionTotal.OutstandingRealBaseTax += subjurisdictionYearTotal.OutstandingRealBaseTax;
                jurisdictionTotal.OutstandingPersonalBaseTax += subjurisdictionYearTotal.OutstandingPersonalBaseTax;
                jurisdictionTotal.OutstandingMineralBaseTax += subjurisdictionYearTotal.OutstandingMineralBaseTax;
                jurisdictionTotal.OutstandingBaseTax += subjurisdictionYearTotal.OutstandingBaseTax;
                jurisdictionTotal.OutstandingTaxRecordCount += subjurisdictionYearTotal.OutstandingTaxRecordCount;
                jurisdictionTotal.TotalBaseTax += subjurisdictionYearTotal.TotalBaseTax;
                jurisdictionTotal.TotalTaxRecordCount += subjurisdictionYearTotal.TotalTaxRecordCount;
            }

            jurisdictionTotal.PropertyCount = jurisdictionSummaryRows.SelectMany(x => x.AccountNumbers).Distinct().Count();

			var paidCanceledBaseTax = jurisdictionTotal.PaidBaseTax + jurisdictionTotal.CanceledBaseTax;
            var paidCanceledTaxRecordCount = jurisdictionTotal.PaidTaxRecordCount + jurisdictionTotal.CanceledTaxRecordCount;
            var notPaidOrCanceled = jurisdictionSummaryRows.Where(x => !x.AllTaxRecordsPaidOrCanceled).ToList();
            jurisdictionTotal.OutstandingRealPropertyCount += notPaidOrCanceled.Where(x => x.PropertyType == PropertyAccountType.Real).SelectMany(x => x.AccountNumbers).Distinct().Count();
            jurisdictionTotal.OutstandingMineralPropertyCount += notPaidOrCanceled.Where(x => x.PropertyType == PropertyAccountType.Oil).SelectMany(x => x.AccountNumbers).Distinct().Count();
            jurisdictionTotal.OutstandingPersonalPropertyCount += notPaidOrCanceled.Where(x => x.PropertyType == PropertyAccountType.Personal).SelectMany(x => x.AccountNumbers).Distinct().Count();
            jurisdictionTotal.OutstandingPropertyCount += notPaidOrCanceled.SelectMany(x => x.AccountNumbers).Distinct().Count();
            jurisdictionTotal.PaidOrCanceledBaseTaxPercentage = 100m * paidCanceledBaseTax / jurisdictionTotal.TotalBaseTax;
            jurisdictionTotal.PaidOrCanceledTaxRecordCountPercentage = 100m * paidCanceledTaxRecordCount / jurisdictionSummaryRows.Sum(x => x.TaxRecordCount);

            jurisdictionTotal.OutstandingBaseTaxPercentage = 100m * jurisdictionTotal.OutstandingBaseTax / jurisdictionTotal.TotalBaseTax;
            return jurisdictionTotal;
        }

        public static YearTotalDetail GetJurisdictionTotalForSpecificYear(IEnumerable<DataloadSummaryRow> summaryRowsForYear, YearTotalDetail[] subjurisdictionTotalsForYear)
        {
            var outstandingAccountCountsByPropertyType = summaryRowsForYear
                .Where(x => x.PaidIndicator != PaidIndicatorType.Yes && x.CancelIndicator == CancelIndicatorType.No)
                .GroupBy(x => x.PropertyType)
                .ToDictionary(x => x.Key, x => x.Sum(y=>y.NumberOfAccounts));

            PropertyAccountType.GetAll()
                .Where(x => !outstandingAccountCountsByPropertyType.ContainsKey(x))
                .ForEach(x => outstandingAccountCountsByPropertyType.Add(x, 0));

            var jurisdictionYearTotal = new YearTotalDetail
            {
                OutstandingRealPropertyCount = outstandingAccountCountsByPropertyType[PropertyAccountType.Real],
                OutstandingMineralPropertyCount = outstandingAccountCountsByPropertyType[PropertyAccountType.Oil],
                OutstandingPersonalPropertyCount = outstandingAccountCountsByPropertyType[PropertyAccountType.Personal],
                // Column 7 - non-paid non-canceled property count
                OutstandingPropertyCount = outstandingAccountCountsByPropertyType.Values.Sum()
            };

            var first = subjurisdictionTotalsForYear.FirstOrDefault();
            if (!(first is null))
            {
                jurisdictionYearTotal.TaxYear = first.TaxYear;
            }

            foreach (var dataRow in subjurisdictionTotalsForYear)
            {
                jurisdictionYearTotal.TotalBaseTax += dataRow.TotalBaseTax;
                jurisdictionYearTotal.TotalTaxRecordCount += dataRow.TotalTaxRecordCount;
                // Column 5 - Unpaid Base Tax
                if (dataRow.OutstandingBaseTax > 0)
                {
                    jurisdictionYearTotal.OutstandingBaseTax += dataRow.OutstandingBaseTax;
                }
                // Column 6 - Unpaid item count
                if (dataRow.OutstandingTaxRecordCount > 0)
                {
                    jurisdictionYearTotal.OutstandingTaxRecordCount += dataRow.OutstandingTaxRecordCount;
                }
                // Column 8 - Paid Base Tax
                if (dataRow.PaidBaseTax > 0)
                {
                    jurisdictionYearTotal.PaidBaseTax += dataRow.PaidBaseTax;
                }
                // Column 9 = PAID_ITEM_COUNT
                if (dataRow.PaidTaxRecordCount > 0)
                {
                    jurisdictionYearTotal.PaidTaxRecordCount += dataRow.PaidTaxRecordCount;
                }
                // Column 10 - Canceled Base Tax
                if (dataRow.CanceledBaseTax > 0)
                {
                    jurisdictionYearTotal.CanceledBaseTax += dataRow.CanceledBaseTax;
                }
                // Column 11 
                if (dataRow.CanceledTaxRecordCount > 0)
                {
                    jurisdictionYearTotal.CanceledTaxRecordCount += dataRow.CanceledTaxRecordCount;
                }
                if (dataRow.OutstandingRealBaseTax > 0)
                {
                    jurisdictionYearTotal.OutstandingRealBaseTax += dataRow.OutstandingRealBaseTax;
                }
                if (dataRow.OutstandingMineralBaseTax > 0)
                {
                    jurisdictionYearTotal.OutstandingMineralBaseTax += dataRow.OutstandingMineralBaseTax;
                }
                if (dataRow.OutstandingPersonalBaseTax > 0)
                {
                    jurisdictionYearTotal.OutstandingPersonalBaseTax += dataRow.OutstandingPersonalBaseTax;
                }
            }
            // Column 12
            jurisdictionYearTotal.PaidOrCanceledBaseTaxPercentage = 100.0m * (jurisdictionYearTotal.TotalBaseTax == 0 ? 1 : (jurisdictionYearTotal.PaidBaseTax + jurisdictionYearTotal.CanceledBaseTax) / jurisdictionYearTotal.TotalBaseTax);

            // Column 13
            jurisdictionYearTotal.PaidOrCanceledTaxRecordCountPercentage = 100.0m * (jurisdictionYearTotal.TotalTaxRecordCount == 0 ? 1 : (decimal)(jurisdictionYearTotal.PaidTaxRecordCount + jurisdictionYearTotal.CanceledTaxRecordCount) / jurisdictionYearTotal.TotalTaxRecordCount);

            // Column 14
            jurisdictionYearTotal.OutstandingBaseTaxPercentage = 100.0m * (jurisdictionYearTotal.TotalBaseTax == 0 ? 0 : jurisdictionYearTotal.OutstandingBaseTax / jurisdictionYearTotal.TotalBaseTax);

            return jurisdictionYearTotal;
        }

        public static List<YearTotalDetail> GetJurisdictionYearTotals(IEnumerable<DataloadSummaryRow> jurisdictionSummaryRows, IEnumerable<YearTotalClient> subjurisdictionYearTotals)
        {
            var summariesByYear = jurisdictionSummaryRows
                .GroupBy(x => x.TaxYear)
                .ToDictionary(x => x.Key.ToString(), x => x.ToList());

            var yearTotals = subjurisdictionYearTotals
                .SelectMany(x => x.YearTotals)
                .GroupBy(x => x.TaxYear)
                .OrderBy(x => x.Key)
                .Select(x => GetJurisdictionTotalForSpecificYear(summariesByYear[x.Key], x.ToArray()))
                .ToList();

            return yearTotals;
        }

        public static YearTotalDetail GetSubjurisdictionSubTotal(ICollection<DataloadSummaryRow> subjurisdictionSummaryRows, string subjurisdictionCodeAndName, IEnumerable<YearTotalDetail> subjurisdictionYearTotals)
        {
            var subjurisdictionTotal = new YearTotalDetail
            {
                SubjurisdictionName = subjurisdictionCodeAndName,
                TaxYear = "TOTAL",
                IsTotal = true
            };

            foreach (var subjurisdictionYearTotal in subjurisdictionYearTotals)
            {
                subjurisdictionTotal.PaidBaseTax += subjurisdictionYearTotal.PaidBaseTax;
                subjurisdictionTotal.PaidTaxRecordCount += subjurisdictionYearTotal.PaidTaxRecordCount;
                subjurisdictionTotal.CanceledTaxRecordCount += subjurisdictionYearTotal.CanceledTaxRecordCount;
                subjurisdictionTotal.CanceledBaseTax += subjurisdictionYearTotal.CanceledBaseTax;

                subjurisdictionTotal.OutstandingRealBaseTax += subjurisdictionYearTotal.OutstandingRealBaseTax;
                subjurisdictionTotal.OutstandingPersonalBaseTax += subjurisdictionYearTotal.OutstandingPersonalBaseTax;
                subjurisdictionTotal.OutstandingMineralBaseTax += subjurisdictionYearTotal.OutstandingMineralBaseTax;
                subjurisdictionTotal.OutstandingBaseTax += subjurisdictionYearTotal.OutstandingBaseTax;
                subjurisdictionTotal.OutstandingTaxRecordCount += subjurisdictionYearTotal.OutstandingTaxRecordCount;
                subjurisdictionTotal.TotalBaseTax += subjurisdictionYearTotal.TotalBaseTax;
                subjurisdictionTotal.TotalTaxRecordCount += subjurisdictionYearTotal.TotalTaxRecordCount;
            }

            subjurisdictionTotal.PropertyCount = subjurisdictionSummaryRows.SelectMany(x => x.AccountNumbers).Distinct().Count();

            var paidCanceledBaseTax = subjurisdictionTotal.PaidBaseTax + subjurisdictionTotal.CanceledBaseTax;
            var paidCanceledTaxRecordCount = subjurisdictionTotal.PaidTaxRecordCount + subjurisdictionTotal.CanceledTaxRecordCount;

            var rowsNotAllPaidOrCanceled = subjurisdictionSummaryRows.Where(x => !x.AllTaxRecordsPaidOrCanceled).ToList();

            subjurisdictionTotal.OutstandingRealPropertyCount = rowsNotAllPaidOrCanceled.Where(x => x.PropertyType == PropertyAccountType.Real).SelectMany(x=>x.AccountNumbers).Distinct().Count();
            subjurisdictionTotal.OutstandingMineralPropertyCount = rowsNotAllPaidOrCanceled.Where(x => x.PropertyType == PropertyAccountType.Oil).SelectMany(x => x.AccountNumbers).Distinct().Count();
            subjurisdictionTotal.OutstandingPersonalPropertyCount = rowsNotAllPaidOrCanceled.Where(x => x.PropertyType == PropertyAccountType.Personal).SelectMany(x => x.AccountNumbers).Distinct().Count();
            subjurisdictionTotal.OutstandingPropertyCount = rowsNotAllPaidOrCanceled.SelectMany(x => x.AccountNumbers).Distinct().Count();

            subjurisdictionTotal.PaidOrCanceledBaseTaxPercentage = 100m * paidCanceledBaseTax / subjurisdictionTotal.TotalBaseTax;
            subjurisdictionTotal.PaidOrCanceledTaxRecordCountPercentage = 100m * paidCanceledTaxRecordCount / subjurisdictionSummaryRows.Sum(x => x.TaxRecordCount);

            subjurisdictionTotal.OutstandingBaseTaxPercentage = 100m * subjurisdictionTotal.OutstandingBaseTax / subjurisdictionTotal.TotalBaseTax;
            return subjurisdictionTotal;
        }

        private static YearTotalDetail GetSubjurisdictionTotalForSpecificYear(string subjurisdictionName, IReadOnlyCollection<DataloadSummaryRow> subjurisdictionSummaryRows, int taxYear)
        {
			var outstandingAccountCountsByPropertyType = subjurisdictionSummaryRows
				.Where(x => x.PaidIndicator != PaidIndicatorType.Yes && x.CancelIndicator == CancelIndicatorType.No)
				.GroupBy(x=>x.PropertyType)
				.ToDictionary(x => x.Key, x => x.Sum(y=>y.NumberOfAccounts));

			PropertyAccountType.GetAll()
				.Where(x => !outstandingAccountCountsByPropertyType.ContainsKey(x))
				.ForEach(x => outstandingAccountCountsByPropertyType.Add(x, 0));

			var subjurisdictionYearTotals = new YearTotalDetail
			{
				SubjurisdictionName = subjurisdictionName,
				OutstandingRealPropertyCount = outstandingAccountCountsByPropertyType[PropertyAccountType.Real],
				OutstandingMineralPropertyCount = outstandingAccountCountsByPropertyType[PropertyAccountType.Oil],
				OutstandingPersonalPropertyCount = outstandingAccountCountsByPropertyType[PropertyAccountType.Personal],
				// Column 7 - non-paid non-canceled property count
				OutstandingPropertyCount = outstandingAccountCountsByPropertyType.Values.Sum(),
				TaxYear = taxYear.ToString()
			};

			var workingSet = subjurisdictionSummaryRows.Where(x => x.TaxYear == taxYear).ToList();
			var canceledTaxes = workingSet.Where(x => x.CancelIndicator == CancelIndicatorType.Yes).ToList();
			var paidTaxes = workingSet.Where(x => x.CancelIndicator == CancelIndicatorType.No && x.PaidIndicator == PaidIndicatorType.Yes).ToList();
			var outstandingTaxes = workingSet.Where(x => x.CancelIndicator == CancelIndicatorType.No && x.PaidIndicator != PaidIndicatorType.Yes).ToList();

			subjurisdictionYearTotals.TotalBaseTax = workingSet.Sum(x => x.BaseTax);
			subjurisdictionYearTotals.TotalTaxRecordCount = workingSet.Sum(x => x.TaxRecordCount);
			// Column 5 - Unpaid Base Tax
			subjurisdictionYearTotals.OutstandingBaseTax = outstandingTaxes.Sum(x => x.BaseTax);
			// Column 6 - Unpaid item count
			subjurisdictionYearTotals.OutstandingTaxRecordCount = outstandingTaxes.Sum(x => x.TaxRecordCount);
			// Column 8 - Paid Base Tax
			subjurisdictionYearTotals.PaidBaseTax = paidTaxes.Sum(x => x.BaseTax);
			// Column 9 = PAID_ITEM_COUNT
			subjurisdictionYearTotals.PaidTaxRecordCount = paidTaxes.Sum(x => x.TaxRecordCount);
			// Column 10 - Canceled Base Tax
			subjurisdictionYearTotals.CanceledBaseTax = canceledTaxes.Sum(x => x.BaseTax);
			// Column 11 
			subjurisdictionYearTotals.CanceledTaxRecordCount = canceledTaxes.Sum(x => x.TaxRecordCount);

			subjurisdictionYearTotals.OutstandingRealBaseTax = outstandingTaxes.Where(x => x.PropertyType == PropertyAccountType.Real).Sum(x => x.BaseTax);
			subjurisdictionYearTotals.OutstandingMineralBaseTax = outstandingTaxes.Where(x => x.PropertyType == PropertyAccountType.Oil).Sum(x => x.BaseTax);
			subjurisdictionYearTotals.OutstandingPersonalBaseTax = outstandingTaxes.Where(x => x.PropertyType == PropertyAccountType.Personal).Sum(x => x.BaseTax);
			subjurisdictionYearTotals.PaidOrCanceledBaseTaxPercentage = 100.0m * (subjurisdictionYearTotals.TotalBaseTax == 0 ? 1 : (subjurisdictionYearTotals.PaidBaseTax + subjurisdictionYearTotals.CanceledBaseTax) / subjurisdictionYearTotals.TotalBaseTax);

			// Column 13
			subjurisdictionYearTotals.PaidOrCanceledTaxRecordCountPercentage = 100.0m * (subjurisdictionYearTotals.TotalTaxRecordCount == 0 ? 1 : (decimal)(subjurisdictionYearTotals.PaidTaxRecordCount + subjurisdictionYearTotals.CanceledTaxRecordCount) / subjurisdictionYearTotals.TotalTaxRecordCount);

			// Column 14
			subjurisdictionYearTotals.OutstandingBaseTaxPercentage = 100.0m * (subjurisdictionYearTotals.TotalBaseTax == 0 ? 0 : subjurisdictionYearTotals.OutstandingBaseTax / subjurisdictionYearTotals.TotalBaseTax);

			return subjurisdictionYearTotals;

		}

		public static YearTotalDetail GetSubjurisdictionTotalForSpecificYear(string subjurisdictionKey, string subjurisdictionName, IList<ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId> accountsWithTaxesInSubjurisdictionInYear, int taxYear)
		{
			var summaries = ConvertAccountsToDataloadSummaryRows(accountsWithTaxesInSubjurisdictionInYear)
				.Where(x=>x.SubjurisdictionKey == subjurisdictionKey)
				.ToList();
			return GetSubjurisdictionTotalForSpecificYear(subjurisdictionName, summaries, taxYear);
        }

		public static List<DataloadSummaryRow> ConvertAccountsToDataloadSummaryRows(IEnumerable<ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId> accounts)
		{
			var rowData = accounts
				.SelectMany(x =>
				{
					var allTaxRecordsPaidOrCanceled = x.TaxRecords.All(y=> y.CancelIndicator == CancelIndicatorType.Yes.Key || y.PaidIndicator == PaidIndicatorType.Yes.Key);
					return x.TaxRecords
						.Select(y => new
						{
							AccountNumber = x.EnterprisePropertyAccountId,
							x.PropertyType,
							TaxRecord = y,
							AllTaxRecordsPaidOrCanceled = allTaxRecordsPaidOrCanceled
						});
				})
				.GroupBy(x => new
				{
					x.TaxRecord.SubjurisdictionKey,
					x.PropertyType,
					x.TaxRecord.TaxYear,
					x.TaxRecord.DelinquencyDate,
					x.TaxRecord.RollbackIndicator,
					x.TaxRecord.CancelIndicator,
					x.TaxRecord.PaidIndicator,
					x.AllTaxRecordsPaidOrCanceled
				})
				.Select(x => x.ToList())
				.Select(x =>
				{
					var first = x.First();
					var row = new DataloadSummaryRow
					{
						SubjurisdictionKey = first.TaxRecord.SubjurisdictionKey,
						PropertyType = PropertyAccountType.GetFor(first.PropertyType),
						TaxYear = first.TaxRecord.TaxYear,
						CancelIndicator = CancelIndicatorType.GetFor(first.TaxRecord.CancelIndicator),
						PaidIndicator = PaidIndicatorType.GetFor(first.TaxRecord.PaidIndicator),
						DelinquencyDate = first.TaxRecord.DelinquencyDate.DisplayAs_09_23_1976(),
						AccountNumbers = x.Select(y => y.AccountNumber).Distinct().ToList(),
						BaseTax = x.Sum(y => y.TaxRecord.BaseTax),
						RollbackIndicator = RollbackIndicatorType.GetFor(first.TaxRecord.RollbackIndicator),
						TaxRecordCount = x.Count,
						AllTaxRecordsPaidOrCanceled = first.AllTaxRecordsPaidOrCanceled
					};
					return row;
				})
				.ToList();
			return rowData;
		}


		[NotNull]
        public static List<YearTotalDetail> GetSubjurisdictionYearTotals(string subjurisdictionKey, string subjurisdictionName, IEnumerable<ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId> subjurisdictionAccounts)
        {
	        var summaryRows = ConvertAccountsToDataloadSummaryRows(subjurisdictionAccounts);
	        return GetSubjurisdictionYearTotals(subjurisdictionKey, subjurisdictionName, summaryRows);
        }

		[NotNull]
		private static List<YearTotalDetail> GetSubjurisdictionYearTotals(string subjurisdictionKey, string subjurisdictionName, IEnumerable<DataloadSummaryRow> subjurisdictionSummaryRows)
        {
            var yearTotals = subjurisdictionSummaryRows
	            .Where(x=>x.SubjurisdictionKey == subjurisdictionKey)
	            .GroupBy(x=>x.TaxYear)
                .OrderBy(x => x.Key)
                .Select(x => GetSubjurisdictionTotalForSpecificYear(subjurisdictionName, x.ToList(), x.Key))
                .ToList();

            return yearTotals;
        }

        private static IList<YearTotalClient> Get(YearTotalsReportRequest yearTotalsReportRequest, IEnumerable<DataloadSummaryRow> summaryRows)
        {
	    yearTotalsReportRequest.SelectedSubjurisdictions = FilterSelectedSubjurisdictions(yearTotalsReportRequest.SelectedSubjurisdictions);

            var selectedSubjurisdictionKeysLookup = yearTotalsReportRequest.SelectedSubjurisdictions.Select(x => x.Key).ToHashSet();
            var filtered = FilterSummaryRows(yearTotalsReportRequest.InsolvencyFilterType, selectedSubjurisdictionKeysLookup, summaryRows, yearTotalsReportRequest.DataloadKey).ToList();

			var yearTotalCollection = GetYearTotalsRowsForEachSubjurisdiction(yearTotalsReportRequest, selectedSubjurisdictionKeysLookup, filtered);

            if (yearTotalCollection.Any())
            {
                var jurisdictionTotal = GetYearTotalsRowsForJurisdiction(yearTotalsReportRequest, filtered, yearTotalCollection);
	            if (!yearTotalsReportRequest.OutputSubjurisdictions)
	            {
		            yearTotalCollection.Clear();
	            }
                yearTotalCollection.Add(jurisdictionTotal);
            }

            //Return collection
            return yearTotalCollection;
        }

        private static IList<YearTotalClient> Get(YearTotalsReportRequest yearTotalsReportRequest, IEnumerable<ITaxRecordsPropertyTypeAndEnterprisePropertyAccountId> rawAccounts)
        {
	        var summaryRows = ConvertAccountsToDataloadSummaryRows(rawAccounts);
	        return Get(yearTotalsReportRequest, summaryRows);
        }

        public static List<YearTotalClient> GetYearTotalsRowsForEachSubjurisdiction(YearTotalsReportRequest yearTotalsReportRequest, IEnumerable<string> selectedSubjurisdictionKeys, IList<DataloadSummaryRow> summaryRows)
        {
            IReadOnlyDictionary<string, List<DataloadSummaryRow>> subjurisdictionSummaryRowLookup = selectedSubjurisdictionKeys.ToDictionary(x => x, x => summaryRows.Where(y => y.SubjurisdictionKey == x).ToList());

            // Loop thru each subjurisdiction and get report for it
            var yearTotalCollection = new List<YearTotalClient>();
            foreach (var subjurisdiction in yearTotalsReportRequest.SelectedSubjurisdictions.OrderBy(x => x.DisplayOrderNumber))
            {
	            if (!subjurisdictionSummaryRowLookup.TryGetValue(subjurisdiction.Key, out var subjurisdictionSummaryRows))
                {
                    subjurisdictionSummaryRows = new List<DataloadSummaryRow>();
                }
                var yearTotals = GetYearTotalsRowsForSpecificSubjurisdiction(yearTotalsReportRequest.Jurisdiction, subjurisdiction, subjurisdictionSummaryRows);
                if (yearTotals.YearTotals.Any())
                {
                    yearTotalCollection.Add(yearTotals);
                }
            }
            return yearTotalCollection;
        }

        public static YearTotalClient GetYearTotalsRowsForJurisdiction(YearTotalsReportRequest yearTotalsReportRequest, ICollection<DataloadSummaryRow> jurisdictionSummaryRows, IEnumerable<YearTotalClient> subjurisdictionYearTotals)
        {
            var jurisdictionYearTotalClient = new YearTotalClient
            {
                SubjurisdictionName = "Summary for " + yearTotalsReportRequest.Jurisdiction.JurisdictionCode + ": " + yearTotalsReportRequest.Jurisdiction.ContractSortName,
                JurisdictionName = yearTotalsReportRequest.Jurisdiction.JurisdictionCode + ": " + yearTotalsReportRequest.Jurisdiction.GetContractSortNameWithOfflineStatus(),
                YearTotals = GetJurisdictionYearTotals(jurisdictionSummaryRows, subjurisdictionYearTotals)
            };

            if (jurisdictionYearTotalClient.YearTotals.Any())
            {
                jurisdictionYearTotalClient.Total = GetJurisdictionGrandTotal(jurisdictionSummaryRows, jurisdictionYearTotalClient.YearTotals);
            }
            return jurisdictionYearTotalClient;
        }
		
        private IList<YearTotalClient> Get(YearTotalsReportRequest yearTotalsReportRequest)
        {
            return Get(yearTotalsReportRequest, LoadAccounts(yearTotalsReportRequest));
        }

        private static YearTotalClient GetYearTotalsRowsForSpecificSubjurisdiction(Jurisdiction jurisdiction, Subjurisdiction subjurisdiction, ICollection<DataloadSummaryRow> subjurisdictionSummaryRows)
        {
            var subjurisdictionName = subjurisdiction.SubjurisdictionCode + ": " + subjurisdiction.ContractSortName;
            var subjurisdictionTotals = new YearTotalClient
            {
                SubjurisdictionCode = subjurisdiction.SubjurisdictionCode,
                SubjurisdictionName = subjurisdictionName,
                SubjurisdictionKey = subjurisdiction.Key,
                JurisdictionName = jurisdiction.JurisdictionCode + ": " + jurisdiction.ContractSortName,
                YearTotals = GetSubjurisdictionYearTotals(subjurisdiction.Key, subjurisdictionName, subjurisdictionSummaryRows)
            };
            if (subjurisdictionTotals.YearTotals.Any())
            {
                subjurisdictionTotals.Total = GetSubjurisdictionSubTotal(subjurisdictionSummaryRows, subjurisdictionName, subjurisdictionTotals.YearTotals);
            }

            return subjurisdictionTotals;
        }

        private IEnumerable<DataloadSummaryRow> LoadAccounts(YearTotalsReportRequest yearTotalsReportRequest)
		{
			var selectedSubjurisdictionKeysLookup = yearTotalsReportRequest.SelectedSubjurisdictions.Select(x => x.Key).ToHashSet();
	        var allAccountTypes = yearTotalsReportRequest.SelectedPropertyAccountTypes is null || 
	                              yearTotalsReportRequest.SelectedPropertyAccountTypes.Count == 0 || 
	                              PropertyAccountType.GetAll().Count() == yearTotalsReportRequest.SelectedPropertyAccountTypes.Count;

	        if (!(yearTotalsReportRequest.DataloadKey is null))
	        {
		        var summary = _ravenDbRepository.Get<DataloadSummary>(yearTotalsReportRequest.DataloadKey.ToFullyQualifiedRavenDbId<DataloadSummary>());
		        if (!(summary is null))
		        {
			        var filteredRows = summary.Data
				        .Where(x => selectedSubjurisdictionKeysLookup.Contains(x.SubjurisdictionKey))
				        .Where(x => allAccountTypes || yearTotalsReportRequest.SelectedPropertyAccountTypes.Contains(x.PropertyType))
				        .ToList();
			        return filteredRows;
		        }
	        }

	        var selectedAccountTypesLookup = yearTotalsReportRequest.SelectedPropertyAccountTypes?
		        .Select(x => x.Key)
		        .Concat(yearTotalsReportRequest.SelectedPropertyAccountTypes.Select(x => x.Description))
		        .ToHashSet();

			List<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId> accounts;
	        using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = session.Query<EnterprisePropertyAccount, PropertyAccountIndex>()
                    .Where(x => x.JurisdictionKey == yearTotalsReportRequest.Jurisdiction.Key);
                if (selectedSubjurisdictionKeysLookup.Any())
                {
                    query = query.Where(x => x.SubjurisdictionKeys.Any(y => y.In(selectedSubjurisdictionKeysLookup)));
                }

	            if (!allAccountTypes)
	            {
		            query = query.Where(x => x.PropertyType.In(selectedAccountTypesLookup));
	            }

	            accounts = session.GetAllFrom(query.ProjectInto<TaxRecordsPropertyTypeAndEnterprisePropertyAccountId>()).ToList();
            }
	        var summaryRows = ConvertAccountsToDataloadSummaryRows(accounts);
			return summaryRows;
        }

        protected override IList<YearTotalClient> Handle(Request request)
        {
            if (request.YearTotalReportRequest.DataloadKey is null && request.YearTotalReportRequest.Jurisdiction.HasDataloadKey)
            {
                request.YearTotalReportRequest.DataloadKey = request.YearTotalReportRequest.Jurisdiction.DataLoadKey;
            }
            return request.PropertyAccounts is null
                ? Get(request.YearTotalReportRequest)
                : Get(request.YearTotalReportRequest, request.PropertyAccounts);
        }
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<YearTotalClient>>
        {
            public Request(YearTotalsReportRequest yearTotalReportRequest, IEnumerable<EnterprisePropertyAccount> propertyAccounts = null)
            {
                YearTotalReportRequest = yearTotalReportRequest;
                PropertyAccounts = propertyAccounts;
            }

            public YearTotalsReportRequest YearTotalReportRequest { get; }
            public IEnumerable<EnterprisePropertyAccount> PropertyAccounts { get; }
        }
    }
}
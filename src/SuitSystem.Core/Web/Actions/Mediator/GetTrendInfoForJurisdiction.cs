using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.Statistics;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
	[UsedImplicitly]
	public sealed class GetTrendInfoForJurisdiction : RequestHandler<GetTrendInfoForJurisdiction.Request, IList<JurisdictionTrendInfoForYearRange>>
	{
		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public GetTrendInfoForJurisdiction(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[DebuggerStepThrough]
		public sealed class Request : IRequest<IList<JurisdictionTrendInfoForYearRange>>
		{
			public Jurisdiction Jurisdiction { get; }

			public Request(Jurisdiction jurisdiction)
			{
				Jurisdiction = jurisdiction;
			}
		}

		// ReSharper disable once SuggestBaseTypeForParameter
		private IList<JurisdictionTrendInfoForYearRange> Get(Jurisdiction jurisdiction)
		{
			var selectedJurisdictions = new[] { jurisdiction };
			var suitFilingCounties = _mediator.GetAllCounties().ToHashSet();

			var currentDate = _mediator.CurrentDate();
			var dateRanges = GetDateRanges(currentDate);
			var results = new List<JurisdictionTrendInfoForYearRange>();
			var jurisdictionCache = _mediator.GetJurisdictionCache();
			var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
			subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);
			foreach (var (startDate, endDate) in dateRanges)
			{
				var yearRangeResult = new JurisdictionTrendInfoForYearRange
				{
					JurisdictionName = jurisdiction.ContractSortName,
					StartDate = startDate,
					EndDate = endDate
				};

				PopulateSuitsStats(jurisdiction, startDate, endDate, selectedJurisdictions, yearRangeResult, suitFilingCounties, jurisdictionCache, subjurisdictionCache);
				PopulateJudgmentsStats(jurisdiction, startDate, endDate, selectedJurisdictions, yearRangeResult, suitFilingCounties, jurisdictionCache, subjurisdictionCache);
				PopulateSalesStats(jurisdiction, startDate, endDate, selectedJurisdictions, yearRangeResult, suitFilingCounties, jurisdictionCache, subjurisdictionCache);

				results.Add(yearRangeResult);
			}
			return results;
		}

		private void PopulateSalesStats(Jurisdiction jurisdiction, DateTime startDate, DateTime endDate, IEnumerable<Jurisdiction> selectedJurisdictions, JurisdictionTrendInfoForYearRange yearRangeResult, HashSet<County> suitFilingCounties, JurisdictionCache jurisdictionCache, SubjurisdictionCache subjurisdictionCache)
		{
			var statisticRequest = new StatisticRequest
			{
				Jurisdiction = jurisdiction,
				EventDateFrom = startDate,
				EventDateTo = endDate,
				IncludeDetails = false,
				StatisticReportSystemType = StatisticReportSystemType.Suit,
				StatisticReportTypeGranularity = StatisticReportTypeGranularity.SpecificReportTypes,
				StatisticReportGranularityType = StatisticReportGranularityType.JurisdictionStatistics,
				SuitFilingCounties = suitFilingCounties,
				SuitTypes = new List<SuitType> { SuitType.TaxWarrant, SuitType.Suit },
				StatisticReportTypes = new List<StatisticReportType> { StatisticReportType.SuitSales }
			};

			var (saleStatisticResults, _) = _mediator.Send(new GetSaleStatistics.Request(statisticRequest, selectedJurisdictions)).Result;
			var summary = _mediator.Send(new GetSaleStatisticsSummary.Request(saleStatisticResults.ToList(), jurisdictionCache, subjurisdictionCache)).Result.ToList();

			if (summary.Any())
			{
				var model = summary.Single();
				var postedCount = GetValue(model, "Posted");
				var withdrawnCount = GetValue(model, "Withdrawn");
				var soldCount = GetValue(model, "Sold");
				var bidInTrustCount = GetValue(model, "Bid in Trust");

				yearRangeResult.TaxSalesPosted = postedCount;
				yearRangeResult.TaxSalesWithdrawn = withdrawnCount;
				yearRangeResult.TaxSalesSold = soldCount;
				yearRangeResult.TaxSalesBidInTrust = bidInTrustCount;
			}
		}
		private void PopulateJudgmentsStats(Jurisdiction jurisdiction, DateTime startDate, DateTime endDate, Jurisdiction[] selectedJurisdictions, JurisdictionTrendInfoForYearRange yearRangeResult, HashSet<County> suitFilingCounties, JurisdictionCache jurisdictionCache, SubjurisdictionCache subjurisdictionCache)
		{
			var statisticRequest = new StatisticRequest
			{
				Jurisdiction = jurisdiction,
				EventDateFrom = startDate,
				EventDateTo = endDate,
				IncludeDetails = false,
				StatisticReportSystemType = StatisticReportSystemType.Suit,
				StatisticReportTypeGranularity = StatisticReportTypeGranularity.SpecificReportTypes,
				StatisticReportGranularityType = StatisticReportGranularityType.JurisdictionStatistics,
				SuitFilingCounties = suitFilingCounties,
				SuitTypes = new List<SuitType> { SuitType.Suit }, // Don’t include judgments for tax warrant case type
				SuitStatusTypes = new List<SuitCaseEventType> { SuitCaseEventType.JudgmentTaken },
				StatisticReportTypes = new List<StatisticReportType> { StatisticReportType.SuitStatus }
			};

			jurisdictionCache.Add(jurisdiction);
			subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

			var suitSummaryResults = _mediator.Send(new GetSuitStatisticDtos.Request(statisticRequest, StatisticReportSystemGranularityType.SuitSummary, selectedJurisdictions, jurisdictionCache, subjurisdictionCache)).Result.ToList();
			var summary = _mediator.Send(new GetSuitStatisticsSummary.Request(statisticRequest, suitSummaryResults, jurisdictionCache, subjurisdictionCache)).Result.ToList();

			if (summary.Any())
			{
				var model = summary.Single();
				var itemsCount = GetValue(model, "Items");
				var propertiesCount = GetValue(model, "Properties");

				yearRangeResult.JudgmentsItems = itemsCount;
				yearRangeResult.JudgmentsProperties = propertiesCount;
			}
		}
		private void PopulateSuitsStats(Jurisdiction jurisdiction, DateTime startDate, DateTime endDate, Jurisdiction[] selectedJurisdictions, JurisdictionTrendInfoForYearRange yearRangeResult, HashSet<County> suitFilingCounties, JurisdictionCache jurisdictionCache, SubjurisdictionCache subjurisdictionCache)
		{
			var statisticRequest = new StatisticRequest
			{
				Jurisdiction = jurisdiction,
				EventDateFrom = startDate,
				EventDateTo = endDate,
				IncludeDetails = false,
				StatisticReportSystemType = StatisticReportSystemType.Suit,
				StatisticReportTypeGranularity = StatisticReportTypeGranularity.SpecificReportTypes,
				StatisticReportGranularityType = StatisticReportGranularityType.JurisdictionStatistics,
				SuitFilingCounties = suitFilingCounties,
				SuitTypes = new List<SuitType> { SuitType.TaxWarrant, SuitType.Suit },
				SuitStatusTypes = new List<SuitCaseEventType> { SuitCaseEventType.SuitFiled },
				StatisticReportTypes = new List<StatisticReportType> { StatisticReportType.SuitStatus }
			};

			jurisdictionCache.Add(jurisdiction);
			subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

			var suitSummaryResults = _mediator.Send(new GetSuitStatisticDtos.Request(statisticRequest, StatisticReportSystemGranularityType.SuitSummary, selectedJurisdictions, jurisdictionCache, subjurisdictionCache)).Result.ToList();
			var summary = _mediator.Send(new GetSuitStatisticsSummary.Request(statisticRequest, suitSummaryResults, jurisdictionCache, subjurisdictionCache)).Result.ToList();

			if (summary.Any())
			{
				var model = summary.Single();
				var itemsCount = GetValue(model, "Items");
				var propertiesCount = GetValue(model, "Properties");

				yearRangeResult.SuitsAndWarrantsItems = itemsCount;
				yearRangeResult.SuitsAndWarrantsProperties = propertiesCount;
			}
		}

		private static int GetValue(StatisticResultsModel stats, string key)
		{
			var index = stats.Keys.IndexOf(key);
			var value = stats.Values[0][index];
			return int.Parse(value);
		}

		public static List<Tuple<DateTime, DateTime>> GetDateRanges(DateTime currentDate)
		{
			var reportEndDate = new DateTime(currentDate.Year, currentDate.Month, 1).AddDays(-1);  // last day of previous month
			var ranges = new List<Tuple<DateTime, DateTime>>
			{
				new Tuple<DateTime, DateTime>(
					new DateTime(reportEndDate.Month >= 7 ? reportEndDate.Year : reportEndDate.Year - 1, 7, 1),
					reportEndDate)
			};

			for (var i = 0; i < 3; i++)
			{
				var prevRange = ranges.Last();
				var rangeStart = new DateTime(prevRange.Item1.Year - 1, 7, 1);
				var rangeEnd = new DateTime(prevRange.Item1.Year, 6, 30);
				ranges.Add(new Tuple<DateTime, DateTime>(rangeStart, rangeEnd));
			}

			ranges = ranges.OrderBy(x => x.Item1).ToList();
			return ranges;
		}

		protected override IList<JurisdictionTrendInfoForYearRange> Handle(Request request)
		{
			return Get(request.Jurisdiction);
		}
	}
}
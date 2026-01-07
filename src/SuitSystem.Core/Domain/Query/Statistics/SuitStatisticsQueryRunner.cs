using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public interface ISuitStatisticsQueryRunner
	{
		IEnumerable<StatisticDto> GetStatistics(StatisticRequest statisticRequest,
		                                        StatisticReportSystemGranularityType systemGranularityType,
		                                        StatisticSelectClauseType statisticSelectClauseType,
		                                        StatisticPreAggregationFilterType statisticPreAggregationFilterType,
		                                        StatisticAggregationType statisticAggregationType,
		                                        StatisticPostAggregationFilterType statisticPostAggregationFilterType);
	}

	[UsedImplicitly]
	public class SuitStatisticsQueryRunner : ISuitStatisticsQueryRunner
	{
		private readonly IRepository _repository;
		private readonly ISuitStatisticSelectClauseBuilder[] _suitStatisticSelectClauseBuilders;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SuitStatisticsQueryRunner(
			IRepository repository,
			IMediator mediator,
			IEnumerable<ISuitStatisticSelectClauseBuilder> suitStatisticSelectClauseBuilders)
		{
			_repository = repository;
			_suitStatisticSelectClauseBuilders = suitStatisticSelectClauseBuilders.ToArray();
			_mediator = mediator;
		}

		public IEnumerable<StatisticDto> GetStatistics(StatisticRequest statisticRequest,
		                                               StatisticReportSystemGranularityType systemGranularityType,
		                                               StatisticSelectClauseType statisticSelectClauseType,
		                                               StatisticPreAggregationFilterType statisticPreAggregationFilterType,
		                                               StatisticAggregationType statisticAggregationType,
		                                               StatisticPostAggregationFilterType statisticPostAggregationFilterType)
		{
			var whereClause = _mediator.Send(new BuildSuitStatisticWhereClause.Request(statisticRequest, QueryProcessorType.NHibernate)).Result;
			var selectClause = _suitStatisticSelectClauseBuilders.Single(x => x.Matches(statisticSelectClauseType)).BuildQuery(whereClause);
			var statistics = _repository.GetAll<Statistic, StatisticDto>(selectClause);
			var statisticsInFilingCounty = statistics.Where(x => statisticRequest.SuitFilingCounties.Contains(x.SuitFilingCounty));
			var preFiltered = statisticPreAggregationFilterType.StatisticPreAggregationFilter.Filter(statisticsInFilingCounty, systemGranularityType == StatisticReportSystemGranularityType.SuitSummary);
			var aggregated = statisticAggregationType.StatisticAggregator.Aggregate(preFiltered, systemGranularityType == StatisticReportSystemGranularityType.SuitSummary);
			var postFiltered = statisticPostAggregationFilterType.StatisticPostAggregationFilter.Filter(aggregated);
			return postFiltered;
		}
	}
}
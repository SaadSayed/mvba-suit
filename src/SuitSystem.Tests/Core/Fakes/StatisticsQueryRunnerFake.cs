using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Tests.Core.Fakes
{
	[UsedImplicitly]
	public class SuitStatisticsQueryRunnerFake : ISuitStatisticsQueryRunner
	{
		private readonly IRepository _repository;
		private readonly ISuitStatisticSelectClauseBuilder[] _suitStatisticSelectClauseBuilders;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SuitStatisticsQueryRunnerFake(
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
			var whereClause = _mediator.Send(new BuildSuitStatisticWhereClause.Request(statisticRequest, QueryProcessorType.Linq)).Result;
			var statistics = _repository.GetAll(new GenericDomainQuery<Statistic>(whereClause)).ToList();
			var statisticDtos = _suitStatisticSelectClauseBuilders.First(x => x.Matches(statisticSelectClauseType)).GroupOrderAndConvertTo(statistics).ToList();
			var preFiltered = statisticPreAggregationFilterType.StatisticPreAggregationFilter.Filter(statisticDtos, systemGranularityType == StatisticReportSystemGranularityType.SuitSummary).ToList();
			var aggregated = statisticAggregationType.StatisticAggregator.Aggregate(preFiltered, systemGranularityType == StatisticReportSystemGranularityType.SuitSummary).ToList();
			var postFiltered = statisticPostAggregationFilterType.StatisticPostAggregationFilter.Filter(aggregated).ToList();
			return postFiltered;
		}
	}
}
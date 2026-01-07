using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Domain.Query.Statistics
{
    [UsedImplicitly]
    public sealed class RunBankruptcyStatisticsQuery : RequestHandler<RunBankruptcyStatisticsQuery.Request, IEnumerable<StatisticDto>>
    {
        private readonly IBankruptcyStatisticSelectClauseBuilder[] _bankruptcyStatisticSelectClauseBuilders;
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public RunBankruptcyStatisticsQuery(
            IRepository repository,
            IMediator mediator,
            IEnumerable<IBankruptcyStatisticSelectClauseBuilder> bankruptcyStatisticSelectClauseBuilders)
        {
            _repository = repository;
            _bankruptcyStatisticSelectClauseBuilders = bankruptcyStatisticSelectClauseBuilders.ToArray();
            _mediator = mediator;
        }

        private IEnumerable<StatisticDto> GetStatistics(StatisticRequest statisticRequest,
            StatisticReportSystemGranularityType systemGranularityType,
            StatisticSelectClauseType statisticSelectClauseType,
            StatisticPreAggregationFilterType statisticPreAggregationFilterType,
            StatisticAggregationType statisticAggregationType,
            StatisticPostAggregationFilterType statisticPostAggregationFilterType)
        {
            var whereClause = _mediator.Send(new BuildBankruptcyStatisticWhereClause.Request(statisticRequest, QueryProcessorType.NHibernate)).Result;
            var selectClause = _bankruptcyStatisticSelectClauseBuilders.First(x => x.Matches(statisticSelectClauseType)).BuildQuery(whereClause);
            var statistics = _repository.GetAll<BankruptcyStatistic, StatisticDto>(selectClause);

            var preFiltered = statisticPreAggregationFilterType.StatisticPreAggregationFilter.Filter(statistics, systemGranularityType == StatisticReportSystemGranularityType.BankruptcySummary);
            var aggregated = statisticAggregationType.StatisticAggregator.Aggregate(preFiltered, systemGranularityType == StatisticReportSystemGranularityType.BankruptcySummary);
            var postFiltered = statisticPostAggregationFilterType.StatisticPostAggregationFilter.Filter(aggregated);
            return postFiltered;
        }

        protected override IEnumerable<StatisticDto> Handle(Request request)
        {
            return GetStatistics(request.StatisticRequest, request.SystemGranularityType, request.StatisticSelectClauseType, request.StatisticPreAggregationFilterType, request.StatisticAggregationType, request.StatisticPostAggregationFilterType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<StatisticDto>>
        {
            public Request(StatisticRequest statisticRequest,
                StatisticReportSystemGranularityType systemGranularityType,
                StatisticSelectClauseType statisticSelectClauseType,
                StatisticPreAggregationFilterType statisticPreAggregationFilterType,
                StatisticAggregationType statisticAggregationType,
                StatisticPostAggregationFilterType statisticPostAggregationFilterType)
            {
                StatisticRequest = statisticRequest;
                SystemGranularityType = systemGranularityType;
                StatisticSelectClauseType = statisticSelectClauseType;
                StatisticPreAggregationFilterType = statisticPreAggregationFilterType;
                StatisticAggregationType = statisticAggregationType;
                StatisticPostAggregationFilterType = statisticPostAggregationFilterType;
            }

            public StatisticRequest StatisticRequest { get; }
            public StatisticReportSystemGranularityType SystemGranularityType { get; }
            public StatisticSelectClauseType StatisticSelectClauseType { get; }
            public StatisticPreAggregationFilterType StatisticPreAggregationFilterType { get; }
            public StatisticAggregationType StatisticAggregationType { get; }
            public StatisticPostAggregationFilterType StatisticPostAggregationFilterType { get; }
        }
    }
}
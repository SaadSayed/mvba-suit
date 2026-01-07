using System.Collections.Generic;
using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Domain.Query.Statistics
{
    [UsedImplicitly]
    public sealed class GetSuitStatisticsBySubjurisdiction : RequestHandler<GetSuitStatisticsBySubjurisdiction.Request, IEnumerable<StatisticDto>>
    {
        private readonly ISuitStatisticsQueryRunner _suitStatisticsQueryRunner;

        [DebuggerStepThrough]
        public GetSuitStatisticsBySubjurisdiction(
            ISuitStatisticsQueryRunner suitStatisticsQueryRunner)
        {
            _suitStatisticsQueryRunner = suitStatisticsQueryRunner;
        }

        private IEnumerable<StatisticDto> Get(StatisticRequest statisticRequest, StatisticReportSystemGranularityType systemGranularityType)
        {
            var statistics = _suitStatisticsQueryRunner.GetStatistics(statisticRequest,
                systemGranularityType,
                StatisticSelectClauseType.SuitsBySubjurisdiction,
                StatisticPreAggregationFilterType.RollUpDefendantsAndPropertiesPerCasePerDate,
                systemGranularityType.StatisticAggregationType,
                StatisticPostAggregationFilterType.GetFor(statisticRequest.IncludeHistory));

            return statistics;
        }

        protected override IEnumerable<StatisticDto> Handle(Request request)
        {
            return Get(request.StatisticRequest, request.SystemGranularityType);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<StatisticDto>>
        {
            public Request([NotNull] StatisticRequest statisticRequest, StatisticReportSystemGranularityType systemGranularityType)
            {
                StatisticRequest = statisticRequest;
                SystemGranularityType = systemGranularityType;
            }

            public StatisticRequest StatisticRequest { get; }
            public StatisticReportSystemGranularityType SystemGranularityType { get; }
        }
    }
}
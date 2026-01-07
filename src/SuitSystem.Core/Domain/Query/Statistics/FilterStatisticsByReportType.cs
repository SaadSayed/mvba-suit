using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Domain.Query.Statistics
{
    [UsedImplicitly]
    public sealed class FilterStatisticsByReportType : RequestHandler<FilterStatisticsByReportType.Request, IEnumerable<StatisticDto>>
    {
        // ReSharper disable once SuggestBaseTypeForParameter
        private static IEnumerable<StatisticDto> Filter(IEnumerable<StatisticDto> items, IReadOnlyList<StatisticReportType> statisticReportTypes, StatisticReportSystemType statisticReportSystemType)
        {
            var writing = false;
            foreach (var statistic in items)
            {
                if (statistic.IsHeading)
                {
                    writing = statisticReportTypes.Any(x =>
                    {
                        var matchKey = statisticReportSystemType.Key + "-" + statistic.Section.Key;
                        return x.Key == matchKey;
                    });
                }

                if (!writing)
                {
                    continue;
                }

                yield return statistic;
            }
        }

        protected override IEnumerable<StatisticDto> Handle(Request request)
        {
            return Filter(request.Items, request.StatisticReportTypes, request.StatisticReportSystemType);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<StatisticDto>>
        {
            public Request(IEnumerable<StatisticDto> items, IReadOnlyList<StatisticReportType> statisticReportTypes, StatisticReportSystemType statisticReportSystemType)
            {
                Items = items;
                StatisticReportTypes = statisticReportTypes;
                StatisticReportSystemType = statisticReportSystemType;
            }

            public IEnumerable<StatisticDto> Items { get; }
            public IReadOnlyList<StatisticReportType> StatisticReportTypes { get; }
            public StatisticReportSystemType StatisticReportSystemType { get; }
        }
    }
}
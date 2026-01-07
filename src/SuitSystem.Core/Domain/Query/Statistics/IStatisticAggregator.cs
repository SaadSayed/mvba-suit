using System.Collections.Generic;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public interface IStatisticAggregator
	{
		IEnumerable<StatisticDto> Aggregate(IEnumerable<StatisticDto> source, bool forSummaryStatistics);
	}
}
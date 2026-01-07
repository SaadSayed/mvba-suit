using MvbaCore;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public class StatisticPostAggregationFilterType : NamedConstant<StatisticPostAggregationFilterType>
	{
		// ReSharper disable once MemberCanBePrivate.Global
		public static readonly StatisticPostAggregationFilterType MostRecentOfEachDocumentForEachCase = new StatisticPostAggregationFilterType("latestForEachCase", new LatestDocumentPerCaseStatisticPostAggregationFilter());
		[DefaultKey]
		// ReSharper disable once MemberCanBePrivate.Global
		public static readonly StatisticPostAggregationFilterType None = new StatisticPostAggregationFilterType("none", new DoNothingStatisticPostAggregationFilter());

		private StatisticPostAggregationFilterType(string key, IStatisticPostAggregationFilter statisticPostAggregationFilter)
		{
			StatisticPostAggregationFilter = statisticPostAggregationFilter;
			Add(key, this);
		}

		public IStatisticPostAggregationFilter StatisticPostAggregationFilter { get; }

		public static StatisticPostAggregationFilterType GetFor(bool includeHistory)
		{
			return includeHistory ? None : MostRecentOfEachDocumentForEachCase;
		}
	}
}
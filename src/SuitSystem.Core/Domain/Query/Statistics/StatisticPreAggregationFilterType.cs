using MvbaCore;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public class StatisticPreAggregationFilterType : NamedConstant<StatisticPreAggregationFilterType>
	{
		[DefaultKey]
		// ReSharper disable once MemberCanBePrivate.Global
		public static readonly StatisticPreAggregationFilterType None = new StatisticPreAggregationFilterType("none", new DoNothingStatisticPreAggregationFilter());
		public static readonly StatisticPreAggregationFilterType RollUpDefendantsAndPropertiesPerCase = new StatisticPreAggregationFilterType("latestForEachCase", new RollUpDefendantsAndPropertiesPerCase());
		public static readonly StatisticPreAggregationFilterType RollUpDefendantsAndPropertiesPerCasePerDate = new StatisticPreAggregationFilterType("latestForEachCaseByDate", new RollUpDefendantsAndPropertiesPerCasePerDate());

		private StatisticPreAggregationFilterType(string key, IStatisticPreAggregationFilter statisticPreAggregationFilter)
		{
			StatisticPreAggregationFilter = statisticPreAggregationFilter;
			Add(key, this);
		}

		public IStatisticPreAggregationFilter StatisticPreAggregationFilter { get; }

		public static StatisticPreAggregationFilterType GetFor(bool includeHistory)
		{
			return includeHistory ? None : RollUpDefendantsAndPropertiesPerCasePerDate;
		}
	}
}
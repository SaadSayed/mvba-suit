using MvbaCore;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public class StatisticAggregationType : NamedConstant<StatisticAggregationType>
	{
		public static readonly StatisticAggregationType BankruptcySumStatistics = new StatisticAggregationType("bankruptcySumStatistics", new BankruptcyStatisticsAggregator());
		[DefaultKey]
		public static readonly StatisticAggregationType None = new StatisticAggregationType("none", new DoNothingAggregator());
		public static readonly StatisticAggregationType SuitSumStatistics = new StatisticAggregationType("suitSumStatistics", new SuitStatisticsAggregator());

		private StatisticAggregationType(string key, IStatisticAggregator statisticAggregator)
		{
			StatisticAggregator = statisticAggregator;
			Add(key, this);
		}

		public IStatisticAggregator StatisticAggregator { get; }
	}
}
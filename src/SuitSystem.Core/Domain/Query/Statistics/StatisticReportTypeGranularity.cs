using MvbaCore;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public class StatisticReportTypeGranularity : NamedConstant<StatisticReportTypeGranularity>
	{
		[DefaultKey]
		public static readonly StatisticReportTypeGranularity AllReportTypes = new StatisticReportTypeGranularity("all", "All Statistic Types", true);
		public static readonly StatisticReportTypeGranularity SpecificReportTypes = new StatisticReportTypeGranularity("specific", "Specific Statistic Type", false);

		private StatisticReportTypeGranularity(string key, string description, bool isAllReportTypes)
		{
			Description = description;
			IsAllReportTypes = isAllReportTypes;
			Add(key, this);
		}

		public bool IsAllReportTypes { get; }

		public string Description { get; }
	}
}
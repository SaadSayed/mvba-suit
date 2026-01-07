using MvbaCore;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public class StatisticReportSystemType : NamedConstant<StatisticReportSystemType>
	{
		public static readonly StatisticReportSystemType Bankruptcy = new StatisticReportSystemType("bankruptcies", "Bankruptcies", StatisticReportSystemGranularityType.SuitSummary, StatisticReportSystemGranularityType.SuitDetails);
		[DefaultKey]
		public static readonly StatisticReportSystemType Suit = new StatisticReportSystemType("suits", "Suits", StatisticReportSystemGranularityType.BankruptcySummary, StatisticReportSystemGranularityType.BankruptcyStatusDetails);
		public static readonly StatisticReportSystemType MassMail = new StatisticReportSystemType("massmail", "Mass Mail", StatisticReportSystemGranularityType.MassMailSummary, StatisticReportSystemGranularityType.MassMailDetails);

		private StatisticReportSystemType(string key, string description, StatisticReportSystemGranularityType summaryType, StatisticReportSystemGranularityType detailType)
		{
			Description = description;
			SummaryType = summaryType;
			DetailType = detailType;
			Add(key, this);
		}

		public string Description { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public StatisticReportSystemGranularityType DetailType { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public StatisticReportSystemGranularityType SummaryType { get; }
	}
}
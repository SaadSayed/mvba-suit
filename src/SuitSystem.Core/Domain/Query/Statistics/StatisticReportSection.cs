using MvbaCore;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public class StatisticReportSection : NamedConstant<StatisticReportSection>
	{
		public static readonly StatisticReportSection Documents = new StatisticReportSection("documents", "Document", "Suit Documents", "Items", "Defendants", 1);
		public static readonly StatisticReportSection Letters = new StatisticReportSection("letters", "", "Letters", "Suits", "Letters", 2);
		public static readonly StatisticReportSection None = new StatisticReportSection("none", "", "", "Item", "Defendants", 10);
		public static readonly StatisticReportSection Status = new StatisticReportSection("status", "Status", "Status", "Items", "Defendants", 0);

		private StatisticReportSection(string key, string description, string suitStatisticColumnLabel, string suitItemColumnLabel, string suitDefendantColumnLabel, int reportSectionId)
		{
			ReportSectionId = reportSectionId;
			SuitStatisticColumnLabel = suitStatisticColumnLabel;
			SuitItemColumnLabel = suitItemColumnLabel;
			SuitDefendantColumnLabel = suitDefendantColumnLabel;
			Description = description;
			Add(key, this);
		}

		public string Description { get; }
		public int ReportSectionId { get; }
		public string SuitDefendantColumnLabel { get; }
		public string SuitItemColumnLabel { get; }
		public string SuitStatisticColumnLabel { get; }
	}
}
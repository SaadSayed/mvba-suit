using MvbaCore;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public class StatisticReportType : NamedConstant<StatisticReportType>
	{
		public static readonly StatisticReportType BankruptcyDocuments = new StatisticReportType("documents", "Bankruptcy Documents", 120, StatisticReportSystemType.Bankruptcy, StatisticReportSection.Documents);
		public static readonly StatisticReportType BankruptcyStatus = new StatisticReportType("status", "Bankruptcy Status", 110, StatisticReportSystemType.Bankruptcy, StatisticReportSection.Status);
		public static readonly StatisticReportType SuitDocuments = new StatisticReportType("documents", "Suit Documents", 20, StatisticReportSystemType.Suit, StatisticReportSection.Documents);
		public static readonly StatisticReportType SuitLetters = new StatisticReportType("letters", "Suit Letters", 30, StatisticReportSystemType.Suit, StatisticReportSection.Letters);
		public static readonly StatisticReportType SuitResales = new StatisticReportType("resales", "Suit Resales", 50, StatisticReportSystemType.Suit, StatisticReportSection.None);
		public static readonly StatisticReportType SuitSales = new StatisticReportType("sales", "Suit Sales", 40, StatisticReportSystemType.Suit, StatisticReportSection.None);
		public static readonly StatisticReportType SuitStatus = new StatisticReportType("status", "Suit Status", 10, StatisticReportSystemType.Suit, StatisticReportSection.Status);

		private StatisticReportType(string partialKey, string description, int displayOrderNumber, StatisticReportSystemType systemType, StatisticReportSection reportSection)
		{
			Description = description;
			DisplayOrderNumber = displayOrderNumber;
			SystemType = systemType;
			ReportSection = reportSection;
			Add(systemType.Key + "-" + partialKey, this);
		}

		public string Description { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int DisplayOrderNumber { get; }
		public StatisticReportSystemType SystemType { get; }
		public StatisticReportSection ReportSection { get; }
	}
}
using System;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class TotalDelinquentCollectionStatisticModelForTemplates : ITeaReportEntry
	{
        public int AdjBeginningBalance => BeginningDelinquentBalance + NetAdjustments;
		public int BeginningDelinquentBalance { get; set; }
		public string CollectionPeriod { get; set; }
		public decimal CumulativePercentCollected => AdjBeginningBalance == 0 ? 100 : Math.Round(100m * TotalCollections / AdjBeginningBalance, 2, MidpointRounding.AwayFromZero);
		public int DebtServiceCollections { get; set; }
		public DateTime FiscalYearEnding { get; set; }
		public int MaintenanceCollections { get; set; }
		public int NetAdjustments { get; set; }
		public int TotalCollections => MaintenanceCollections + DebtServiceCollections;
		public bool IsValid { get; set; } = true;
    }
}
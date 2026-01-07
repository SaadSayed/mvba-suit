using System;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class LevyCollectedStatisticModelForTemplates : ITeaReportEntry
	{
        public int AdjOriginalLevy => OriginalLevy + NetAdjustments;
		public decimal CollectionPercentage => AdjOriginalLevy == 0 ? 100 : Math.Round(100m * TotalCollectionsCurrentAndDelinquent / AdjOriginalLevy, 2, MidpointRounding.AwayFromZero);
		public string Date { get; set; }
		public int DebtServiceCollectionsCurrentAndDelinquent { get; set; }
		public int MaintenanceCollectionsCurrentAndDelinquent { get; set; }
		public int NetAdjustments { get; set; }
		public int OriginalLevy { get; set; }
		public int TotalCollectionsCurrentAndDelinquent => MaintenanceCollectionsCurrentAndDelinquent + DebtServiceCollectionsCurrentAndDelinquent;
		public int Year { get; set; }
		public bool IsValid { get; set; } = true;
    }
}
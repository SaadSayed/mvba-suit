using System;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class TeaLevyCollectionStatistic
	{
		public string County { get; set; }
		public decimal CurrentAdjustedLevy { get; set; }
		public string FiscalYearEndingDate { get; set; }
		public string Name { get; set; }
		public decimal PercentCollected { get; set; }
		public decimal TotalDelinquentCollection { get; set; }
	}
}
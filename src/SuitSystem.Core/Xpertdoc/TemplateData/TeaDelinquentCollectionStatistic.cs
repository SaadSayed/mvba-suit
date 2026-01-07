using System;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class TeaDelinquentCollectionStatistic
	{
		public decimal BeginningDelinquentBalance { get; set; }
		public string County { get; set; }
		public string Name { get; set; }
		public decimal PercentCollected { get; set; }
		public decimal TotalDelinquentCollection { get; set; }
		public int AdjustedDelinquentBeginningBalance { get; set; }
		public string FiscalYearEnding { get; set; }
	}
}
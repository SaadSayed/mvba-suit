using System;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class YearTotal
	{
		public TaxStatistics Cancelled { get; set; }
		public TaxStatistics Outstanding { get; set; }
		public TaxStatistics OutstandingMineral { get; set; }
		public TaxStatistics OutstandingPersonal { get; set; }
		public TaxStatistics OutstandingReal { get; set; }
		public TaxStatistics Paid { get; set; }
		public Percentages Percentages { get; set; }
		public string TaxYear { get; set; }
		public TaxStatistics TotalTaxStatistics { get; set; }
	}
}
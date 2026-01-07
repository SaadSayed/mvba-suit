using System;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class Percentages
	{
		public decimal BaseTaxPaidOrCancelledPercentage { get; set; }
		public decimal ItemsPaidOrCancelledPercentage { get; set; }
		public decimal TotalBaseTaxOutstandingPercentage { get; set; }
	}
}
using System;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class TaxStatistics
	{
		public decimal BaseTax { get; set; }
		public int ItemCount { get; set; }
		public int PropertyCount { get; set; }
	}
}
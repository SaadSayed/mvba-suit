using System.Collections.Generic;

using Newtonsoft.Json;

namespace SuitSystem.Core.Service.BTotalsReport
{
	public class BreakDownTotal
	{
		public decimal BaseTax { get; set; }
		public string BreakdownTypeName { get; set; }
		public bool IsTotal { get; set; }
		public int ItemCount { get; set; }
		public int Priority { get; set; }
		[JsonIgnore]
		public List<string> EnterprisePropertyAccountIds { get; set; }
		public int PropertyCount { get; set; }
		[JsonIgnore]
		public List<GenerateBTotalsReport.TaxRecordIdentifier> TaxRecordIds { get; set; }
		public int TaxYear { get; set; }
		public string PropertyTypeKey { get; set; }
	}
}
using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class ClaimantsModelForTemplates
	{
		public string ClaimAmount { get; set; }
		public bool HasMultipleTaxYears { get; set; }
		public List<string> Names { get; set; }
		public List<string> PropertyAccountNumbers { get; set; }
		public string PropertyTypes { get; set; }
		public string TaxYears { get; set; }
	}
}
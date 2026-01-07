using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class SubstantialListOwner
	{
		public string Name { get; set; }
		public string Address { get; set; }
		public decimal BaseTax { get; set; }
		public decimal TotalDue { get; set; }
		public int FilteredPropertyAccountCount { get; set; }
		public List<SubstantialListAccount> PropertyAccounts { get; set; }
		public int UnmatchedPropertyAccountCountForCriteria { get; set; }
	}
}
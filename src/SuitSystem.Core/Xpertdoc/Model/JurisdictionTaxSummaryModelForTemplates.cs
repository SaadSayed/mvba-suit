using System;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class JurisdictionTaxSummaryModelForTemplates
	{
		public string MailingAddress { get; set; }
		public string Name { get; set; }
		public decimal TotalAmountDue { get; set; }
	}
	[Serializable]
	public class CoPlaintiffTaxSummaryModelForTemplates
	{
		public string MailingAddress { get; set; }
		public string Name { get; set; }
		public decimal TotalAmountDue { get; set; }
	}
}
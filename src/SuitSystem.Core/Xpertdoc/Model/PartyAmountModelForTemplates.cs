using System;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class PartyAmountModelForTemplates
	{
		public NameAddressModelForTemplates Address { get; set; }
		public string Balance { get; set; }
		public string Contact { get; set; }
		public string ContactTitle { get; set; }
		public string Name { get; set; }
		public string TaxAmount { get; set; }
		public string TaxAmountNext { get; set; }
		public string TaxAmountThirdMonth { get; set; }
		public string TaxAmountFourthMonth { get; set; }
		public string TaxYearsDue { get; set; }
	}
}
using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class ClaimantModelForTemplates
	{
		public List<string> AccountNumbers { get; set; }
		public TaxYearSubTotalModelForTemplates BankruptcyTaxClaimSubTotals { get; set; }
		public List<BankruptcyTaxClaimModelForTemplates> BankruptcyTaxClaims { get; set; }
		public string ClaimAmount { get; set; }
		public ContactDetails ContactDetails { get; set; }
		public bool HasBankruptcyTaxClaims { get; set; }
		public bool IncludesInterestAndOtherCharges { get; set; }
		public string Name { get; set; }
		public string SuitNameAndCollectingFor { get; set; }
		public string TaxYears { get; set; }
	}
}
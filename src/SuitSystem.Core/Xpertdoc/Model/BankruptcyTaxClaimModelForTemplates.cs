using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class BankruptcyTaxClaimModelForTemplates : IEquatable<BankruptcyTaxClaimModelForTemplates>
	{
		public string AccountNumber { get; set; }
		public string AccountType { get; set; }
		public string AssessedName { get; set; }
		public bool HasEstimatedTaxes { get; set; }
		public bool HasSitusAddress => !string.IsNullOrEmpty(SitusAddress);
		public string JurisdictionCode { get; set; }
		public string LegalDescription { get; set; }
		public string SitusAddress { get; set; }
		public TaxYearSubTotalModelForTemplates SubTotal { get; set; }
		public IList<TaxYearSubTotalModelForTemplates> TaxYearSubTotals { get; set; }

		public bool Equals(BankruptcyTaxClaimModelForTemplates other)
		{
			if (other is null)
			{
				return false;
			}

			if (ReferenceEquals(this, other))
			{
				return true;
			}

			return AccountNumber == other.AccountNumber &&
				JurisdictionCode == other.JurisdictionCode;
		}
	}
}
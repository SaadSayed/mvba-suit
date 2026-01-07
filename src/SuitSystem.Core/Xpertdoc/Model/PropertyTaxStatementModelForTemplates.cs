using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class PropertyTaxStatementModelForTemplates : IEquatable<PropertyTaxStatementModelForTemplates>
	{
        public string AccountNumber { get; set; }
		public string AccountType { get; set; }
		public bool AddPageBreak { get; set; } = true;
        public string AssessedName { get; set; }
		public bool CollectsTitleResearchFee { get; set; }
		public bool CreateTaxSchedule { get; set; }
		public IList<string> DefendantNames { get; set; }
		public IList<DefendantModelForTemplates> Defendants { get; set; } = new List<DefendantModelForTemplates>();
        public bool HasMarketValue { get; set; }
		public bool IsTaxWarrantType { get; set; }
		public string JurisdictionCode { get; set; }
		public string LegalDescription { get; set; }
		public string SubjectPremises { get; set; }
		public decimal MarketValue { get; set; }
		public string Ownership { get; set; }
		public IList<string> Plaintiffs { get; } = new List<string>();
        public TaxYearSubTotalModelForTemplates SubTotal { get; set; }
		public IList<TaxYearSubTotalModelForTemplates> SubjurisdictionSubTotals { get; set; }
		public IList<TaxYearSubTotalModelForTemplates> TaxYearSubTotals { get; set; }
		public List<int> TaxYearsDue { get; set; }
		public decimal TitleResearchFee { get; set; }

		public bool Equals(PropertyTaxStatementModelForTemplates other)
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
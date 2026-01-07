using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class TaxOfficeModelForTemplates : IEquatable<TaxOfficeModelForTemplates>
	{
        public bool AddPageBreak { get; set; } = true;
        public bool CollectsTitleResearchFee { get; set; }
		public string CountyName { get; set; }
		public bool HasPropertyLienholders { get; set; }
		public bool HasPropertyOwners { get; set; }
		public bool HasPurchasers { get; set; }
		public string PlaintiffNamesList { get; set; }
		public string PartyTypeList { get; set; }
		public IList<string> Plaintiffs { get; } = new List<string>();
        public List<string> PlaintiffsCollectingForSubjurisdictionNames { get; } = new List<string>();
        public IList<string> PlaintiffsWithCollectingFor { get; } = new List<string>();
        public IList<string> PropertyAccountDescriptions { get; } = new List<string>();
        public IList<string> PropertyAccountNumbers { get; set; } = new List<string>();
        public string PropertyAccountNumbersList { get; set; }
		public IList<DefendantModelForTemplates> PropertyLienholders { get; set; } = new List<DefendantModelForTemplates>();
        public IList<string> PropertyLienholdersDescriptionsWithCapacity { get; set; } = new List<string>();
        public IList<string> PropertyLienholdersNames { get; set; } = new List<string>();
        public IList<DefendantModelForTemplates> PropertyOwners { get; set; } = new List<DefendantModelForTemplates>();
        public IList<string> PropertyOwnersDescriptionsWithCapacity { get; set; } = new List<string>();
        public IList<string> PropertyOwnersNames { get; set; } = new List<string>();
        public IList<PropertyTaxStatementModelForTemplates> PropertyTaxStatements { get; set; } = new List<PropertyTaxStatementModelForTemplates>();
        public IList<DefendantModelForTemplates> Purchasers { get; set; } = new List<DefendantModelForTemplates>();
        public IList<string> PurchasersDescriptionsWithCapacity { get; set; } = new List<string>();
        public IList<string> PurchasersNames { get; set; } = new List<string>();
        public string TaxCalcMonthYear { get; set; }
		public string TaxCalcNextMonthYear { get; set; }
		public string TaxCalcThirdMonthYear { get; set; }
		public string TaxCalcFourthMonthYear { get; set; }
		public bool TaxCollectorIsMale { get; set; }
		public string TaxCollectorName { get; set; }
		public string TaxCollectorTitle { get; set; }
		public string TaxOfficeAddress { get; set; }
		public List<int> TaxYearsDue { get; set; } = new List<int>();
        public decimal TitleResearchFee { get; set; }
		public decimal TotalTaxDue { get; set; } // grand total due for all props for this tax office
		public decimal TotalTaxDueNextMonth { get; set; } // grand total due next month for all props for this tax office
		public decimal TotalTaxDueThirdMonth { get; set; }
		public decimal TotalTaxDueFourthMonth { get; set; }
// grand total due third month for all props for this tax office

		public bool Equals(TaxOfficeModelForTemplates other)
		{
			if (other is null)
			{
				return false;
			}

			if (ReferenceEquals(this, other))
			{
				return true;
			}

			return CountyName == other.CountyName &&
				TaxCollectorName == other.TaxCollectorName;
		}
	}
}
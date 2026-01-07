using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class TractModelForTemplates
	{
        public string AccountNumber { get; set; }
		public bool AllIntervenorsHaveTaxesDue { get; set; }

		public string AssessedName { get; set; }
		public string CauseNumber { get; set; }
		public IList<PlaintiffTaxRecordSummaryModelForTemplates> CoPlaintiffAmountSummaries { get; } = new List<PlaintiffTaxRecordSummaryModelForTemplates>();
        public string DeedReference { get; set; }
		public string DefendantStyling { get; set; }

		public string Description { get; set; }
		public bool DisplayCoPlaintiffAmounts { get; set; }
		public bool HasDeedReference => !string.IsNullOrEmpty(DeedReference);
		public bool HasSitusAddress => !string.IsNullOrEmpty(SitusAddress);
		public IList<PlaintiffTaxRecordSummaryModelForTemplates> IntervenorTaxSummaries { get; set; } = new List<PlaintiffTaxRecordSummaryModelForTemplates>();
        public decimal MarketValue { get; set; }
		public string PlaintiffStyling { get; set; }
		public IList<string> PropertyAccountNumbers { get; set; } = new List<string>();
        public IList<PropertyAccountModelForTemplates> PropertyAccounts { get; set; } = new List<PropertyAccountModelForTemplates>();
        public string SitusAddress { get; set; }
		public IList<PlaintiffTaxRecordSummaryModelForTemplates> TaxRecordSummaries { get; set; } = new List<PlaintiffTaxRecordSummaryModelForTemplates>();
        public decimal? TotalDue { get; set; }
		public decimal? TotalDueNext { get; set; }
		public int TractNumber { get; set; }
		public string YearsDue { get; set; }
	}
}
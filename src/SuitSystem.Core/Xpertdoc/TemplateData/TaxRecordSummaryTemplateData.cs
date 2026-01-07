using System;
using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class TaxRecordSummaryTemplateData
	{
        public bool AllIntervenorsHaveTaxesDue { get; set; }

		public IList<CaseFeeModelForTemplates> CaseFees { get; set; } = new List<CaseFeeModelForTemplates>();
        public IList<CoPlaintiffTaxRecordSummaryModelForTemplates> CoPlaintiffSummaryTotals { get; set; } = new List<CoPlaintiffTaxRecordSummaryModelForTemplates>();
        public bool DisplayCoPlaintiffAmounts { get; set; }
		public bool DisplayIntervenorTaxes { get; set; }
		public bool HideMarketValue { get; set; }
		public IList<IntervenorTaxRecordSummaryModelForTemplates> IntervenorSummaryTotals { get; set; } = new List<IntervenorTaxRecordSummaryModelForTemplates>();
        public bool IsJudgmentTaxes { get; set; }
		public IList<PartyAmountModelForTemplates> PlaintiffAmountsDue { get; set; } = new List<PartyAmountModelForTemplates>();
        public IList<PlaintiffTaxRecordSummaryModelForTemplates> SummaryTotals { get; set; } = new List<PlaintiffTaxRecordSummaryModelForTemplates>();
        public string TaxCalcMonthYearAsSentence { get; set; }
		public string TaxCalcMonthYearNextAsSentence { get; set; }
		public string TaxCalcMonthYearThirdMonthAsSentence { get; set; }
		public string TaxCalcMonthYearFourthMonthAsSentence { get; set; }
		public string TaxCalculationMonthYear { get; set; }
		public string TaxCalculationMonthYearNext { get; set; }
		public string TaxCalculationMonthYearThirdMonth { get; set; }
		public string TaxCalculationMonthYearFourthMonth { get; set; }
		public decimal? TotalDue { get; set; }
		public decimal? TotalDueNext { get; set; }
		public decimal TotalDueThirdMonth { get; set; }
		public decimal TotalDueFourthMonth { get; set; }
		public IReadOnlyList<TractModelForTemplates> Tracts { get; set; } = new List<TractModelForTemplates>();
        public decimal JudgmentAmount { get; set; }
	}
}
using System;
using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class JurisdictionSummaryModelForSummaryReport
	{
        public bool AddPageBreak { get; set; } = true;
        public string JurisdictionName { get; set; }
		public IList<MailoutActivityModelForSummaryReport> MailoutActivities { get; set; } = new List<MailoutActivityModelForSummaryReport>();
        public IList<SaleActivityModelForSummaryReport> ResaleActivities { get; set; } = new List<SaleActivityModelForSummaryReport>();
        public IList<SaleActivityModelForSummaryReport> SaleActivities { get; set; } = new List<SaleActivityModelForSummaryReport>();
        public IList<SuitActivityModelForSummaryReport> SuitActivities { get; set; } = new List<SuitActivityModelForSummaryReport>();
        public YearTotalsPageData YearTotalsData { get; set; }
		public string DataLoadDate { get; set; }
	}

	[Serializable]
	public class MailoutActivityModelForSummaryReport
	{
		public int Count { get; set; }
		public string LetterDate { get; set; }
		public string LetterType { get; set; }
		public decimal TotalBaseTax { get; set; }
		public decimal TotalCalcTax { get; set; }
	}

	[Serializable]
	public class SaleActivityModelForSummaryReport
	{
		public decimal BaseTax { get; set; }
		public int BidInTrustCount { get; set; }
		public int PostedCount { get; set; }
		public string SaleDate { get; set; }
		public int SoldCount { get; set; }
		public decimal TotalDue { get; set; }
		public int WithdrawnCount { get; set; }
	}

	[Serializable]
	public class SuitActivityModelForSummaryReport
	{
		public decimal BaseTax { get; set; }
		public int ItemCount { get; set; }
		public int PropertyCount { get; set; }
		public string Status { get; set; }
		public decimal TotalDue { get; set; }
	}
}
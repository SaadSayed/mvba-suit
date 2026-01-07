using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class TaxYearSubTotalModelForTemplates
	{
        public decimal BaseTax { get; set; }
		public decimal CollectionFees { get; set; }
		public decimal CollectionFeesNextMonth { get; set; }
		public decimal CollectionFeesThirdMonth { get; set; }
		public decimal CollectionFeesFourthMonth { get; set; }
		public DateTime? DueDate { get; set; }
		public bool HasEstimatedTaxes { get; set; }
		public bool HasMultipleTaxRecords { get; set; }
		public bool IsLastSubTotal { get; set; }
		public DateTime? NextDueDate { get; set; }
		public decimal PenaltyAndInterest { get; set; }
		public decimal PenaltyAndInterestNextMonth { get; set; }
		public decimal PenaltyAndInterestThirdMonth { get; set; }
		public decimal PenaltyAndInterestFourthMonth { get; set; }
		public string SubjurisdictionName { get; set; }
		public decimal SuitFees { get; set; }
		public decimal SuitFeesNextMonth { get; set; }
		public decimal SuitFeesThirdMonth { get; set; }
		public IList<TaxRecordModelForTemplates> TaxRecords { get; set; } = new List<TaxRecordModelForTemplates>();
        public DateTime? ThirdDueDate { get; set; }
		public decimal TotalAmountDue { get; set; }
		public decimal TotalAmountDueNextMonth { get; set; }
		public decimal TotalAmountDueThirdMonth { get; set; }
		public string Year { get; set; }
		public decimal AttorneyFees { get; set; }
		public decimal TotalAmountDueFourthMonth { get; set; }
	}
}
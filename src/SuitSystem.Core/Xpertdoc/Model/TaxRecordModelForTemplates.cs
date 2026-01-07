using System;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class TaxRecordModelForTemplates
	{
		public decimal BaseTax { get; set; }
		public decimal? CollectionFeeDue { get; set; }
		public int DisplayOrderNumber { get; set; }
		public int Id { get; set; }
		public decimal PenaltyAndInterestDue { get; set; }
		public string SubjurisdictionName { get; set; }
		public decimal? SuitFeeDue { get; set; }
		public int TaxYear { get; set; }
		public decimal TotalDue { get; set; }
	}
}
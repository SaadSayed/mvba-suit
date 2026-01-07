using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class JurisdictionEntityType : NamedConstant<JurisdictionEntityType>
	{
		public static readonly JurisdictionEntityType TaxOffice = new JurisdictionEntityType("tax-office", "Tax Office");
		public static readonly JurisdictionEntityType AppraisalDistrict = new JurisdictionEntityType("appraisal-district", "Appraisal District");
		public static readonly JurisdictionEntityType AppraisalReviewBoard = new JurisdictionEntityType("appraisal-review-board", "Appraisal Review Board");

		private JurisdictionEntityType(string key, string description)
		{
			Description = description;
			Add(key, this);
		}

		public string Description { get; }
	}
}
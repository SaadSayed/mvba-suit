using System;

using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class ResaleTractModelForTemplates
	{
        public string AccountNumber { get; set; }
		public bool AddPageBreak { get; set; } = true;
        public DateTime BidInTrustDate { get; set; }
		public string DeedReference { get; set; }
		public string Defendants { get; set; }
		public string DefendantsWithDescription { get; set; }
		public string Description { get; set; }
		public string Grantor { get; set; }
		public bool HasDeedReference => !string.IsNullOrEmpty(DeedReference);
		public bool HasSitusAddress => !string.IsNullOrEmpty(SitusAddress);
		public bool IsReSale { get; set; }
		public bool IsWithdrawn { get; set; }
		public string JudgmentThroughTaxYear { get; set; }
		public string MinimumBid { get; set; }
		public string MvbaContactOfficeAddress { get; set; }
		public string PostJudgmentTaxYear { get; set; }
		public decimal PurchasePrice { get; set; }
		public string PurchasePriceInDollar { get; set; }
		public string Purchaser { get; set; }
		public ContactDetails PurchaserAddress { get; set; } = new ContactDetails();
        public string SitusAddress { get; set; }
		public bool Sold { get; set; }
		public bool BidInTrust { get; set; }
		public TitleStylingTemplateData TitleStyling { get; set; } = new TitleStylingTemplateData();
    }
}
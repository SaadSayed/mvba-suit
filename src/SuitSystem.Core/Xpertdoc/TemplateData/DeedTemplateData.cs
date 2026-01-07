using System;

using SuitSystem.Core.Common.Xpertdoc;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class DeedTemplateData :
		IXpertdocTemplateData

	{
		public string CauseNumber { get; set; }
		public string ContactOfficeCityStateZip { get; set; }
		public string ContactOfficeStreet { get; set; }
		public string CourtType { get; set; }
		public DateTime? DeedDate { get; set; }
		public string Defendants { get; set; }
		public string DeputyName { get; set; }
		public string FilingCounty { get; set; }
		public DateTime? FirstPublicationDate { get; set; }
		public string GranteeAddress { get; set; }
		public string GranteeCityStateZip { get; set; }
		public string GranteeName { get; set; }
		public string GranteeStreet { get; set; }
		public string GrantorName { get; set; }
		public string LegalDescription { get; set; }
		public string NewspaperName { get; set; }
		public string PostJudgmentTaxYear { get; set; }
		public DateTime? SaleDate { get; set; }
		public string SalesOfficer { get; set; }
		public string SalesOfficerName { get; set; }
		public decimal SalesPrice { get; set; }
		public DateTime? SecondPublicationDate { get; set; }
		public string Styling { get; set; }
		public DateTime? ThirdPublicationDate { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
	}
}
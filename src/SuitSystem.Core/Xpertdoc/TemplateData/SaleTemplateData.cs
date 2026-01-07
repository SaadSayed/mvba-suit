using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class SaleTemplateData :
		IXpertdocTemplateData,
		IHaveFilingCounty,
		IHaveSalesOfficerSignature,
		IHaveSheriffDeedNotary,
		IHaveSaleTracts,
		IHavePurchaserDeedTracts,
		IHaveBidInTrustDeedTracts,
		IHaveResaleDeedTracts,
		IHaveResaleTracts,
		IHaveSalesOfficer,
		IHaveSaleDate,
		IHaveSaleTime,
		IHaveSaleType,
		IHaveSaleLocation,
		IHaveIssueDate,
		IHaveIssueMonthAndYear,
		IHaveInclude34015Paragraph,
		IHaveSaleCourtTypes,
		IHaveMvbaContact,
		IHaveSaleReturnDate,
		IHaveSaleNewspaperDetails,
		IHaveSaleCases,
		IHaveResaleCases,
		IHaveSalePlaintiffs,
		IHaveLetterDate,
		IHaveNoticeOfSaleCoverLetterDefendants,
		IHaveNoticeOfSaleCoverLetterAttorneys
	{
        public IList<SaleTractModelForTemplates> BidInTrustDeedTracts { get; set; } = new List<SaleTractModelForTemplates>();
        public bool HasBidInTrustDeedTracts { get; set; }
		public string CountySeat { get; set; }
		public string ExecutingOfficerName { get; set; }
		public string FilingCounty { get; set; }
		public bool Include34015Paragraph { get; set; }
		public string IssueDate { get; set; }
		public string IssueMonthAndYear { get; set; }
		public DateTime? LetterDate { get; set; }
		public MvbaContactModelForTemplates MvbaContact { get; set; }
		public bool HasSelectedAnswers { get; set; }
		public IList<AttorneyModelForNoticeOfSaleCoverLetter> SelectedAttorneys { get; set; } = new List<AttorneyModelForNoticeOfSaleCoverLetter>();
        public bool HasSelectedDefendants { get; set; }
		public IList<DefendantModelForNoticeOfSaleCoverLetter> SelectedDefendants { get; set; } = new List<DefendantModelForNoticeOfSaleCoverLetter>();
        public IList<SaleTractModelForTemplates> PurchaserDeedTracts { get; set; } = new List<SaleTractModelForTemplates>();
        public bool HasPurchaserDeedTracts { get; set; }
		public IList<SaleCaseModelForTemplates> ReSaleCases { get; set; } = new List<SaleCaseModelForTemplates>();
        public IList<SaleTractModelForTemplates> ReSaleDeedTracts { get; set; } = new List<SaleTractModelForTemplates>();
        public bool HasReSaleDeedTracts { get; set; }
		public IList<ResaleTractModelForTemplates> ReSaleTracts { get; set; } = new List<ResaleTractModelForTemplates>();
        public bool HasReSaleTracts { get; set; }
		public IList<SaleCaseModelForTemplates> SaleCases { get; set; } = new List<SaleCaseModelForTemplates>();
        public string CourtTypes { get; set; }
		public string SaleDate { get; set; }
		public string ShortSaleDate { get; set; }
		public string SaleLocation { get; set; }
		public bool HasSaleLocation { get; set; }
		public string NewspaperName { get; set; }
		public DateTime? PublicationDate1 { get; set; }
		public DateTime? PublicationDate2 { get; set; }
		public DateTime? PublicationDate3 { get; set; }
		public string Plaintiffs { get; set; }
		public string ReturnDate { get; set; }
		public string SalesOfficer { get; set; }
		public string SalesOfficerName { get; set; }
		public ContactDetails SalesOfficerAddress { get; set; }
		public SalesOfficerSignatureTemplateData SalesOfficerSignature { get; set; }
		public string SaleTime { get; set; }
		public bool HasSaleTime { get; set; }
		public IList<SaleTractModelForTemplates> SaleTracts { get; set; } = new List<SaleTractModelForTemplates>();
        public bool HasSaleTracts { get; set; }
		public SheriffDeedNotaryTemplateData SheriffDeedNotary { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
		public string SaleType { get; set; }
	}
}
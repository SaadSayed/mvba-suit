using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
    [Serializable]
	public class BankruptcyTemplateData :
		IXpertdocTemplateData,
		IHaveBankruptcyAttorneys,
		IHaveBankruptcyCaseInfo,
		IHaveClaimant,
		IHaveClaimants,
		IHaveDebtors,
		IHaveTrustee,
		IHavePropertyType,
		IHaveAmendedProofOfClaim,
		IHaveDateFiledWithFormat_February_9_2012,
		IHaveLetterDate,
		IHaveBankruptcyLetterHeadInfo,
		IHaveClaimClass,
		IHaveBankruptcySignatureTemplate,
		IHavePlanTitle,
		IHaveInitials,
		IHaveSalutation,
		IHaveTaxYears,
		IHaveCheckDetails,
		IHaveBankruptcyCertificateOfService
	{
        public string AccountNumber { get; set; }
		public string Chapter { get; set; }

		public bool IsAmendedProofOfClaim { get; set; }
		public IList<BankruptcyAttorneyModelForTemplates> Attorneys { get; set; } = new List<BankruptcyAttorneyModelForTemplates>();
        public bool HasDebtorAttorney { get; set; }
		public string CaseStatus { get; set; }
		public DateTime? CaseStatusDate { get; set; }
		public string CaseNumber { get; set; }
		public string CourtDescription { get; set; }
		public string District { get; set; }
		public string Division { get; set; }
		public string State { get; set; }
		public string ChapterType { get; set; }
		public string ServiceTypes { get; set; }
		public string DebtorServiceLanguage { get; set; }
		public string PartiesForCertificateOfService { get; set; }
		public LetterHeadInfoModelForTemplates LetterHeadInfo { get; set; }
		public BankruptcySignatureModelForTemplates SignatureTemplate { get; set; }
		public string CheckNumber { get; set; }
		public string CheckAmount { get; set; }
		public ClaimantModelForTemplates Claimant { get; set; }
		public ClaimantsModelForTemplates Claimants { get; set; }
		public bool HasEstimatedTaxes { get; set; }
		public string EstimatedTaxYear { get; set; }
		public string EstimatedTaxTotal { get; set; }
		public bool IncludeAdequateProtectionLanguage { get; set; }
		public string ClaimClass { get; set; }
		public string DateFiled { get; set; }
		public string YearFiled { get; set; }
		public string DebtorNames { get; set; }
		public string DebtorAddresses { get; set; }
		public string DebtorOtherNames { get; set; }
		public List<ParticipantModelForTemplates> Debtors { get; set; } = new List<ParticipantModelForTemplates>();
        public string AttorneyInitials { get; set; }
		public string UserInitials { get; set; }
		public DateTime? LetterDate { get; set; }
		public string PlanTitle { get; set; }
		public bool IsRealProperty { get; set; }
		public bool IsOtherProperty { get; set; }
		public string TaxCollectorSalutation { get; set; }
		public string TaxYears { get; set; }
		public bool HaveMultipleTaxYears { get; set; }
		public ParticipantModelForTemplates Trustee { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
	}
}
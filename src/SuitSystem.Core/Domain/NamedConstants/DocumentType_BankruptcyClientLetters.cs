using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public partial class DocumentType
	{
		public static readonly DocumentType DropBalanceLetter = new DocumentType(
			"dropbalanceletter",
			"Drop Balance Letter",
			"DBL",
			DocumentCategory.BankruptcyClientLetters,
			new[] { SuitCaseEventType.DocumentCreated },
			1, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_DropBalanceLetter", null, true, null,
			TaxRecordSource.SelectedTractsTaxRecordsWithFallBackToBankruptcyTaxRecords, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.Bankruptcy, SignatureRepresentationCategoryForNonMvbaAttorneys.None, 
			typeof(INeedSignDate),
			typeof(INeedSigningAttorney),
			typeof(INeedSelectedClaimants),
			typeof(INeedTaxYears),
			typeof(INeedSelectedClaimantTracts),
            typeof(IVerifySelectedDataHasClaimant),
            typeof(IBankruptcyTemplateGenerationStep),
			typeof(IBankruptcyRecordClaimantsCaseEventRecordStep),
			typeof(IStatisticForBankruptcyRecordStep));
		public static readonly DocumentType DropBalanceWithCheckLetter = new DocumentType(
			"dropbalancewithcheckletter",
			"Drop Balance With Check Letter",
			"DBWCL",
			DocumentCategory.BankruptcyClientLetters,
			new[] { SuitCaseEventType.DocumentCreated },
			2, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_DropBalCheckLetter", null, true, null,
			TaxRecordSource.SelectedTractsTaxRecordsWithFallBackToBankruptcyTaxRecords, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.Bankruptcy, SignatureRepresentationCategoryForNonMvbaAttorneys.None,
			typeof(INeedSignDate),
			typeof(INeedSigningAttorney),
			typeof(INeedSelectedClaimants),
			typeof(INeedTaxYears),
			typeof(INeedCheckDetails),
			typeof(INeedSelectedClaimantTracts),
            typeof(IVerifySelectedDataHasClaimant),
            typeof(IBankruptcyTemplateGenerationStep),
			typeof(IBankruptcyRecordDropBalanceWithCheckLetterCaseEventRecordStep),
			typeof(IStatisticForBankruptcyRecordStep));
		public static readonly DocumentType DropTaxLetter = new DocumentType(
			"droptaxletter",
			"Drop Tax Letter",
			"DTL",
			DocumentCategory.BankruptcyClientLetters,
			new[] { SuitCaseEventType.DocumentCreated },
			3, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_DropTaxLetter", null, true, null,
			TaxRecordSource.SelectedTractsTaxRecordsWithFallBackToBankruptcyTaxRecords, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.Bankruptcy, SignatureRepresentationCategoryForNonMvbaAttorneys.None,
			typeof(INeedSignDate),
			typeof(INeedSigningAttorney),
			typeof(INeedSelectedClaimants),
			typeof(INeedTaxYears),
			typeof(INeedSelectedClaimantTracts),
            typeof(IVerifySelectedDataHasClaimant),
            typeof(IBankruptcyTemplateGenerationStep),
			typeof(IBankruptcyRecordClaimantsCaseEventRecordStep),
			typeof(IStatisticForBankruptcyRecordStep));
		public static readonly DocumentType NoticeOfBankruptcyFiling = new DocumentType(
			"noticeofbankruptcyfiling",
			"Notice of Bankruptcy Filing",
			"NOBF",
			DocumentCategory.BankruptcyClientLetters,
			new[] { SuitCaseEventType.DocumentCreated },
			1, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_NoticeOfBankruptcy", null, true, null,
			TaxRecordSource.BankruptcyTaxRecordsSourceOnly, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.Bankruptcy, SignatureRepresentationCategoryForNonMvbaAttorneys.None,
			typeof(INeedSignDate),
			typeof(INeedSigningAttorney),
			typeof(INeedPotentialClaimants),
			typeof(INeedSelectedClaimants),
			typeof(INeedSelectedClaimantTracts),
            typeof(IVerifySelectedDataHasClaimant),
            typeof(IBankruptcyTemplateGenerationStep),
			typeof(IBankruptcyRecordClaimantsCaseEventRecordStep));
	}
}
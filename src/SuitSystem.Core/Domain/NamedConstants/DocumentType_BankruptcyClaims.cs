using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public partial class DocumentType
	{
		public static readonly DocumentType AdminExpenseClaim = new DocumentType(
			"adminexpenseclaim",
			"Administrative Expense Claim",
			"AEC",
			DocumentCategory.BankruptcyClaims,
			new[] { SuitCaseEventType.DocumentCreated },
			2, 200, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_AdminExpenseClaim", null, true, null,
			TaxRecordSource.BankruptcyAdminExpenseClaimTaxRecordsSourceWithFallBackToBankruptcyTaxRecordsSource, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.Bankruptcy, SignatureRepresentationCategoryForNonMvbaAttorneys.None,
			typeof(INeedSignDate),
			typeof(INeedSigningAttorney),
			typeof(INeedTaxCalculationMonthAndYear),
			typeof(INeedSelectedClaimants),
			typeof(INeedSelectedClaimantTracts),
			typeof(IFreezeBankruptcyClaimTaxRecordsStep),
			typeof(IVerifySelectedDataHasClaimant),
			typeof(IBankruptcyTemplateGenerationStep),
			typeof(IBankruptcyClaimsCaseEventRecordStep),
			typeof(IStatisticForBankruptcyRecordStep));
		public static readonly DocumentType NoticeOfAppearance = new DocumentType(
			"noticeofappearance",
			"Notice of Appearance",
			"NOA",
			DocumentCategory.BankruptcyClaims,
			new[] { SuitCaseEventType.DocumentCreated },
			1, 300, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_NoticeOfAppearance", null, true, null,
			TaxRecordSource.BankruptcyTaxRecordsSourceOnly, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.Bankruptcy, SignatureRepresentationCategoryForNonMvbaAttorneys.None,
			typeof(INeedSignDate),
			typeof(INeedSigningAttorney),
			typeof(INeedPotentialClaimants),
			typeof(INeedSelectedClaimants),
			typeof(IChangePotentialClaimantsToClaimants),
			typeof(IBankruptcyTemplateGenerationStep),
			typeof(IBankruptcyRecordClaimantsCaseEventRecordStep),
			typeof(IStatisticForBankruptcyRecordStep));
		public static readonly DocumentType ProofOfClaim = new DocumentType(
			"proofofclaim",
			"Proof of Claim",
			"POC",
			DocumentCategory.BankruptcyClaims,
			new[] { SuitCaseEventType.DocumentCreated },
			2, 100, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_ProofOfClaim", null, true, null,
			TaxRecordSource.BankruptcyProofOfClaimTaxRecordsSourceWithFallBackToBankruptcyTaxRecordsSource, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.Bankruptcy, SignatureRepresentationCategoryForNonMvbaAttorneys.None,
			typeof(INeedSignDate),
			typeof(INeedSigningAttorney),
			typeof(INeedOptionToAmendProofOfClaim),
			typeof(INeedSelectedClaimants),
			typeof(INeedSelectedClaimantTracts),
			typeof(IFreezeBankruptcyClaimTaxRecordsStep),
			typeof(IVerifySelectedDataHasClaimant),
			typeof(IBankruptcyTemplateGenerationStep),
			typeof(IBankruptcyClaimsCaseEventRecordStep),
			typeof(IStatisticForBankruptcyRecordStep));
	}
}
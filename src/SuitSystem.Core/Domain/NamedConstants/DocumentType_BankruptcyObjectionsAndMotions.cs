using SuitSystem.Core.Xpertdoc.TemplateSteps;

using Xpertdoc.XDDNDK2.Templates.SuitSystem_ObjectionToCashColl;
using Xpertdoc.XDDNDK2.Templates.SuitSystem_ObjectionToPlanCh11;
using Xpertdoc.XDDNDK2.Templates.SuitSystem_ObjToPlanCh12and13;
using Xpertdoc.XDDNDK2.Templates.SuitSystem_RespToObjectToClaim;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public partial class DocumentType
	{
		public static readonly DocumentType ObjectionToPlanChapter11 = new DocumentType(
			"objectiontoplanchapter11",
			"Objection to Plan Chapter 11",
			"Obj11",
			DocumentCategory.BankruptcyObjectionsAndMotions,
			new[] { SuitCaseEventType.DocumentCreated },
			1, 500, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, nameof(SuitSystem_ObjectionToPlanCh11), null, true, null,
			TaxRecordSource.BankruptcyClaimTaxRecordsSourceWithFallBackToBankruptcyTaxRecordsSource, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.Bankruptcy, SignatureRepresentationCategoryForNonMvbaAttorneys.None,
			typeof(INeedSignDate),
			typeof(INeedSigningAttorney),
			typeof(INeedPlanTitle),
			typeof(INeedClaimClass),
			typeof(INeedSelectedClaimants),
			typeof(INeedSelectedClaimantTracts),
			typeof(IBankruptcyTemplateGenerationStep),
			typeof(IBankruptcyRecordClaimantsCaseEventRecordStep),
			typeof(IStatisticForBankruptcyRecordStep));
		public static readonly DocumentType ObjectionToPlanChapter12And13 = new DocumentType(
			"objectiontoplanchapter12and13",
			"Objection to Plan Chapter 12 and 13",
			"Obj13",
			DocumentCategory.BankruptcyObjectionsAndMotions,
			new[] { SuitCaseEventType.DocumentCreated },
			2, 700, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, nameof(SuitSystem_ObjToPlanCh12and13), null, true, null,
			TaxRecordSource.BankruptcyProofOfClaimTaxRecordsSourceWithFallBackToBankruptcyTaxRecordsSource, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.Bankruptcy, SignatureRepresentationCategoryForNonMvbaAttorneys.None,
			typeof(INeedSignDate),
			typeof(INeedSigningAttorney),
			typeof(INeedClaimClass),
			typeof(INeedSelectedClaimants),
			typeof(INeedSelectedClaimantTracts),
			typeof(IBankruptcyTemplateGenerationStep),
			typeof(IBankruptcyRecordClaimantsCaseEventRecordStep),
			typeof(IStatisticForBankruptcyRecordStep));
		public static readonly DocumentType ResponseToObjectionToClaim = new DocumentType(
			"responsetoobjectiontoclaim",
			"Response to Objection to Claim",
			"ROC",
			DocumentCategory.BankruptcyObjectionsAndMotions,
			new[] { SuitCaseEventType.DocumentCreated },
			3, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, nameof(SuitSystem_RespToObjectToClaim), null, true, null,
			TaxRecordSource.SelectedTractsTaxRecordsWithFallBackToBankruptcyTaxRecords, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.Bankruptcy,SignatureRepresentationCategoryForNonMvbaAttorneys.None,
			typeof(INeedSignDate),
			typeof(INeedSigningAttorney),
			typeof(INeedSelectedClaimants),
			typeof(INeedSelectedClaimantTracts),
            typeof(IBankruptcyTemplateGenerationStep),
			typeof(IBankruptcyRecordClaimantsCaseEventRecordStep),
			typeof(IStatisticForBankruptcyRecordStep));
		public static readonly DocumentType ObjectionToUseOfCashCollateral = new DocumentType(
			"objectiontouseofcashcollateral",
			"Objection to Use of Cash Collateral",
			"ObjCashColl",
			DocumentCategory.BankruptcyObjectionsAndMotions,
			new[] { SuitCaseEventType.DocumentCreated },
			4, 1500, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, nameof(SuitSystem_ObjectionToCashColl), null, true, null,
			TaxRecordSource.BankruptcyClaimTaxRecordsSourceWithFallBackToBankruptcyTaxRecordsSource, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.Bankruptcy,SignatureRepresentationCategoryForNonMvbaAttorneys.None,
			typeof(INeedSignDate),
			typeof(INeedSigningAttorney),
			typeof(INeedPlanTitle),
			typeof(INeedSelectedClaimants),
			typeof(INeedSelectedClaimantTracts),
			typeof(INeedOptionToIncludeAdequateProtectionLanguage),
			typeof(IBankruptcyTemplateGenerationStep),
			typeof(IBankruptcyRecordClaimantsCaseEventRecordStep),
			typeof(IStatisticForBankruptcyRecordStep));

		//note: when Objection to Sale is added, set its statisticDisplayOrderNumber to: 9
	}
}
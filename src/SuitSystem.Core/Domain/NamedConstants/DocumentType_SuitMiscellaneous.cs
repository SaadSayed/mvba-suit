using MvbaCore;

using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public partial class DocumentType
	{
		[DefaultKey]
		public static readonly DocumentType Disclaimer = new DocumentType(
			"disclaimer",
			"Disclaimer",
			"Disclaimer",
			DocumentCategory.Miscellaneous,
			new[] { SuitCaseEventType.DocumentCreated },
			1, 170, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_Disclaimer", null, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedSigningAttorney),
			typeof(INeedTaxCalculationMonthAndYear),
			typeof(INeedOptionToIncludeSignature),
			typeof(INeedOptionToIncludeCoverLetter),
			typeof(INeedSelectedDefendantsMaintainOrder),
			typeof(IVerifyThatDefendantsOrAttorneysWereSelected),
			typeof(IMiscellaneousTemplateGenerationStep),
			typeof(ICaseEventRecordForLetterStep));

		public static readonly DocumentType RequiredInitialDisclosures = new DocumentType(
			"initialdisclosure",
			"Required Initial Disclosures",
			"Required Initial Disclosure",
			DocumentCategory.Miscellaneous,
			new[] { SuitCaseEventType.DocumentCreated },
			3, 170, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_InitialDisclosure", null, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedSignDayMonthYear),
			typeof(INeedTaxCalculationMonthAndYear),
			typeof(INeedSigningAttorney),
			typeof(INeedOptionToIncludeSignature),
			typeof(INeedDefendantsWithoutAttorneys),
			typeof(INeedSelectedAttorneys),
			typeof(IVerifyThatDefendantsOrAttorneysWereSelected),
			typeof(IMiscellaneousTemplateGenerationStep),
			typeof(ICaseEventRecordForLetterStep),
            typeof(IStatisticForLetterRecordStep)); 

		public static readonly DocumentType ResponseToRequestForDisclosure = new DocumentType(
			"disclosure",
			"Response to Request For Disclosure",
			"Response to Request For Disclosure",
			DocumentCategory.Miscellaneous,
			new[] { SuitCaseEventType.DocumentCreated },
			3, 170, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_Disclosure", null, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedSignDayMonthYear),
			typeof(INeedSelectedDefendantsMaintainOrder),
			typeof(INeedDefendantsWithoutAttorneys),
			typeof(INeedTaxCalculationMonthAndYear),
			typeof(INeedSigningAttorney),
			typeof(INeedOptionToIncludeSignature),
			typeof(INeedSelectedAttorneys),
			typeof(IVerifyThatDefendantsOrAttorneysWereSelected),
			typeof(IMiscellaneousTemplateGenerationStep),
			typeof(ICaseEventRecordForLetterStep));

		public static readonly DocumentType WritOfExecution = new DocumentType(
			"writofexecution",
			"Writ of Execution",
			"Writ of Execution",
			DocumentCategory.Miscellaneous,
			new[] { SuitCaseEventType.DocumentCreated },
			1000, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "WritOfExecution", null, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.ActiveDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedIssueDate),
			typeof(INeedCredits),
			typeof(INeedTaxCalculationMonthAndYear),
			typeof(IVerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens),
			typeof(IVerifyThatCaseHasActiveDefendants),
			typeof(IVerifyThatCaseHasDefendants),
			typeof(IVerifyThatCaseHasPlaintiffs),
			typeof(ITaxWarrantTemplateGenerationStep),
			typeof(ICaseEventRecordStep),
			typeof(IStatisticForNonLetterRecordStep));

		public static readonly DocumentType ProseSeAnswerGeneralDenial = new DocumentType(
			"proseanswergeneraldenial",
			"Pro se Answer (General Denial)",
			"Pro se Answer",
			DocumentCategory.Miscellaneous,
			new[] { SuitCaseEventType.DocumentCreated },
			1000, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_ProSeAnsGenDenial", null, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.ActiveDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedSelectedDefendantsMaintainOrder),
			typeof(IVerifyThatDefendantsAndAttorneysWereSelected),
			typeof(IMiscellaneousTemplateGenerationStep),
			typeof(ICaseEventRecordForLetterStep));

		public static readonly DocumentType WaiverOfService = new DocumentType(
			"waiverofservice",
			"Waiver of Service",
			"Waiver of Service",
			DocumentCategory.Miscellaneous,
			new[] { SuitCaseEventType.DocumentCreated },
			1000, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "Template_WaiverOfService", null, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.ActiveDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedDefendantsForWaiverOfService),
			typeof(INeedSignDayMonthYear), 
			typeof(INeedLetterDate), 
			typeof(INeedSigningAttorney), 
			typeof(INeedOptionToIncludeCoverLetter),
			typeof(IVerifyThatWaiverOfServiceDefendantsWereSelected),
			typeof(IMiscellaneousTemplateGenerationStep),
			typeof(ICaseEventRecordForLetterStep));
	}
}
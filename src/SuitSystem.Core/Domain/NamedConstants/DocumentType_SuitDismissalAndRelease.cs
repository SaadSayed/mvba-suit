using System.Collections.Generic;

using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public partial class DocumentType
	{
		public static readonly DocumentType MotionForDismissalCostsPaid = new DocumentType(
			"motionfordismissal",
			"Dismissal - Motion - Court Costs Paid",
            "Dismissal - Motion - Court Costs Paid",
			DocumentCategory.DismissalsAndReleases,
			new[] { SuitCaseEventType.DocumentCreated },
            0, 50, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts,
            "SuitSystem_MotionDismissalPaid", null, false, null, TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.ActiveDefendants, TractSource.ActiveTracts, 
			true, SignatureRepresentationCategoryForMvbaAttorneys.All,  SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			null);

        public static readonly DocumentType OrderOfDismissalCostsPaid = new DocumentType(
            "orderofdismissal",
            "Dismissal - Order - Court Costs Paid",
            "Dismissal - Order - Court Costs Paid",
            DocumentCategory.DismissalsAndReleases,
            new[] { SuitCaseEventType.DocumentCreated },
            0, 50, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts,
            "SuitSystem_OrderDismissalPaid", null, false, null, TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.ActiveDefendants, TractSource.ActiveTracts, 
            true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
            null);

        public static readonly DocumentType DismissalMotionAndOrderCostsPaid = new DocumentType(
			"dismissal",
			"Dismissal - Motion & Order - Court Costs Paid",
            "Dismissal - Motion & Order - Court Costs Paid",
			DocumentCategory.DismissalsAndReleases,
			new[] { SuitCaseEventType.DocumentCreated, SuitCaseEventType.CaseDismissed },
			1, 50, (t, c, generateAll) => t.SelectedDefendants, DocumentTypeTractsForTemplateType.SelectedTractsOnly, null, null, true, new List<DocumentType> { MotionForDismissalCostsPaid, OrderOfDismissalCostsPaid }, 
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.ActiveDefendants, TractSource.ActiveTracts,
			true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedSignDayMonthYear),
			typeof(INeedDismissDate),
			typeof(INeedSigningAttorney),
			typeof(INeedOptionToIncludeSignature),
			typeof(IVerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens),
			typeof(IVerifyThatCaseCanBeDismissed),
			typeof(IDismissalAndReleaseTemplateGenerationStep),
			typeof(IDismissCaseStep),
			typeof(ICaseEventRecordStep),
			typeof(ISendLastActionStep),
			typeof(IStatisticForNonLetterRecordStep));

        public static readonly DocumentType MotionForDismissalAndDissolution = new DocumentType(
            "motionfordismissalanddissolution",
            "Motion for Dismissal and Dissolution of Tax Warrant - Personal Property",
            "Motion for Dismissal and Dissolution of Tax Warrant - Personal Property",
            DocumentCategory.DismissalsAndReleases,
            new[] { SuitCaseEventType.DocumentCreated },
            0, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts,
            "DismissalAndDissolutionMotion", null, false, null, TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.ActiveDefendants, TractSource.ActiveTracts, 
            true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			null);

        public static readonly DocumentType OrderOfDismissalAndDissolutionTaxWarrantPersonalProperty = new DocumentType(
            "orderofdismissalanddissolution",
            "Order of Dismissal and Dissolution of Tax Warrant - Personal Property",
            "Order of Dismissal and Dissolution of Tax Warrant - Personal Property",
            DocumentCategory.DismissalsAndReleases,
            new[] { SuitCaseEventType.DocumentCreated },
            0, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts,
            "DismissalAndDissolutionOrder", null, false, null, TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.ActiveDefendants, TractSource.ActiveTracts, 
            true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			null);

        public static readonly DocumentType DismissalAndDissolution = new DocumentType(
            "dismissalanddissolution",
            "Dismissal and Dissolution of Tax Warrant - Personal Property",
            "Dismissal and Dissolution of Tax Warrant - Personal Property",
            DocumentCategory.DismissalsAndReleases,
            new[] { SuitCaseEventType.DocumentCreated, SuitCaseEventType.CaseDismissed },
            10, 1000, (t, c, generateAll) => t.SelectedDefendants, DocumentTypeTractsForTemplateType.SelectedTractsOnly, null, null, true, new List<DocumentType> { MotionForDismissalAndDissolution, OrderOfDismissalAndDissolutionTaxWarrantPersonalProperty },
            TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.ActiveDefendants, TractSource.ActiveTracts,
			true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedSignDayMonthYear),
			typeof(INeedDismissDate),
			typeof(INeedSigningAttorney),
            typeof(INeedOptionToIncludeSignature),
            typeof(IVerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens),
            typeof(IVerifyThatCaseIsATaxWarrant),
            typeof(IVerifyThatCaseCanBeDismissed),
            typeof(IDismissalAndReleaseTemplateGenerationStep),
            typeof(IDismissCaseStep),
            typeof(ICaseEventRecordStep),
            typeof(ISendLastActionStep),
            typeof(IStatisticForNonLetterRecordStep));

		public static readonly DocumentType DismissalForWantOfProsecution = new DocumentType(
			"dismissalforwantofprosecution",
			"Dismissal for Want of Prosecution - Order Only",
			"Dismissal for Want of Prosecution - Order Only",
			DocumentCategory.DismissalsAndReleases,
			new[] { SuitCaseEventType.DocumentCreated, SuitCaseEventType.CaseDismissed },
			6, 70, (t, c, generateAll) => t.SelectedDefendants, DocumentTypeTractsForTemplateType.SelectedTractsOnly, "SuitSystem_DWOPDismissal", null, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.ActiveDefendants, TractSource.ActiveTracts,
			true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.None,
			typeof(INeedSignDayMonthYear),
			typeof(INeedDismissDate),
			typeof(INeedSigningAttorney),
			typeof(INeedOptionToIncludeSignature),
			typeof(IVerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens),
			typeof(IVerifyThatCaseCanBeDismissed), 
			typeof(IDismissalAndReleaseTemplateGenerationStep),
			typeof(IDismissCaseStep),
			typeof(ICaseEventRecordStep),
			typeof(ISendLastActionStep),
			typeof(IStatisticForNonLetterRecordStep));

        public static readonly DocumentType MotionForDismissalWithCostsDue = new DocumentType(
			"motionfordismissalwithcosts",
			"Dismissal - Motion - Court Costs Due",
			"Dismissal - Motion - Court Costs Due",
			DocumentCategory.DismissalsAndReleases,
			new[] { SuitCaseEventType.DocumentCreated },
            0, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts,
            "SuitSystem_MotionDismissalDue", null, false, null, TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.ActiveDefendants, TractSource.ActiveTracts, 
			true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			null);

        public static readonly DocumentType OrderOfDismissalWithCostsDue = new DocumentType(
			"orderofdismissalwithcosts",
			"Dismissal - Order - Court Costs Due",
			"Dismissal - Order - Court Costs Due",
			DocumentCategory.DismissalsAndReleases,
			new[] { SuitCaseEventType.DocumentCreated },
            0, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts,
            "SuitSystem_OrderDismissalDue", null, false, null, TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.ActiveDefendants, TractSource.ActiveTracts, 
			true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			null);

        public static readonly DocumentType DismissalMotionAndOrderWithCostsDue = new DocumentType(
            "dismissalwithcosts",
            "Dismissal - Motion & Order - Court Costs Due",
            "Dismissal - Motion & Order - Court Costs Due",
            DocumentCategory.DismissalsAndReleases,
            new[] { SuitCaseEventType.DocumentCreated, SuitCaseEventType.CaseDismissed },
            2, 1000, (t, c, generateAll) => t.SelectedDefendants, DocumentTypeTractsForTemplateType.SelectedTractsOnly, null, null, true, new List<DocumentType> { MotionForDismissalWithCostsDue, OrderOfDismissalWithCostsDue }, 
            TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.ActiveDefendants, TractSource.ActiveTracts,
			true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedSignDayMonthYear),
            typeof(INeedDismissDate),
			typeof(INeedSigningAttorney),
            typeof(INeedOptionToIncludeSignature),
            typeof(IVerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens),
            typeof(IVerifyThatCaseCanBeDismissed),
            typeof(IDismissalAndReleaseTemplateGenerationStep),
            typeof(IDismissCaseStep),
            typeof(ICaseEventRecordStep),
            typeof(ISendLastActionStep),
            typeof(IStatisticForNonLetterRecordStep));
        
		public static readonly DocumentType Nonsuit = new DocumentType(
			"nonsuit",
			"Nonsuit - Notice Only",
			"Nonsuit - Notice Only",
			DocumentCategory.DismissalsAndReleases,
			new[] { SuitCaseEventType.DocumentCreated, SuitCaseEventType.CaseDismissed },
			3, 90, (t, c, generateAll) => new List<Defendant>(), DocumentTypeTractsForTemplateType.NoTracts, "SuitSystem_Nonsuit", null, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.ActiveDefendants, TractSource.ActiveTracts,
			true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedDismissDate),
			typeof(INeedSigningAttorney),
			typeof(INeedOptionToIncludeSignature),
			typeof(IVerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens),
			typeof(IVerifyThatCaseCanBeDismissed),
			typeof(IDismissalAndReleaseTemplateGenerationStep),
			typeof(IDismissCaseStep),
			typeof(ICaseEventRecordStep),
			typeof(ISendLastActionStep),
			typeof(IStatisticForNonLetterRecordStep));

		public static readonly DocumentType MotionForPartialDismissal = new DocumentType(
			"motionforpartialdismissal",
			"Partial Dismissal - Motion",
			"Partial Dismissal - Motion",
			DocumentCategory.DismissalsAndReleases,
			new[] { SuitCaseEventType.DocumentCreated },
            0, 110, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts,
            "SuitSystem_MotionForParDismiss", null, false, null, TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.SelectedDefendants, TractSource.SelectedTracts, 
			true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			null);

        public static readonly DocumentType OrderOfPartialDismissal = new DocumentType(
			"orderofpartialdismissal",
			"Partial Dismissal - Order",
			"Partial Dismissal - Order",
			DocumentCategory.DismissalsAndReleases,
			new[] { SuitCaseEventType.DocumentCreated },
            0, 110, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts,
            "SuitSystem_OrderOfParDismiss", null, false, null, TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.SelectedDefendants, TractSource.SelectedTracts, 
			true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			null);

        public static readonly DocumentType PartialDismissal = new DocumentType(
            "partialdismissal",
            "Partial Dismissal - Motion & Order",
            "Partial Dismissal - Motion & Order",
            DocumentCategory.DismissalsAndReleases,
            new[] { SuitCaseEventType.DocumentCreated },
            4, 110, (t, c, generateAll) => t.SelectedDefendants, DocumentTypeTractsForTemplateType.SelectedTractsOnly, null, null, true, new List<DocumentType> { MotionForPartialDismissal, OrderOfPartialDismissal}, 
            TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.SelectedDefendants, TractSource.SelectedTracts,
			true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedSignDayMonthYear),
			typeof(INeedSigningAttorney),
            typeof(INeedOptionToIncludeSignature),
            typeof(INeedDefendantsToDismissOrRelease),
            typeof(INeedTractsToDismissOrRelease),
            typeof(IVerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens),
            typeof(IVerifyThatTractsCanBeDismissed),
            typeof(IDismissalAndReleaseTemplateGenerationStep),
			typeof(IDismissDefendantsAndTractsAfterGenerationStep),
			typeof(ICaseEventRecordStep),
            typeof(IStatisticForNonLetterRecordStep));
        
		public static readonly DocumentType PartialNonSuit = new DocumentType(
			"partialnonsuit",
			"Partial Nonsuit - Notice Only",
			"Partial Nonsuit - Notice Only",
			DocumentCategory.DismissalsAndReleases,
			new[] { SuitCaseEventType.DocumentCreated },
			5, 1000, (t, c, generateAll) => t.SelectedDefendants, DocumentTypeTractsForTemplateType.SelectedTractsOnly, "SuitSystem_PartialNonsuit", null, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.SelectedDefendants, TractSource.SelectedTracts,
			true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedSigningAttorney),
			typeof(INeedOptionToIncludeSignature),
			typeof(INeedDefendantsToDismissOrRelease),
			typeof(INeedTractsToDismissOrRelease),
			typeof(IVerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens),
			typeof(IVerifyThatTractsCanBeDismissed),
			typeof(IDismissDefendantsAndTractsStep),
			typeof(IDismissalAndReleaseTemplateGenerationStep),
			typeof(ICaseEventRecordStep),
			typeof(IStatisticForNonLetterRecordStep));

		public static readonly DocumentType PartialReleaseOfJudgment = new DocumentType(
			"partialrelease",
			"Partial Release of Judgment",
			"Partial Release of Judgment",
			DocumentCategory.DismissalsAndReleases,
			new[] { SuitCaseEventType.DocumentCreated },
			8, 150, (t, c, generateAll) => t.SelectedDefendants, DocumentTypeTractsForTemplateType.SelectedTractsOnly, "SuitSystem_PartialRelease", null, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.SelectedDefendants, TractSource.SelectedTracts,
			true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedAbstractOfJudgmentRecordingInformation),
			typeof(INeedSignDayMonthYear),
			typeof(INeedSigningAttorney),
			typeof(INeedNotaryCounty),
			typeof(INeedDefendantsToDismissOrRelease),
			typeof(INeedTractsToDismissOrRelease),
			typeof(IVerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens),
			typeof(IVerifyThatTractsCanBeDismissed),
			typeof(IDismissDefendantsAndTractsStep),
			typeof(IDismissalAndReleaseTemplateGenerationStep),
			typeof(ICaseEventRecordStep),
			typeof(IStatisticForNonLetterRecordStep));

		public static readonly DocumentType ReleaseOfJudgment = new DocumentType(
			"releaseofjudgment",
			"Release Of Judgment",
			"Release Of Judgment",
			DocumentCategory.DismissalsAndReleases,
			new[] { SuitCaseEventType.DocumentCreated, SuitCaseEventType.JudgmentReleased },
			7, 130, (t, c, generateAll) => t.SelectedDefendants, DocumentTypeTractsForTemplateType.SelectedTractsOnly, "SuitSystem_ReleaseOfJudgment", null, true, null,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource, DefendantSource.ActiveDefendants, TractSource.ActiveTracts,
			true, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedAbstractOfJudgmentRecordingInformation),
			typeof(INeedSignDayMonthYear),
			typeof(INeedDismissDate),
			typeof(INeedSigningAttorney),
			typeof(INeedNotaryCounty),
			typeof(IVerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens),
			typeof(IVerifyThatCaseCanBeDismissed),
			typeof(IDismissalAndReleaseTemplateGenerationStep),
			typeof(IDismissCaseStep),
			typeof(ICaseEventRecordStep),
			typeof(ISendLastActionStep),
			typeof(IStatisticForNonLetterRecordStep));

		public static readonly DocumentType ReleaseOfLisPendens = new DocumentType(
			"releaseoflispendens",
			"Release Of Lis Pendens",
			"Release Of Lis Pendens",
			DocumentCategory.DismissalsAndReleases,
			new[] { SuitCaseEventType.DocumentCreated },
			9, 1000, (t, c, generateAll) => new List<Defendant>(), DocumentTypeTractsForTemplateType.SelectedTractsOnly, "SuitSystem_ReleaseOfLisPendens", null, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.ActiveDefendants, TractSource.SelectedTracts,
			true, SignatureRepresentationCategoryForMvbaAttorneys.OnlyMvbaPlaintiffs, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedFileDate),
			typeof(INeedLisPendensRecordingInformation),
			typeof(INeedSignDayMonthYear),
			typeof(INeedSigningAttorney),
			typeof(INeedNotaryCounty),
			typeof(INeedTractsToDismissOrRelease),
			typeof(IVerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens),
			typeof(IVerifyThatSuitFiledDateIsValid),
			typeof(IDismissalAndReleaseTemplateGenerationStep),
			typeof(ICaseEventRecordStep),
			typeof(IStatisticForNonLetterRecordStep));
	}
}
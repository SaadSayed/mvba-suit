using System;

using MvbaCore;
using MvbaCore.Extensions;

using SuitSystem.Core.Xpertdoc.TemplateData;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public partial class DocumentType
	{
		public static readonly DocumentType BidSheet = new DocumentType(
			"bidsheet",
			"Bid Sheet",
			"Bid Sheet",
			DocumentCategory.Sales,
			new[] { SuitCaseEventType.DocumentCreated },
			40, 1000, (t, c, generateAll) => t.SelectedDefendants, DocumentTypeTractsForTemplateType.SelectedTractsOnly, "SuitSystem_BidSheet", null, true, null,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource, DefendantSource.SelectedDefendants, TractSource.SelectedTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedSale),
			typeof(INeedOptionToIncludeWithdrawnTracts),
			typeof(INeedSelectedTractsForSale),
			typeof(INeedOptionToInclude34015ParagraphInBidSheetInformation),
			typeof(ISaleDocumentGenerationStep),
			typeof(ICaseEventRecordStepForSale),
			typeof(ISaleEventRecordStep)
			);
		public static readonly DocumentType SaleExport = new DocumentType(
			"saleexport",
			"Sale Export",
			"Sale Export",
			DocumentCategory.Sales,
			new[] { SuitCaseEventType.DocumentCreated },
			50, 1000, (t, c, generateAll) => t.SelectedDefendants, DocumentTypeTractsForTemplateType.SelectedTractsOnly, null, null, true, null,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource, DefendantSource.SelectedDefendants, TractSource.SelectedTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedSale),
			typeof(INeedSelectedTractsForSale),
			typeof(ISaleExportGenerationStep),
			typeof(ICaseEventRecordStepForSale),
			typeof(ISaleEventRecordStep)
			);
		public static readonly DocumentType BidderAcknowledgement = new DocumentType(
			"bidderacknowledgment",
			"Bidder Acknowledgment",
			"Bidder Acknowledgment",
			DocumentCategory.Sales,
			new[] { SuitCaseEventType.DocumentCreated },
			70, 1000, (t, c, generateAll) => t.SelectedDefendants, DocumentTypeTractsForTemplateType.SelectedTractsOnly, "SuitSystem_BidderAcknowledge", null, true, null,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource, DefendantSource.SelectedDefendants, TractSource.SelectedTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedSale),
			typeof(INeedSelectedTractsForSale),
			typeof(INeedOptionToInclude34015ParagraphInBidSheetInformation),
			typeof(ISaleDocumentGenerationStep),
			typeof(ICaseEventRecordStepForSale),
			typeof(ISaleEventRecordStep)
			);
		public static readonly DocumentType NoticeOfSale = new DocumentType(
			"noticeofsale",
			"Notice Of Sale",
			"Notice Of Sale",
			DocumentCategory.Sales,
			new[] { SuitCaseEventType.DocumentCreated },
			20, 1000, (t, c, generateAll) => t.SelectedDefendants, DocumentTypeTractsForTemplateType.SelectedTractsOnly, "SuitSystem_NoticeOfSale", null, true, null,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource, DefendantSource.SelectedDefendants, TractSource.SelectedTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedIssueDate),
			typeof(INeedSale),
			typeof(INeedOptionToIncludeWithdrawnTracts),
			typeof(INeedSelectedTractsForSale),
			typeof(ISaleDocumentGenerationStep),
			typeof(ICaseEventRecordStepForSale),
			typeof(ISaleEventRecordStep)
			);
		public static readonly DocumentType NoticeOfSaleCoverLetter = new DocumentType(
			"noticeofsalecoverletter",
			"Notice Of Sale Cover Letter",
			"Notice Of Sale Cover Letter",
			DocumentCategory.Sales,
			new[] { SuitCaseEventType.DocumentCreated },
			30, 1000, (t, c, generateAll) => t.SelectedDefendants, DocumentTypeTractsForTemplateType.SelectedTractsOnly, "SuitSystem_NoticeOfSaleLetter", null, true, null,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource, DefendantSource.SelectedDefendants, TractSource.SelectedTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedSale),
			typeof(INeedLetterDate),
			typeof(INeedSelectedDefendantsMaintainOrder),
			typeof(INeedSelectedAttorneys),
			typeof(ISaleDocumentGenerationStep),
			typeof(INoticeOfSaleCoverLetterCaseEventRecordStep),
			typeof(INoticeOfSaleCoverLetterSaleEventRecordStep)
			);
		public static readonly DocumentType OrderOfSale = new DocumentType(
			"orderofsale",
			"Order Of Sale",
			"Order Of Sale",
			DocumentCategory.Sales,
			new[] { SuitCaseEventType.DocumentCreated },
			10, 170, (t, c, generateAll) => t.SelectedDefendants, DocumentTypeTractsForTemplateType.SelectedTractsForOrderOfSale, "SuitSystem_OrderOfSale", null, true, null,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource, DefendantSource.SelectedDefendants, TractSource.SelectedTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedSale),
			typeof(INeedIssueDate),
			typeof(INeedOptionToIncludeWithdrawnTracts),
			typeof(INeedSelectedTractsForOrderOfSale),
			typeof(IVerifyThatCaseIsActiveOrDocumentTypeIsReleaseOfLisPendens),
			typeof(IVerifyThatCaseHasActiveDefendants),
			typeof(IVerifyThatCaseHasTracts),
			typeof(IOrderOfSaleTemplateGenerationStep),
			typeof(ICaseEventRecordStep),
			typeof(IOrderOfSaleSaleEventRecordStep),
			typeof(IStatisticForNonLetterRecordStep));
		public static readonly DocumentType SaleRecord = new DocumentType(
			"salerecord",
			"Sale Record",
			"Sale Record",
			DocumentCategory.Sales,
			new[] { SuitCaseEventType.DocumentCreated },
			80, 1000, (t, c, generateAll) => t.SelectedDefendants, DocumentTypeTractsForTemplateType.SelectedTractsOnly, "SuitSystem_SaleRecord", null, true, null,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource, DefendantSource.SelectedDefendants, TractSource.SelectedTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedSale),
			typeof(INeedOptionToIncludeWithdrawnTracts),
			typeof(INeedSelectedTractsForSale),
			typeof(ISaleDocumentGenerationStep)
			);
		public static readonly DocumentType SheriffsDeed = new DocumentType(
			"sheriffsdeed",
			"Sheriff's Deed",
			"Sheriff's Deed",
			DocumentCategory.Sales,
			new[] { SuitCaseEventType.DocumentCreated },
			60, 1000, (t, c, generateAll) => t.SelectedDefendants, DocumentTypeTractsForTemplateType.SelectedTractsOnly, "SuitSystem_SheriffDeed", null, true, null,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource, DefendantSource.SelectedDefendants, TractSource.SelectedTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedSale),
			typeof(INeedSelectedTractsForSale),
			typeof(INeedSignDayMonthYear),
            typeof(INeedOptionToInclude34015ParagraphInBidSheetInformation),
			typeof(ISaleDocumentGenerationStep),
            typeof(ISheriffDeedCaseEventRecordStep),
			typeof(ISheriffDeedSaleEventRecordStep)
			);
		public static readonly DocumentType SheriffsReturn = new DocumentType(
			"sheriffsreturn",
			"Sheriff's Return",
			"Sheriff's Return",
			DocumentCategory.Sales,
			new[] { SuitCaseEventType.DocumentCreated },
			55, 1000, (t, c, generateAll) => t.SelectedDefendants, DocumentTypeTractsForTemplateType.SelectedTractsOnly, "SuitSystem_SheriffReturn", null, true, null,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource, DefendantSource.SelectedDefendants, TractSource.SelectedTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.All, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedIssueDate),
			typeof(INeedSale),
			typeof(INeedOptionToIncludeWithdrawnTracts),
			typeof(INeedSelectedTractsForSale),
			typeof(ISaleDocumentGenerationStep),
			typeof(ICaseEventRecordStepForSale),
			typeof(ISheriffReturnSaleEventRecordStep)
			);
	}

	public class CanGenerateSaleDocument : NamedConstant<CanGenerateSaleDocument>
	{
		[DefaultKey]
		public static readonly CanGenerateSaleDocument CanGenerateDefaultDocument = new CanGenerateSaleDocument(null, templateData => Notification.Empty);
		public static readonly CanGenerateSaleDocument CanGenerateNoticeOfSaleCoverLetter = new CanGenerateSaleDocument(DocumentType.NoticeOfSaleCoverLetter, templateData => templateData.HasSelectedDefendants || templateData.HasSelectedAnswers ? Notification.Empty : Notification.ErrorFor("No recipients selected. No document was generated."));
		public static readonly CanGenerateSaleDocument CanGenerateSheriffsDeed = new CanGenerateSaleDocument(DocumentType.SheriffsDeed, templateData => templateData.HasPurchaserDeedTracts || templateData.HasReSaleDeedTracts || templateData.HasBidInTrustDeedTracts ? Notification.Empty : Notification.ErrorFor("No eligible tracts. No document was generated."));

		// ReSharper disable once SuggestBaseTypeForParameter
		private CanGenerateSaleDocument(DocumentType documentType, Func<SaleTemplateData, Notification> canGenerateDocument)
		{
			CanGenerateDocument = canGenerateDocument;
			if (!(documentType is null))
			{
				Add(documentType.Key, this);
			}
		}

		public Func<SaleTemplateData, Notification> CanGenerateDocument { get; }

		public static CanGenerateSaleDocument GetFor(DocumentType documentType)
		{
			return GetFor(documentType.Key).OrDefault();
		}
	}
}
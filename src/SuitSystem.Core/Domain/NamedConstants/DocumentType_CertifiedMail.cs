using System;

using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public partial class DocumentType
	{
		public static readonly DocumentType CertificateOfServiceWithMailingAddress = new DocumentType(
			"certificateofservicewithmailingaddress",
			"Certificate Of Service With Mailing Address",
			"Certificate Of Service With Mailing Address",
			DocumentCategory.CertifiedMail,
            Array.Empty<SuitCaseEventType>(),
			0, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_CertificateService", null, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedReference),
			typeof(INeedOptionToGenerateCertificateOfService),
			typeof(INeedSelectedDefendantsMaintainOrder),
			typeof(INeedSelectedAttorneys),
			typeof(INeedSale),
			typeof(IVerifyThatDefendantsOrAttorneysWereSelected),
			typeof(ILetterTemplateGenerationStep));
		public static readonly DocumentType CertificateOfServiceWithServiceAddress = new DocumentType(
			"certificateofservicewithserviceaddress",
			"Certificate Of Service With Service Address",
			"Certificate Of Service With Service Address",
			DocumentCategory.CertifiedMail,
            Array.Empty<SuitCaseEventType>(),
			0, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_CertificateService", null, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedReference),
			typeof(INeedOptionToGenerateCertificateOfService),
			typeof(INeedSelectedDefendantsMaintainOrder),
			typeof(INeedSelectedAttorneys),
			typeof(INeedSale),
			typeof(IVerifyThatDefendantsOrAttorneysWereSelected),
			typeof(ILetterTemplateGenerationStep));
		public static readonly DocumentType CertifiedMailCardWithMailingAddress = new DocumentType(
			"certifiedmailcardwithmailingaddress",
			"Certified Mail Card With Mailing Address",
            "Certified Mail Card With Mailing Address",
			DocumentCategory.CertifiedMail,
            Array.Empty<SuitCaseEventType>(),
			1, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_CertifiedMailCard", null, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedReference),
			typeof(INeedOptionToGenerateCertificateOfService),
			typeof(INeedSelectedDefendantsMaintainOrder),
			typeof(INeedSelectedAttorneys),
			typeof(INeedSale),
			typeof(IVerifyThatDefendantsOrAttorneysWereSelected),
			typeof(ILetterTemplateGenerationStep));

		public static readonly DocumentType CertifiedMailCardWithServiceAddress = new DocumentType(
			"certifiedmailcardwithserviceaddress",
            "Certified Mail Card With Service Address",
            "Certified Mail Card With Service Address",
			DocumentCategory.CertifiedMail,
            Array.Empty<SuitCaseEventType>(),
			3, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_CertifiedMailCard", null, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedReference),
			typeof(INeedOptionToGenerateCertificateOfService),
			typeof(INeedSelectedDefendantsMaintainOrder),
			typeof(INeedSelectedAttorneys),
			typeof(INeedSale),
			typeof(IVerifyThatDefendantsOrAttorneysWereSelected),
			typeof(ILetterTemplateGenerationStep));
		public static readonly DocumentType CertifiedMailLogWithMailingAddress = new DocumentType(
			"certifiedmaillogwithmailingaddress",
			"Certified Mail Log With Mailing Address",
			"Certified Mail Log With Mailing Address",
			DocumentCategory.CertifiedMail,
            Array.Empty<SuitCaseEventType>(),
			2, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_CertifiedMailLog", CertifiedMailCardWithMailingAddress, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedReference),
			typeof(INeedOptionToGenerateCertificateOfService),
			typeof(INeedSelectedDefendantsMaintainOrder),
			typeof(INeedSelectedAttorneys),
			typeof(INeedSale),
			typeof(IVerifyThatDefendantsOrAttorneysWereSelected),
			typeof(ILetterTemplateGenerationStep));
		public static readonly DocumentType CertifiedMailLogWithServiceAddress = new DocumentType(
			"certifiedmaillogwithserviceaddress",
			"Certified Mail Log With Service Address",
			"Certified Mail Log With Service Address",
			DocumentCategory.CertifiedMail,
            Array.Empty<SuitCaseEventType>(),
			4, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_CertifiedMailLog", CertifiedMailCardWithServiceAddress, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedReference),
			typeof(INeedOptionToGenerateCertificateOfService),
			typeof(INeedSelectedDefendantsMaintainOrder),
			typeof(INeedSelectedAttorneys),
			typeof(INeedSale),
			typeof(IVerifyThatDefendantsOrAttorneysWereSelected),
			typeof(ILetterTemplateGenerationStep));
	}
}
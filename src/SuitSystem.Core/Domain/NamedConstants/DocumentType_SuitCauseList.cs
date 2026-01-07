using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public partial class DocumentType
	{
		public static readonly DocumentType CauseList = new DocumentType(
			"causelist",
			"Cause List",
			"Cause List",
			DocumentCategory.CauseList,
			new[] { SuitCaseEventType.DocumentCreated },
			1, 1000, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_CauseList", null, true, null,
			TaxRecordSource.TractTaxRecordsSourceOnly, DefendantSource.SelectedDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedCauseListControlNumber),
			typeof(INeedIncludeAccountNumbers),
			typeof(ICauseListTemplateGenerationStep),
			typeof(IUpdateCauseListControlNumberStep),
			typeof(ICaseEventRecordForCauseListStep));
	}
}
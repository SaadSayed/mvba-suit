using SuitSystem.Core.Xpertdoc.TemplateSteps;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public partial class DocumentType
	{
		public static readonly DocumentType SetList = new DocumentType(
			"setlist",
			"Set List",
			"Set List",
			DocumentCategory.SetList,
			new[] { SuitCaseEventType.DocumentCreated },
			2, 230, null, DocumentTypeTractsForTemplateType.NoUserSelectedTracts, "SuitSystem_SetList", null, true, null,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource, DefendantSource.ActiveDefendants, TractSource.ActiveTracts,
			false, SignatureRepresentationCategoryForMvbaAttorneys.AllMultiCase, SignatureRepresentationCategoryForNonMvbaAttorneys.All,
			typeof(INeedIncludeAccountNumbers),
			typeof(ISetListTemplateGenerationStep),
			typeof(ICaseEventRecordForSetListStep),
			typeof(ISettingEventRecordForSetListStep));
	}
}
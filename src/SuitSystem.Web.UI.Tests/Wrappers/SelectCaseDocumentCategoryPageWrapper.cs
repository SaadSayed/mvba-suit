using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SelectCaseDocumentCategoryPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly SuitCaseDetailPageWrapper _suitCaseDetailPageWrapper;

		public SelectCaseDocumentCategoryPageWrapper(IPageWrapper pageWrapper, SuitCaseDetailPageWrapper suitCaseDetailPageWrapper)
		{
			_suitCaseDetailPageWrapper = suitCaseDetailPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public CauseListSelectDocumentsPageWrapper CauseList()
		{
			PickDocumentCategory(DocumentCategory.CauseList);
			return new CauseListSelectDocumentsPageWrapper(this, _suitCaseDetailPageWrapper);
		}

		public DismissalsAndReleasesSelectDocumentsPageWrapper DismissalsAndReleases()
		{
			PickDocumentCategory(DocumentCategory.DismissalsAndReleases);
			return new DismissalsAndReleasesSelectDocumentsPageWrapper(this, _suitCaseDetailPageWrapper);
		}

		public JudgmentSelectDocumentsPageWrapper Judgment()
		{
			PickDocumentCategory(DocumentCategory.Judgments);
			return new JudgmentSelectDocumentsPageWrapper(this, _suitCaseDetailPageWrapper);
		}

		public SuitMiscellaneousSelectDocumentsPageWrapper Miscellaneous()
		{
			PickDocumentCategory(DocumentCategory.Miscellaneous);
			return new SuitMiscellaneousSelectDocumentsPageWrapper(this, _suitCaseDetailPageWrapper);
		}

		public SuitCaseSelectDocumentsNewPageWrapper NewCase()
		{
			PickDocumentCategory(DocumentCategory.NewCases);
			return new SuitCaseSelectDocumentsNewPageWrapper(this, _suitCaseDetailPageWrapper);
		}

		private void PickDocumentCategory(DocumentCategory documentCategory)
		{
			this.UiState(x => x.WaitForSpinnerToHide());
			this.UiState(x => x.DropDownListWithId("documentCategory").Select(documentCategory.Description),
				x => x.WaitUntil(z => z.CheckBoxWithNameAndDataAttribute("documentTypes", "value", documentCategory.Documents.First(y => y.DisplayOnWeb).Key)
					.IsVisible().IsTrue, errorMessage:"wait for " + documentCategory.Description + " options to exist"));
		}

		public PreSuitLetterSelectDocumentsPageWrapper PreSuitLetter()
		{
			PickDocumentCategory(DocumentCategory.PreSuitLetters);
			return new PreSuitLetterSelectDocumentsPageWrapper(this, _suitCaseDetailPageWrapper);
		}
	}
}
using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class DocumentGenerationResultsPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly SuitCaseDetailPageWrapper _suitCaseDetailPageWrapper;

		public DocumentGenerationResultsPageWrapper(IPageWrapper pageWrapper, SuitCaseDetailPageWrapper suitCaseDetailPageWrapper)
		{
			_suitCaseDetailPageWrapper = suitCaseDetailPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public SuitCaseDetailPageWrapper ReturnToCase()
		{
			this.UiState(x => x.NavigationControlWithText(" Case").ClickAndWaitForAngular());
			// this.UiState(x => x.WaitForSpinnerToHide());
			return _suitCaseDetailPageWrapper;
		}

		public SelectCaseDocumentCategoryPageWrapper SelectDocuments()
		{
			this.UiState(x => x.NavigationControlWithText("Select Documents").ClickAndWaitForAngular());
			return new SelectCaseDocumentCategoryPageWrapper(this, _suitCaseDetailPageWrapper);
		}
	}
}
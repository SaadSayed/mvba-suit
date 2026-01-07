using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class CauseListDocumentDetailsPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly SuitCaseDetailPageWrapper _suitCaseDetailPageWrapper;

		public CauseListDocumentDetailsPageWrapper(IPageWrapper pageWrapper, SuitCaseDetailPageWrapper suitCaseDetailPageWrapper)
		{
			_suitCaseDetailPageWrapper = suitCaseDetailPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public DocumentGenerationResultsPageWrapper Generate(string expectedResult = "Success")
		{
			this.UiState(x => x.NavigationControlWithId("btnGenerate").ClickAndWaitForAngular());
			return new DocumentGenerationResultsPageWrapper(this, _suitCaseDetailPageWrapper);
		}
	}
}
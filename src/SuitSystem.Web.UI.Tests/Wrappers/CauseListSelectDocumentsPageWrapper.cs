using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class CauseListSelectDocumentsPageWrapper : IDocumentSelectionPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly SuitCaseDetailPageWrapper _suitCaseDetailPageWrapper;

		public CauseListSelectDocumentsPageWrapper(IPageWrapper pageWrapper, SuitCaseDetailPageWrapper suitCaseDetailPageWrapper)
		{
			_suitCaseDetailPageWrapper = suitCaseDetailPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public CauseListDocumentDetailsPageWrapper Continue()
		{
			this.UiState(x => x.NavigationControlWithText("Continue").ClickAndWaitForAngular());
			return new CauseListDocumentDetailsPageWrapper(this, _suitCaseDetailPageWrapper);
		}
	}
}
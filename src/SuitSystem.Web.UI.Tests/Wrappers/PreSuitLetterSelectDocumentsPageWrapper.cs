using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class PreSuitLetterSelectDocumentsPageWrapper : IDocumentSelectionPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly SuitCaseDetailPageWrapper _suitCaseDetailPageWrapper;

		public PreSuitLetterSelectDocumentsPageWrapper(IPageWrapper pageWrapper, SuitCaseDetailPageWrapper suitCaseDetailPageWrapper)
		{
			_suitCaseDetailPageWrapper = suitCaseDetailPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public PreSuitLetterDocumentDetailsPageWrapper Continue()
		{
			this.UiState(x => x.NavigationControlWithText("Continue").ClickAndWaitForAngular());
			return new PreSuitLetterDocumentDetailsPageWrapper(this, _suitCaseDetailPageWrapper);
		}
	}
}
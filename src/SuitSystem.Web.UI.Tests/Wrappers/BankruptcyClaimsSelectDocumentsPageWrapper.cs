using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class BankruptcyClaimsSelectDocumentsPageWrapper : IDocumentSelectionPageWrapper
	{
		private readonly BankruptcyCaseDetailsPageWrapper _bankruptcyCaseDetailsPageWrapper;
		private readonly IBrowserContext _browserContext;

		public BankruptcyClaimsSelectDocumentsPageWrapper(IPageWrapper pageWrapper, BankruptcyCaseDetailsPageWrapper bankruptcyCaseDetailsPageWrapper)
		{
			_bankruptcyCaseDetailsPageWrapper = bankruptcyCaseDetailsPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public ClaimsDocumentDetailsPageWrapper Continue()
		{
			this.UiState(x => x.NavigationControlWithText("Continue").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return new ClaimsDocumentDetailsPageWrapper(this, _bankruptcyCaseDetailsPageWrapper);
		}
	}
}
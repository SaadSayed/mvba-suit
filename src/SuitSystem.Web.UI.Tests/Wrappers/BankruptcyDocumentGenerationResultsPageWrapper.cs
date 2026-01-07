using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class BankruptcyDocumentGenerationResultsPageWrapper : IPageWrapper
	{
		private readonly BankruptcyCaseDetailsPageWrapper _bankruptcyCaseDetailsPageWrapper;
		private readonly IBrowserContext _browserContext;

		public BankruptcyDocumentGenerationResultsPageWrapper(IPageWrapper pageWrapper, BankruptcyCaseDetailsPageWrapper bankruptcyCaseDetailsPageWrapper)
		{
			_bankruptcyCaseDetailsPageWrapper = bankruptcyCaseDetailsPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public BankruptcyCaseDetailsPageWrapper ReturnToCase()
		{
			const string text = "Return to Bankruptcy";
			this.UiState("click: "+text,
				x => x.NavigationControlWithId("btnReturnToBankruptcy").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return _bankruptcyCaseDetailsPageWrapper;
		}

		public SelectBankruptcyCaseDocumentCategoryPageWrapper SelectDocuments()
		{
			const string text = "Select Documents";
			this.UiState("click: "+text,
				x => x.NavigationControlWithText(text).ClickAndWaitForAngular());
			return new SelectBankruptcyCaseDocumentCategoryPageWrapper(this, _bankruptcyCaseDetailsPageWrapper);
		}
	}
}
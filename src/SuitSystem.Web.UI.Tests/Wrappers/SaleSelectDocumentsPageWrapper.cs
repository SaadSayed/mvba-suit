using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SaleSelectDocumentsPageWrapper : IDocumentSelectionPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly SaleWorkingSetPageWrapper _saleWorkingSetPageWrapper;

		public SaleSelectDocumentsPageWrapper(IPageWrapper pageWrapper, SaleWorkingSetPageWrapper saleWorkingSetPageWrapper)
		{
			_saleWorkingSetPageWrapper = saleWorkingSetPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public SaleDocumentDetailsPageWrapper Continue()
		{
			this.UiState(x => x.NavigationControlWithText("Continue").ClickAndWaitForAngular());
			return new SaleDocumentDetailsPageWrapper(this, _saleWorkingSetPageWrapper);
		}
	}
}
using FluentBrowserAutomation;

using JetBrains.Annotations;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	[UsedImplicitly]
	public class SaleDocumentGenerationResultsPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly SaleWorkingSetPageWrapper _saleWorkingSetPageWrapper;

		public SaleDocumentGenerationResultsPageWrapper(IPageWrapper pageWrapper, SaleWorkingSetPageWrapper saleWorkingSetPageWrapper)
		{
			_saleWorkingSetPageWrapper = saleWorkingSetPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public SaleWorkingSetPageWrapper ReturnToSale()
		{
			this.UiState(x => x.NavigationControlWithText(" Sale").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return _saleWorkingSetPageWrapper;
		}

		public SelectSaleDocumentCategoryPageWrapper SelectDocuments()
		{
			this.UiState(x => x.NavigationControlWithText("Select Documents").ClickAndWaitForAngular());
			return new SelectSaleDocumentCategoryPageWrapper(this, _saleWorkingSetPageWrapper);
		}
	}
}
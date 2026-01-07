using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SaleDocumentDetailsPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly SaleWorkingSetPageWrapper _saleWorkingSetPageWrapper;

		public SaleDocumentDetailsPageWrapper(IPageWrapper pageWrapper, SaleWorkingSetPageWrapper saleWorkingSetPageWrapper)
		{
			_saleWorkingSetPageWrapper = saleWorkingSetPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public SaleDocumentGenerationResultsPageWrapper Generate(string expectedResult = "Success")
		{
			new GenerateDocumentProcessWrapper(this).Generate2(expectedResult);
			return new SaleDocumentGenerationResultsPageWrapper(this, _saleWorkingSetPageWrapper);
		}
	}
}
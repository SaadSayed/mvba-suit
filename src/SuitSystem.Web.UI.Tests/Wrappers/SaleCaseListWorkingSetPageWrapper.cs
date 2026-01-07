using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SaleCaseListWorkingSetPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public SaleCaseListWorkingSetPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;
	}
}
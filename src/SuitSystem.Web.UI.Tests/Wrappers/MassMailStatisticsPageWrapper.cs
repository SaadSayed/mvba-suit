using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class MassMailStatisticsPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public MassMailStatisticsPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;
	}
}
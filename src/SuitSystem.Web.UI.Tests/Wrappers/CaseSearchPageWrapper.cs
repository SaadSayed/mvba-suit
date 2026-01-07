using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class CaseSearchPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public CaseSearchPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		// ReSharper disable once MemberCanBeMadeStatic.Global
		public SuitCaseNewPageWrapper CreateNewCase()
		{
			return Start.WithANewSuit_click_Create_Case();
		}
	}
}
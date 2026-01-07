using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class WorkingSetNewPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public WorkingSetNewPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public SuitCaseDetailPageWrapper Save_Setting()
		{
			this.UiState(x => x.ButtonWithText("Add").ClickAndWaitForAngular(),
				x => x.WaitUntil(y => !(y.get_success_message_angular("Setting was successfully saved.") is null), errorMessage:"wait for success message", secondsToWait:30)
				);
			return new SuitCaseDetailPageWrapper(this);
		}
	}
}
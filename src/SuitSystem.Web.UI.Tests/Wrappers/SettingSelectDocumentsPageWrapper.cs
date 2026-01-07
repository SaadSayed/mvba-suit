using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SettingSelectDocumentsPageWrapper : IDocumentSelectionPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly SettingWorkingSetWrapper _settingWorkingSetWrapper;

		public SettingSelectDocumentsPageWrapper(IPageWrapper pageWrapper, SettingWorkingSetWrapper settingWorkingSetWrapper)
		{
			_settingWorkingSetWrapper = settingWorkingSetWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public SettingDocumentDetailsPageWrapper Continue()
		{
			this.UiState(x => x.NavigationControlWithText("Continue").ClickAndWaitForAngular());
			return new SettingDocumentDetailsPageWrapper(this, _settingWorkingSetWrapper);
		}
	}
}
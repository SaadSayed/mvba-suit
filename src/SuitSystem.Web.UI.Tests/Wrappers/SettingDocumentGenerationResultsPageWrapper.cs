using FluentBrowserAutomation;

using JetBrains.Annotations;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	[UsedImplicitly]
	public class SettingDocumentGenerationResultsPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly SettingWorkingSetWrapper _settingWorkingSetWrapper;

		public SettingDocumentGenerationResultsPageWrapper(IPageWrapper pageWrapper, SettingWorkingSetWrapper settingWorkingSetWrapper)
		{
			_settingWorkingSetWrapper = settingWorkingSetWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public SettingWorkingSetWrapper ReturnToSetting()
		{
			this.UiState(x => x.NavigationControlWithText("Return to Setting").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return _settingWorkingSetWrapper;
		}

		public SelectSettingDocumentCategoryPageWrapper SelectDocuments()
		{
			this.UiState(x => x.NavigationControlWithText("Select Documents").ClickAndWaitForAngular());
			return new SelectSettingDocumentCategoryPageWrapper(this, _settingWorkingSetWrapper);
		}
	}
}
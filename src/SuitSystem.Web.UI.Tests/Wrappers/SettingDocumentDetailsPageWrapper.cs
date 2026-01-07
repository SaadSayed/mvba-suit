using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SettingDocumentDetailsPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly SettingWorkingSetWrapper _settingWorkingSetWrapper;

		public SettingDocumentDetailsPageWrapper(IPageWrapper pageWrapper, SettingWorkingSetWrapper settingWorkingSetWrapper)
		{
			_settingWorkingSetWrapper = settingWorkingSetWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public SettingDocumentDetailsPageWrapper Generate()
		{
			const string expectedResult = "Document(s) will be created in";

			this.UiState("generate document, expect " + expectedResult,
				x => x.NavigationControlWithId("btnGenerate").ClickAndWaitForAngular(),
				x => x.WaitUntil(y => y.TableWithId("documentGenerationResults").IsVisible().IsTrue, errorMessage: "waiting for document generation results to appear", secondsToWait: 30),
				x => x.is_on_page_with_title(""),
				x =>
				{
					x.TableWithId("documentGenerationResults")
						.Rows().First()
						.CellWithIndex(2).Text().Contains(expectedResult).ShouldBeTrue();
				});
			return this;
		}

		public SettingWorkingSetWrapper ReturnToSetting()
		{
			this.UiState(x => x.NavigationControlWithText(" Setting").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return _settingWorkingSetWrapper;
		}
	}
}
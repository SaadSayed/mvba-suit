using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class JudgmentActionsWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public JudgmentActionsWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public JudgmentActionsWrapper PostJudgments()
		{
			this.UiState(x => x.ButtonWithText("Post Judgments").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return this;
		}

		public JudgmentActionsWrapper ReinstateCases()
		{
			this.UiState(x => x.ButtonWithText("Reinstate Cases").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return this;
		}

		public JudgmentActionsWrapper RemoveCasesFromSetting()
		{
			this.UiState(x => x.ButtonWithText("Remove Cases").ClickAndWaitForAngular(),
				x => x.RadioOptionWithNameAndValue("removeCase", "delete").ClickAndWaitForAngular(),
				x => x.ButtonWithText("Remove").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return this;
		}

		public SettingWorkingSetWrapper ReturnToSetting()
		{
			this.UiState(x => x.NavigationControlWithText("Setting").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return new SettingWorkingSetWrapper(this);
		}

		public JudgmentActionsWrapper SelectAll()
		{
			this.UiState(x => x.InputWithId("selectAll_cases").CheckIt());
			return this;
		}

		public JudgmentActionsWrapper WithdrawCasesFromSetting()
		{
			this.UiState(x => x.ButtonWithText("Remove Cases").ClickAndWaitForAngular(),
				x => x.ButtonWithText("Remove").ClickAndWaitForAngular());
			return this;
		}
	}
}
using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SettingWorkingSetWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public SettingWorkingSetWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public SettingWorkingSetWrapper Delete()
		{
			this.UiState(x => Controls.DeleteSetting(x).Click(),
				x => new YesNoModalWrapper(this, "deleteModal").ClickYes(),
				x => x.get_delete_success_message_angular<Setting>(),
				x => x.is_on_Home_page());
			return this;
		}

	    public JudgmentActionsWrapper NavigateToPostJudgmentsPage()
		{
			this.UiState(x => Controls.PostJudgments(x).Click());
			this.UiState(x => x.WaitForSpinnerToHide());
			return new JudgmentActionsWrapper(this);
		}

		public JudgmentActionsWrapper NavigateToReinstateCasesPage()
		{
			this.UiState(x => x.LinkWithId("reinstate_cases").ClickAndWaitForAngular());
			return new JudgmentActionsWrapper(this);
		}

		public JudgmentActionsWrapper NavigateToRemoveFromSettingsPage()
		{
			this.UiState(x => Controls.RemoveCases(x).Click());
			return new JudgmentActionsWrapper(this);
		}

		public SettingHistoryPageWrapper NavigateToSettingHistory()
		{
			this.UiState(x => Controls.History(x).Click());
			this.UiState(x => x.WaitForSpinnerToHide());
			return new SettingHistoryPageWrapper(this);
		}

		public SettingWorkingSetWrapper Save()
		{
			this.UiState(x => Controls.Save(x).Click());
			return this;
		}

		public SelectSettingDocumentCategoryPageWrapper SelectDocuments()
		{
			this.UiState(x => Controls.SelectDocuments(x).Click());
			return new SelectSettingDocumentCategoryPageWrapper(this, this);
        }

        public SortSettingWorkingSetCasesWrapper SortCases()
        {
            this.UiState(x => Controls.SortCases(x).ClickAndWait(y => SortSettingWorkingSetCasesWrapper.Controls.SelectSortEntitiesDiv(y).IsVisible().IsTrue));
            return new SortSettingWorkingSetCasesWrapper(this);
        }

        public static class Controls
        {
            public static AngularNavigationControlWrapper RemoveCases(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("Remove Cases"));
            }
            public static AngularNavigationControlWrapper PostJudgments(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("Post Judgments"));
            }
            public static AngularNavigationControlWrapper DeleteSetting(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithText("Delete Setting"));
            }

            public static AngularNavigationControlWrapper History(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkHistory"));
            }
            public static AngularNavigationControlWrapper Save(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Save"));
            }
            public static AngularNavigationControlWrapper SelectDocuments(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Select Documents"));
            }
            public static AngularNavigationControlWrapper SortCases(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnkSortCases"));
            }
        }
    }
}
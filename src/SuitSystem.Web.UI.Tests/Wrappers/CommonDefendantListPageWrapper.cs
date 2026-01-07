using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class CommonDefendantListPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public CommonDefendantListPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public CommonDefendantNewPageWrapper AddNew()
		{
			this.UiState(x => Controls.New(x).Click());
			return new CommonDefendantNewPageWrapper(this);
		}

		public CommonDefendantListPageWrapper DeleteChecked()
		{
			this.UiState(x => Controls.DeleteChecked(x).Click(),
				x => Controls.DeleteAreYouSure(this).ClickYes(),
				// x => x.get_success_message_angular(),
				x => x.is_on_List_page("Common Defendant List"));
			return new CommonDefendantListPageWrapper(this);
		}

        public static class Controls
        {
            public static AngularNavigationControlWrapper DeleteChecked(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithText("Delete Checked"));
            }
            public static AngularNavigationControlWrapper New(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnkAddNew"));
            }
            public static AngularNavigationControlWrapper DownloadLabels(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithText("Download Labels"));
            }

            public static YesNoModalWrapper DeleteAreYouSure(IPageWrapper x)
            {
                return new YesNoModalWrapper(x, "deleteModal_btnDelete");
            }
        }
	}
}
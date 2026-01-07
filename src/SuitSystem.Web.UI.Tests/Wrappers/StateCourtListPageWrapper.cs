using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class StateCourtListPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public StateCourtListPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public StateCourtNewPageWrapper AddNew()
		{
			this.UiState(x => Controls.New(x).ClickAndWait(y => StateCourtNewPageWrapper.Controls.Counties(y).HasOption("Travis")));
			return new StateCourtNewPageWrapper(this);
		}

		public StateCourtListPageWrapper DeleteChecked()
		{
			this.UiState(x => Controls.DeleteChecked(x).Click(),
				x => new YesNoModalWrapper(this, "deleteModal_btnDelete").ClickYes(),
				x => x.get_success_message_angular(DeleteMultipleStateCourtsByIdAngular.StateCourtsDeletedMessage),
				x => x.is_on_List_page("State Court List"));
			return new StateCourtListPageWrapper(this);
		}

		public StateCourtCountListPageWrapper EditStateCourtWithId(int id)
		{
			this.UiState(x => x.ListWithId("lstStateCourts").Rows().First(y => y.Element.GetAttribute("data-link").EndsWith("/" + id)).ClickAndWaitForAngular());
			return new StateCourtCountListPageWrapper(this);
		}

		public StateCourtCountListPageWrapper EditStateCourtWithName(string stateCourtName)
		{
			this.UiState(x => x.LinkWithId("stateCourt_" + stateCourtName.Replace(" ", "")).ClickAndWaitForAngular());
			return new StateCourtCountListPageWrapper(this);
		}

        public class Controls
        {
            public static AngularNavigationControlWrapper New(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnkAddNew"));
            }
            public static AngularNavigationControlWrapper DeleteChecked(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithText("Delete Checked"));
            }
        }
	}
}
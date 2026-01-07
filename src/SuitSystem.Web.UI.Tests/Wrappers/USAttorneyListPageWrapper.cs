using FluentBrowserAutomation;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class USAttorneyListPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public USAttorneyListPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public USAttorneyNewPageWrapper AddNew()
		{
			this.UiState(x => x.NavigationControlWithId("lnkAddNew").ClickAndWaitForAngular());
			return new USAttorneyNewPageWrapper(this);
		}

		public USAttorneyListPageWrapper DeleteChecked()
		{
			this.UiState(x => x.ButtonWithText("Delete Checked").ClickAndWaitForAngular());
			new YesNoModalWrapper(this, "deleteModal_btnDelete").ClickYes();
			this.UiState(
				x => x.get_success_message_angular(DeleteMultipleUSAttorneysByIdAngular.USAttorneysDeletedMessage),
				x => x.is_on_List_page("U.S. Attorney List"));
			return new USAttorneyListPageWrapper(this);
		}
	}
}
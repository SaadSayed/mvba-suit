using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class CommonServicePartyListPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public CommonServicePartyListPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public CommonServicePartyNewPageWrapper AddNew()
		{
			this.UiState(
				x => x.NavigationControlWithId("lnkAddNew").ClickAndWaitForAngular(),
				x => x.WaitForSpinnerToHide()
			);
			this.UiState(x => x.WaitUntil(y => y.ButtonWithText("Save").IsVisible().IsTrue, errorMessage:"wait for save button to display"));
			this.UiState(x => x.WaitUntil(y => y.DropDownListWithLabel("Country:").Options.Any(), errorMessage:" wait for country ddl to populate"));

			return new CommonServicePartyNewPageWrapper(this);
		}

		public CommonServicePartyListPageWrapper DeleteChecked()
		{
			this.UiState(x => x.ButtonWithText("Delete Checked").ClickAndWaitForAngular());
			new YesNoModalWrapper(this, "deleteModal_btnDelete").ClickYes();
			this.UiState(
				x => x.get_success_message_angular(DeleteMultipleCommonServicePartiesByIdAngular.CommonServicePartiesDeletedMessage),
				x => x.is_on_List_page("Common Service Party List"));
			return new CommonServicePartyListPageWrapper(this);
		}
	}
}
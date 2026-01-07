using FluentBrowserAutomation;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class CoPlaintiffTypeListPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public CoPlaintiffTypeListPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public CoPlaintiffTypeNewPageWrapper AddNew()
		{
			this.UiState(x => x.NavigationControlWithId("lnkAddNew").ClickAndWaitForAngular());
			return new CoPlaintiffTypeNewPageWrapper(this);
		}

		public CoPlaintiffTypeListPageWrapper DeleteChecked()
		{
			this.UiState(x => x.ButtonWithText("Delete Checked").ClickAndWaitForAngular(),
				x => new YesNoModalWrapper(this, "deleteModal_btnDelete").ClickYes(),
				x => x.get_success_message_angular(DeleteMultipleCoPlaintiffTypesByIdAngular.CoPlaintiffTypesDeletedMessage),
				x => x.is_on_List_page("Co-Plaintiff Type List"));
			return new CoPlaintiffTypeListPageWrapper(this);
		}

        public class Controls
        {
            public static AngularNavigationControlWrapper New(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnkAddNew"));
            }
        }
	}
}
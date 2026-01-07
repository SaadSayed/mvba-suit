using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class USAttorneyEditPageWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public USAttorneyEditPageWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public USAttorneyListPageWrapper Delete()
        {
            this.UiState(x => x.ButtonWithText("Delete").ClickAndWaitForAngular());
            new YesNoModalWrapper(this, "deleteModal_btnDelete").ClickYes();
            this.UiState(
                x => x.get_delete_success_message_angular<USAttorney>(),
                x => x.is_on_List_page("U.S. Attorney List"));
            return new USAttorneyListPageWrapper(this);
        }

        public USAttorneyListPageWrapper ReturnToUSAttorneysList()
        {
            this.UiState(x => x.LinkWithText("U.S. Attorney List").ClickAndWaitForAngular());
            return new USAttorneyListPageWrapper(this);
        }

        public USAttorneyEditPageWrapper Save()
        {
            new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<USAttorney>();

            return new USAttorneyEditPageWrapper(this);
        }
    }
}
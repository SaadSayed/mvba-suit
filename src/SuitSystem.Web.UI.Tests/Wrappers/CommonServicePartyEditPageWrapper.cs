using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class CommonServicePartyEditPageWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public CommonServicePartyEditPageWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public CommonServicePartyListPageWrapper Delete()
        {
            this.UiState(x => x.ButtonWithText("Delete").ClickAndWaitForAngular());
            new YesNoModalWrapper(this, "deleteModal_btnDelete").ClickYes();
            this.UiState(
                x => x.get_delete_success_message_angular<CommonServiceParty>(),
                x => x.is_on_List_page("Common Service Party List"));
            return new CommonServicePartyListPageWrapper(this);
        }

        public CommonServicePartyListPageWrapper ReturnToCommonServicePartyList()
        {
            this.UiState(x => x.LinkWithText("Common Service Party List").ClickAndWaitForAngular());
            return new CommonServicePartyListPageWrapper(this);
        }

        public CommonServicePartyEditPageWrapper Save()
        {
            new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<CommonServiceParty>();

            return new CommonServicePartyEditPageWrapper(this);
        }
    }
}
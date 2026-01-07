using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class CoPlaintiffTypeEditPageWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public CoPlaintiffTypeEditPageWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public CoPlaintiffTypeListPageWrapper Delete()
        {
            this.UiState(x => x.ButtonWithText("Delete").ClickAndWaitForAngular(),
                x => new YesNoModalWrapper(this, "deleteModal_btnDelete").ClickYes(),
                x => x.get_delete_success_message_angular<CoPlaintiffType>(),
                x => x.is_on_List_page("Co-Plaintiff Type List"));
            return new CoPlaintiffTypeListPageWrapper(this);
        }

        public CoPlaintiffTypeListPageWrapper ReturnToCoPlaintiffTypesList()
        {
            this.UiState(x => x.LinkWithText("Co-Plaintiff Type List").ClickAndWaitForAngular());
            this.UiState(x => x.WaitForPendingRequests());
            this.UiState(x => x.WaitForSpinnerToHide());
            return new CoPlaintiffTypeListPageWrapper(this);
        }

        public CoPlaintiffTypeEditPageWrapper Save()
        {
            new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<CoPlaintiffType>();

            return new CoPlaintiffTypeEditPageWrapper(this);
        }
    }
}
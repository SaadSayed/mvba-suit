using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers.Modals
{
    public class DeactivateCaseModalWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public DeactivateCaseModalWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public SuitTractEditPageWrapper ClickNo()
        {
            this.UiState("click no",
                x => x.click_the__No__button());
            return new SuitTractEditPageWrapper(new SuitCaseDetailPageWrapper(this), this);
        }

        public SuitCaseDetailPageWrapper ClickYes()
        {
            this.UiState("click yes, verify track was deactivated and back on case page",
                x => x.click_the__Yes__button(),
                x => x.get_success_message_angular("Tract was successfully deactivated"),
                x => x.is_on_Detail_page<Case>());
            return new SuitCaseDetailPageWrapper(this);
        }

        public SuitCaseDetailPageWrapper ReturnToCase()
        {
            this.UiState(x => x.NavigationControlWithId("btnReturnToCase").ClickAndWaitForAngular());
            return new SuitCaseDetailPageWrapper(this);
        }
    }
}
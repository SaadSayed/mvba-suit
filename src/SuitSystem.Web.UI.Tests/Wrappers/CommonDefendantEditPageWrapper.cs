using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class CommonDefendantEditPageWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public CommonDefendantEditPageWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public CommonDefendantListPageWrapper Delete()
        {
            this.UiState(x => Controls.Delete(x).Click(),
                x => new YesNoModalWrapper(this, "deleteModal_btnDelete").ClickYes(),
                x => x.get_delete_success_message_angular<CommonDefendant>(),
                x => x.is_on_List_page("Common Defendant List"));
            return new CommonDefendantListPageWrapper(this);
        }

        public CommonDefendantListPageWrapper ReturnToCommonDefendantsList()
        {
            this.UiState(x => Controls.CommonDefendantList(x).Click());
            return new CommonDefendantListPageWrapper(this);
        }

        public CommonDefendantEditPageWrapper Save()
        {
            new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<CommonDefendant>();

            return new CommonDefendantEditPageWrapper(this);
        }

        public class Controls
        {
            public static AngularNavigationControlWrapper Delete(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnDelete"));
            }
            public static AngularNavigationControlWrapper CommonDefendantList(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("Common Defendant List"));
            }
        }
    }
}
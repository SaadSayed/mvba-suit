using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class LegalDocumentEditPageWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public LegalDocumentEditPageWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public LegalDocumentListPageWrapper Delete()
        {
            this.UiState(x => x.ButtonWithText("Delete").ClickAndWaitForAngular(),
                x => new YesNoModalWrapper(this, "deleteModal").ClickYes(),
                x => x.get_delete_success_message_angular<LegalDocument>(),
                x => x.is_on_List_page("Legal Documents"));
            return new LegalDocumentListPageWrapper(this);
        }

        public LegalDocumentListPageWrapper ReturnToLegalDocumentList()
        {
            this.UiState(x => x.LinkWithText("Legal Document List").ClickAndWaitForAngular());
            return new LegalDocumentListPageWrapper(this);
        }

        public LegalDocumentEditPageWrapper Save()
        {
            new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<LegalDocument>();

            return new LegalDocumentEditPageWrapper(this);
        }

        public LegalDocumentEditPageWrapper ReturnToLegalDocument()
        {
            this.UiState(x => x.NavigationControlWithId("lnkLevel2").ClickAndWaitForAngular());
            return new LegalDocumentEditPageWrapper(this);
        }

        public class Controls
        {
            public static AngularNavigationControlWrapper Save(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithText("Save"));
            }
            public static RadioOptionWrapper FilingTypeInitial(IBrowserContext x)
            {
                return x.RadioOptionWithId("filingTypeInitial");
            }
            public static AngularNavigationControlWrapper ConfigureInitialFiling(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("btnConfigureInitialFiling"));
            }
        }
    }
}
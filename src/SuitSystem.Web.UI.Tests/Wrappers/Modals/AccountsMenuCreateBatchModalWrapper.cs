using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers.Modals
{
    public class AccountsMenuCreateBatchModalWrapper : DoPageWrapper<AccountsMenuCreateBatchModalWrapper.PageDoActionWrapper, AccountsMenuCreateBatchModalWrapper>
    {
        public AccountsMenuCreateBatchModalWrapper(IPageWrapper pageWrapper)
            : base(pageWrapper.BrowserContext)
        {
        }

        public void CreateBatch(string batchName, string description = null)
        {
            this.UiState(x => x.WaitUntil(y => Controls.Name(y).Exists().IsTrue));
            this.UiState(x => x.WaitUntil(y => Controls.Description(y).Exists().IsTrue));
            this.UiState(x => x.WaitUntil(y => Controls.Create(y).Exists().IsTrue));
            Do(x => x.Name.SetTo(batchName));
            if (!string.IsNullOrEmpty(description))
            {
                Do(x => x.Description.SetTo(description));
            }

            Do(
                x => x.Create.Click()
            );
            this.UiState(x => x.WaitUntil(y =>
            {
                y.get_success_message_angular("Batch was successfully created.");
                return y.DivWithId("addBatchModal").IsVisible().IsFalse;
            }));

        }

        public class PageDoActionWrapper : DoActionWrapperBase
        {
            public TextBoxWrapper Name => Controls.Name(BrowserContext);
            public TextBoxWrapper Description => Controls.Description(BrowserContext);
            public AngularNavigationControlWrapper Create => Controls.Create(BrowserContext);

        }

        public class Controls
        {
            public static TextBoxWrapper Name(IBrowserContext x)
            {
                return x.TextBoxWithId("addNewBatchName");
            }
            public static TextBoxWrapper Description(IBrowserContext x)
            {
                return x.TextBoxWithId("addBatchDescription");
            }
            public static AngularNavigationControlWrapper Create(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithText("Create"));
            }
        }
    }
}
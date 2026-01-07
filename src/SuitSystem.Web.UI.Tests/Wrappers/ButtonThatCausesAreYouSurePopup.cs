using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class ButtonThatCausesAreYouSurePopup
    {
        private readonly INavigationControl _navigationControl;

        [System.Diagnostics.DebuggerStepThrough]
        public ButtonThatCausesAreYouSurePopup(
            INavigationControl navigationControl)
        {
            _navigationControl = navigationControl;
        }

        public void ClickAndConfirm()
        {
            _navigationControl.ClickAndWaitForAngular();
            _navigationControl.BrowserContext.WaitUntil(x => AccountsDetailsPageWrapper.Controls.TaxData.AreYouSureDeleteRow(x, 0).IsVisible().IsTrue);
            AccountsDetailsPageWrapper.Controls.TaxData.AreYouSureDelete.ConfirmButton(_navigationControl.BrowserContext).ClickAndWaitForAngular(_navigationControl.BrowserContext); // are you sure
            _navigationControl.BrowserContext.get_success_message_angular("Taxes were successfully deleted");
        }
    }
}
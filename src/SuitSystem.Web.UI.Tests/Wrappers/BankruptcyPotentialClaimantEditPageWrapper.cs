using FluentBrowserAutomation;

using OpenQA.Selenium;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class BankruptcyPotentialClaimantEditPageWrapper : BankruptcyCaseRelatedPageBase
    {
        private readonly BankruptcyCaseDetailsPageWrapper _bankruptcyCaseDetailsPageWrapper;

        public BankruptcyPotentialClaimantEditPageWrapper(BankruptcyCaseDetailsPageWrapper bankruptcyCaseDetailsPageWrapper, IPageWrapper pageWrapper)
            : base(bankruptcyCaseDetailsPageWrapper, pageWrapper)
        {
            _bankruptcyCaseDetailsPageWrapper = bankruptcyCaseDetailsPageWrapper;
        }

        public BankruptcyPotentialClaimantEditPageWrapper AddComment(string comment)
        {
            this.UiState(x => x.DropDownListWithLabel("Client Notice Status:").SetTo(ClientNoticeStatusType.NoTaxes.Description));
            this.UiState(x => x.TextBoxWithId("comment").SetTo(comment));
            this.UiState(x => x.ButtonWithText("Save").ClickAndWaitForAngular());
            this.UiState(x => x.WaitForSpinnerToHide());
            return this;
        }

        public BankruptcyCaseDetailsPageWrapper Delete()
        {
            this.UiState(
                x => x.ButtonWithText("Delete").ClickAndWaitForAngular(),
                x => x.WaitUntil(y => y.DivWithId("deleteModal_btnDelete").IsVisible().IsTrue),
                x => x.DivWithId("deleteModal_btnDelete").Element.FindElement(By.Id("deleteModal_btnDelete_btnConfirm")).ClickAndWaitForAngular(x), // are you sure
                x => x.WaitForSpinnerToHide()
            );
            return _bankruptcyCaseDetailsPageWrapper;
        }

        public BankruptcyCaseDetailsPageWrapper ReturnToCase()
        {
            this.UiState(x => x.NavigationControlWithText("Return to Case").ClickAndWaitForAngular());
            return _bankruptcyCaseDetailsPageWrapper;
        }
    }
}
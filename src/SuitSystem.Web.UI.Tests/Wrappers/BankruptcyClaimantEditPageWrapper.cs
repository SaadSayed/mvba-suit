using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class BankruptcyClaimantEditPageWrapper : BankruptcyCaseRelatedPageBase
    {
        private readonly BankruptcyCaseDetailsPageWrapper _bankruptcyCaseDetailsPageWrapper;

        public BankruptcyClaimantEditPageWrapper(BankruptcyCaseDetailsPageWrapper bankruptcyCaseDetailsPageWrapper, IPageWrapper pageWrapper)
            : base(bankruptcyCaseDetailsPageWrapper, pageWrapper)
        {
            _bankruptcyCaseDetailsPageWrapper = bankruptcyCaseDetailsPageWrapper;
        }

        public BankruptcyClaimantEditPageWrapper AddComment(string comment)
        {
            this.UiState(x => x.TextBoxWithId("comment").SetTo(comment));
            this.UiState(x => x.ButtonWithText("Save").ClickAndWaitForAngular());
            return this;
        }

        public BankruptcyCaseDetailsPageWrapper ReturnToCase()
        {
            this.UiState(x => x.NavigationControlWithText("Return to Case").ClickAndWaitForAngular());
            return _bankruptcyCaseDetailsPageWrapper;
        }
    }
}
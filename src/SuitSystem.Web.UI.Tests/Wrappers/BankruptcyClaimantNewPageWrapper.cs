using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class BankruptcyClaimantNewPageWrapper : BankruptcyCaseRelatedPageBase
	{
		private readonly BankruptcyCaseDetailsPageWrapper _bankruptcyCaseDetailsPageWrapper;

		public BankruptcyClaimantNewPageWrapper(BankruptcyCaseDetailsPageWrapper bankruptcyCaseDetailsPageWrapper, IPageWrapper pageWrapper)
			: base(bankruptcyCaseDetailsPageWrapper, pageWrapper)
		{
			_bankruptcyCaseDetailsPageWrapper = bankruptcyCaseDetailsPageWrapper;
		}

		public BankruptcyClaimantNewPageWrapper ListJurisdictionsBasedOnPropertyAccountAndCaseDebtorCounty()
		{
			this.UiState(x => x.NavigationControlWithId("btnListRelatedJurisdictions").ClickAndWaitForAngular(),
				x => x.WaitForSpinnerToHide(),
				x => x.WaitUntil(y => y.ListWithId("lstJurisdictions").IsVisible().IsTrue, errorMessage: "wait for jurisdictions to be visible"));
			return this;
		}

		public BankruptcyCaseDetailsPageWrapper Save()
		{
			this.UiState(
				x => x.ButtonWithText("Save").ClickAndWaitForAngular(),
				x => x.WaitForSpinnerToHide()
				);
			return _bankruptcyCaseDetailsPageWrapper;
		}
	}
}
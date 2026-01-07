using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class BankruptcyDebtorNewPageWrapper : BankruptcyCaseRelatedPageBase
	{
		public BankruptcyDebtorNewPageWrapper(BankruptcyCaseDetailsPageWrapper caseDetailsPageWrapper, IPageWrapper pageWrapper)
			: base(caseDetailsPageWrapper, pageWrapper)
		{
		}

		public BankruptcyCaseDetailsPageWrapper ReturnToCase()
		{
			this.UiState(x => x.NavigationControlWithText(" Bankruptcy Case").ClickAndWaitForAngular());
			return new BankruptcyCaseDetailsPageWrapper(this);
		}

		public BankruptcyDebtorNewPageWrapper Save()
		{
			this.UiState(x => x.NavigationControlWithText("Save").ClickAndWaitForAngular());
			return this;
		}
	}
}
using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class BankruptcyParticipantNewPageWrapper : BankruptcyCaseRelatedPageBase
	{
		public BankruptcyParticipantNewPageWrapper(BankruptcyCaseDetailsPageWrapper caseDetailsPageWrapper, IPageWrapper pageWrapper)
			: base(caseDetailsPageWrapper, pageWrapper)
		{
		}

		public BankruptcyCaseDetailsPageWrapper ReturnToCase()
		{
			this.UiState(x => x.NavigationControlWithText(" Bankruptcy Case").ClickAndWaitForAngular());
			return new BankruptcyCaseDetailsPageWrapper(this);
		}

		public BankruptcyParticipantNewPageWrapper Save()
		{
			this.UiState(x => x.NavigationControlWithText("Save").ClickAndWaitForAngular());
			return this;
		}
	}
}
using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class BankruptcyOtherBusinessNamesPageWrapper : BankruptcyCaseRelatedPageBase
	{
		private readonly IBrowserContext _browserContext;
		public BankruptcyOtherBusinessNamesPageWrapper(BankruptcyCaseDetailsPageWrapper caseDetailsPageWrapper, IPageWrapper pageWrapper)
			: base(caseDetailsPageWrapper, pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		public BankruptcyCaseDetailsPageWrapper ReturnToCase()
		{
			this.UiState(x => x.NavigationControlWithText(" Bankruptcy Case").ClickAndWaitForAngular());
			return new BankruptcyCaseDetailsPageWrapper(this);
		}

		public BankruptcyOtherBusinessNamesPageWrapper Save()
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular("");
			return this;
		}
	}
}
using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class BankruptcyCaseEditPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public BankruptcyCaseEditPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public BankruptcyCaseEditPageWrapper Save()
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<BankruptcyCase>();
			return new BankruptcyCaseEditPageWrapper(this);
		}

		public BankruptcyCaseEditPageWrapper SelectDistrict(string district)
		{
			this.UiState("set district court to " + district,
				x => x.InputWithLabel("Court District:").SetTo(district));
			return this;
		}

		public BankruptcyCaseEditPageWrapper SelectDivision(string division)
		{
			this.UiState("set court division to " + division,
				x => x.InputWithLabel("Court Division:").SetTo(division));
			return this;
		}

		public BankruptcyCaseDetailsPageWrapper ReturnToBankruptcyCaseDetails()
		{
			const string buttonText = " Bankruptcy Case Details";
			this.UiState("click: " + buttonText,
				x => x.NavigationControlWithId("btnReturnToCase").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return new BankruptcyCaseDetailsPageWrapper(this);
		}

	}
}
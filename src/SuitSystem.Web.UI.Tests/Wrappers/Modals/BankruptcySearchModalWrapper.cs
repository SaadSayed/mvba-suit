using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers.Modals
{
	public class BankruptcySearchModalWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public BankruptcySearchModalWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public BankruptcySearchModalWrapper Search()
		{
			this.UiState(x => Controls.SearchBankruptcies(x).Click());
			this.UiState(x => x.WaitUntil(y => y.InputWithId("selectAllBankruptcies").IsVisible().IsTrue));
			this.UiState(x => x.WaitUntil(y => y.CheckBoxesWithName("bankruptcies").Any(), errorMessage: "bankruptcy item is visible"));
			return this;
		}

		public SuitCaseDetailPageWrapper ReturnToCase()
		{
//			this.UiState(x => x.NavigationControlWithText("Return to Case").ClickAndWaitForAngular());
			return new SuitCaseDetailPageWrapper(this);
		}

        public class Controls
        {
            public static AngularNavigationControlWrapper AddBankruptcies(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Add Bankruptcies"));
            }
            public static AngularNavigationControlWrapper SearchBankruptcies(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnSearchBankruptcies"));
            }
        }
	}
}
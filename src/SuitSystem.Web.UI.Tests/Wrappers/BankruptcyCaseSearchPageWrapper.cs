using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class BankruptcyCaseSearchPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public BankruptcyCaseSearchPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public BankruptcyCaseNewPageWrapper AddNew()
		{
			return this.Menu().Bankruptcy().AddNewBankruptcyCase();
		}

		public BankruptcyCaseSearchPageWrapper Search()
		{
			const string text = "Search";
			this.UiState("click: "+text,
				x => x.ButtonWithText(text).ClickAndWaitForAngular());
			return this;
		}
	}
}
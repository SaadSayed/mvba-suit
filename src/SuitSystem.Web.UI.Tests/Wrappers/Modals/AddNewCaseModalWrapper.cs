using System;

using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers.Modals
{
	public class AddNewCaseModalWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public AddNewCaseModalWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public SuitCaseNewPageWrapper AddSuit_click_Create_Case()
		{
			this.UiState("click add",
				x => x.click_the__Create_Case__button_by_id(),
				x => x.WaitForSpinnerToHide(60),
				x => x.is_on_page_with_title("New Case"));
			return new SuitCaseNewPageWrapper(this);
		}

		public SuitCaseNewPageWrapper AddTaxWarrant()
		{
			//todo			navigator.InputWithId("caseSuitType_SuitType").SetTo("TaxWarrant");
			throw new NotImplementedException();
		}
	}
}
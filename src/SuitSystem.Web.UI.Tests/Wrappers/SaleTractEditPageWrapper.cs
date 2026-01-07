using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SaleTractEditPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public SaleTractEditPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public SaleWorkingSetPageWrapper ReturnToSale()
		{
			this.UiState(x => x.NavigationControlWithText("Sale").ClickAndWaitForAngular());
			return new SaleWorkingSetPageWrapper(this);
		}

		public SaleTractEditPageWrapper Save(string failureMessage = null)
		{
			this.UiState(x => x.NavigationControlWithText("Save").ClickAndWaitForAngular(),
				x =>
				{
					if (failureMessage is null)
					{
						x.get_save_success_message_angular<Tract>();
					}
					else
					{
						x.get_error_message_angular(failureMessage);
					}
				});
			return this;
		}

		public SaleTractEditPageWrapper SetSold()
		{
			this.UiState(
				x => x.WaitUntil(y =>
				{
					y.InputWithLabel("Outcome:").SetTo(TractSaleStatus.Sold.Description);
					return AddressWrapper.Controls.Generic.State(x).HasOption("Texas");
				}, errorMessage:"select Sold outcome, wait for street to show")
				);
			return this;
		}
		public SaleTractEditPageWrapper SetBidInTrust()
		{
			this.UiState(
				x => x.WaitUntil(y =>
				{
					y.InputWithLabel("Outcome:").SetTo(TractSaleStatus.BidInTrust.Description);
					return AddressWrapper.Controls.Generic.State(x).HasOption("Texas");
				}, errorMessage:"select Bid in Trust outcome, wait for street to show")
				);
			return this;
		}

		public SaleWorkingSetPageWrapper DeleteTractFromSale()
		{
			this.UiState(
				x => x.WaitUntil(y =>
				{
					y.ButtonWithText("Remove Tract").ClickAndWaitForAngular();
					y.RadioOptionWithId("removeTract-delete").ClickAndWaitForAngular();
					y.ButtonWithText("Remove").ClickAndWaitForAngular(); 
					y.get_save_success_message_angular<Sale>();
					x.is_on_page("", "Edit Sale");
					return x.LinkWithText("No Tracts to remove").IsVisible().IsTrue;
				}, errorMessage: "remove tract from sale")
				);
			return new SaleWorkingSetPageWrapper(this);
		}
	}
}
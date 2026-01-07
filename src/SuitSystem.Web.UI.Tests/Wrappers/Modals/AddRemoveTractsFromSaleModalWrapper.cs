using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers.Modals
{
	public class AddRemoveTractsFromSaleModalWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public AddRemoveTractsFromSaleModalWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public SaleWorkingSetPageWrapper AddTractsToSale()
		{
			this.UiState("click add tracts to sale",
				x => x.ButtonWithText("Add Tracts").ClickAndWaitForAngular(),
				x => x.get_save_success_message_angular<Sale>());
			this.UiState(x => x.WaitForSpinnerToHide());
			this.UiState(x => x.NavigationControlWithId("returnToSale").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return new SaleWorkingSetPageWrapper(this);
		}

		public SuitTractEditPageWrapper EditFirstTract()
		{
			this.UiState(x => x.WaitUntil(y => x.GetWebElementsWithClassName("editTract").Any(z => z.Displayed), errorMessage:"wait for editTract element to be displayed")
				.NavigationControlsWithClassName("editTract").First().ClickAndWaitForAngular());
			return new SuitTractEditPageWrapper(new SuitCaseDetailPageWrapper(this), this);
		}

		public SaleWorkingSetPageWrapper ReactivateTractsInSale()
		{
			this.UiState("click reactivate tracts",
				x => x.ButtonWithText("Reactivate Tracts").ClickAndWaitForAngular(),
				x => x.get_save_success_message_angular<Sale>());
			return new SaleWorkingSetPageWrapper(this);
		}

		public SaleWorkingSetPageWrapper RemoveTractsFromSale()
		{
			this.UiState("click remove tracts from sale",
				x => x.ButtonWithText("Remove Tracts").ClickAndWaitForAngular(),
				x => x.RadioOptionWithId("removeTract-delete").ClickAndWaitForAngular(),
				x => x.ButtonWithText("Remove").ClickAndWaitForAngular(),
				x => x.get_save_success_message_angular<Sale>()
				);
			return new SaleWorkingSetPageWrapper(this);
		}

		public AddRemoveTractsFromSaleModalWrapper SelectAll()
		{
			this.UiState("select all tracts to remove",
				x => x.InputWithId("selectAll_tracts").CheckIt());
			return this;
		}

		public SaleWorkingSetPageWrapper WithdrawTractsFromSale()
		{
			this.UiState("withdraw tracts from sale",
				x => x.ButtonWithText("Remove Tracts").ClickAndWaitForAngular(),
				x => x.ButtonWithText("Remove").ClickAndWaitForAngular(),
				x => x.get_save_success_message_angular<Sale>());
			return new SaleWorkingSetPageWrapper(this);
		}
	}
}
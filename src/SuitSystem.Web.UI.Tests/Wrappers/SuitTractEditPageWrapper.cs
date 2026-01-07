using System;
using System.Linq;

using FluentBrowserAutomation;

using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitTractEditPageWrapper : SuitCaseRelatedPageBase
	{
		private readonly IBrowserContext _browserContext;

		public SuitTractEditPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		public SuitTractCoPlaintiffNewPageWrapper AddNew_CoPlaintiff()
		{
			this.UiState(x => x.NavigationControlWithId("lnkAddCoPlaintiff").ClickAndWaitForAngular());
			return new SuitTractCoPlaintiffNewPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public SuitTractPropertyAccountNewPageWrapper AddNew_PropertyAccount()
		{
			this.UiState(x => x.NavigationControlWithId("lnkAddTractPropertyAccount").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide(TimeSpan.FromSeconds(60).Seconds));
			return new SuitTractPropertyAccountNewPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public SuitTractEditPageWrapper AddNew_Tract()
		{
			this.UiState(x => x.NavigationControlWithId("lnkAddNew").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return this;
		}

		public SuitTractEditPageWrapper AddPriorSale(string priorSaleDate, string trustee)
		{
			this.UiState(x => x.NavigationControlWithText("Add Prior Sale").ClickAndWaitForAngular(),
				x => x.WaitUntil(y => y.DivWithId("addPriorSaleModal").IsVisible().IsTrue),
				x => x.WaitForSpinnerToHide(),
				x => x.TextBoxWithId("saleDate").SetTo(""),
				x => x.TextBoxWithId("trustee").SetTo(trustee),
				x => x.TextBoxWithId("saleDate").SetTo(priorSaleDate),
				x => x.NavigationControlWithId("btnSavePriorSale").ClickAndWaitForAngular());
			return this;
		}

		public DeactivateCaseModalWrapper Deactivate()
        {
            this.UiState(
				x => x.ButtonWithId("btnDeactivate").ClickAndWaitForAngular(),
				x => x.WaitUntil(y => y.DivWithId("deactivateTract").IsVisible().IsTrue),
				x => x.DivWithId("deactivateTract").Element.FindElement(By.Id("deactivateTract_btnConfirm")).ClickAndWaitForAngular(x), // are you sure
				x => x.WaitForSpinnerToHide(),
				x => x.get_success_message_angular("Tract was successfully de-activated.")
				);

                this.UiState(x => MessageQueueHelper.WaitForQueueToEmpty(x, new UpdateSuitLastActionAsync.Request(null).Priority));

            return new DeactivateCaseModalWrapper(this);
		}

		public SuitTractPropertyAccountEditPageWrapper EditARandomPropertyAccount()
		{
			this.UiState(x => new Actions(x.Browser)
				.MoveToElement(x.InputWithId("situsAddress_street").Element.RemoteWebElement).Perform());
			this.UiState(x =>
			{
				var link = x.LinksWithClassName("lnkPropertyAccount")
					.First();
				link.ClickAndWaitForAngular();
			},
				x => x.WaitForSpinnerToHide(),
				x => x.is_on_Edit_Tract_Property_Account_page());
			return new SuitTractPropertyAccountEditPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public SuitTractEditPageWrapper Save()
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<Tract>();

			return this;
		}

		public AddIntervenorTaxesModalWrapper AddNonClientTaxes()
		{
			this.UiState(
				x => x.ButtonWithText("Add Non-Client Taxes").ClickAndWaitForAngular()
				);
			return new AddIntervenorTaxesModalWrapper(SuitCaseDetailPageWrapper, this);
		}

        public class Controls
        {
            public static AngularNavigationControlWrapper ViewAccountDetails(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnkViewAccountDetails"));
            }
        }
	}
}
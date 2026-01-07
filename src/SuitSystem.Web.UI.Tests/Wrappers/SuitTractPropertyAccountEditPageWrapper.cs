using FluentBrowserAutomation;

using OpenQA.Selenium;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitTractPropertyAccountEditPageWrapper : SuitCaseRelatedPageBase
	{
		public SuitTractPropertyAccountEditPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
		}

		public SuitTractPropertyAccountNewPageWrapper AddNew()
		{
			this.UiState(x => x.WaitForSpinnerToHide(),
				x => x.NavigationControlWithId("lnkAddNew").ClickAndWaitForAngular());
			return new SuitTractPropertyAccountNewPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public SuitTractPropertyAccountEditPageWrapper AddTaxRecordsForYear(string taxYear)
		{
			this.UiState(x => x.TextBoxWithId("addTaxYear").SetTo(taxYear),
				x => x.NavigationControlWithId("add_newTax").ClickAndWaitForAngular());
			return this;
		}

		public SuitTractPropertyAccountEditPageWrapper Deactivate()
		{
			this.UiState("deactivate the tract property account",
				x => x.NavigationControlWithText("Deactivate").ClickAndWaitForAngular(),
				x => x.WaitUntil(y=>y.DivWithId("deactivateTractPropertyAccount").IsVisible().IsTrue),
				x => x.DivWithId("deactivateTractPropertyAccount").Element.FindElement(By.Id("deactivateTractPropertyAccount_btnConfirm")).ClickAndWaitForAngular(x),
				x => x.WaitUntil(y => y.NavigationControlWithText("Reactivate").IsVisible().IsTrue || !(y.get_success_message_angular("Property Account was successfully deactivated.") is null))
				);
			return this;
		}

		public SuitTractPropertyAccountEditPageWrapper Reactivate()
		{
			this.UiState("reactivate the tract property account",
				x => x.NavigationControlWithText("Reactivate").ClickAndWaitForAngular(),
				x => x.WaitUntil(y => y.NavigationControlWithText("Deactivate").IsVisible().IsTrue || !(y.get_success_message_angular("Property Account was successfully reactivated.") is null))
				);
			return this;
		}

		public SuitTractPropertyAccountEditPageWrapper Save()
		{
			this.UiState(x => Controls.Save(x).Click(),
				x => x.get_save_success_message_angular<TractPropertyAccount>(),
				x => x.is_on_Edit_Tract_Property_Account_page());
			return this;
		}

		public SuitTractEditPageWrapper ReturnToTractPage()
		{
			const string buttonText = "Tract";
			this.UiState("click: " + buttonText,
				x => x.NavigationControlWithText(buttonText).ClickAndWaitForAngular());
			return new SuitTractEditPageWrapper(SuitCaseDetailPageWrapper, this);
		}

        public class Controls
        {
            public static AngularNavigationControlWrapper Save(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnSave"));
            }
            public static AngularNavigationControlWrapper AddTaxYear(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("add_newTax"));
            }
            public static AngularNavigationControlWrapper EditTaxRecords(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("edit_taxRecords"));
            }
            public static AngularNavigationControlWrapper DeleteAllTaxes(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("delete_all_taxes"));
            }
            public static AngularNavigationControlWrapper Reactivate(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Reactivate"));
            }
            public static AngularNavigationControlWrapper Deactivate(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Deactivate"));
            }
        }
	}
}
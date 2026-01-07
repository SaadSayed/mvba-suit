using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class BankruptcyPropertyAccountEditPageWrapper : BankruptcyCaseRelatedPageBase
	{
		public BankruptcyPropertyAccountEditPageWrapper(BankruptcyCaseDetailsPageWrapper caseDetailsPageWrapper, IPageWrapper pageWrapper)
			: base(caseDetailsPageWrapper, pageWrapper)
		{
		}

		public BankruptcyPropertyAccountEditPageWrapper AddEstimatedTaxRecords(int year)
		{
			this.UiState("add estimated tax record for "+year,
				x => x.NavigationControlWithId("btnAddEstimatedTaxes").ClickAndWaitForAngular(),
				x => x.WaitUntil(y => y.DivWithId("addEstimatedTaxesModal").IsVisible().IsTrue),
				x => x.TextBoxWithId("addEstimatedTaxesYear").SetTo(year.ToString()),
				x => x.NavigationControlWithId("btnSaveEstimatedTaxes").ClickAndWaitForAngular(),
				x => x.WaitForSpinnerToHide());
			return this;
		}

		public BankruptcyPropertyAccountEditPageWrapper Save()
		{
			this.UiState(x => Controls.Save(x).Click(),
				x => x.get_save_success_message_angular<BankruptcyPropertyAccount>(),
				x => x.is_on_Edit_Tract_Property_Account_page<BankruptcyPropertyAccount>());
			return this;
		}

        public class Controls
        {
            public static AngularNavigationControlWrapper Save(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnSave"));
            }
        }
	}
}
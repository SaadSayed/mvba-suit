using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class BankruptcyAttorneyNewPageWrapper : BankruptcyCaseRelatedPageBase
	{
		public BankruptcyAttorneyNewPageWrapper(BankruptcyCaseDetailsPageWrapper caseDetailsPageWrapper, IPageWrapper pageWrapper)
			: base(caseDetailsPageWrapper, pageWrapper)
		{
		}

		public BankruptcyAttorneyNewPageWrapper PopulateAttorneyAddressVerifyAccumail()
		{
			this.UiState("populate attorney address verify accumail",
				x => x.WaitForSpinnerToHide(),
				x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way"),
				x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665"),
				x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
				x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
				x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
				x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
			);
			return this;
		}
	}
}
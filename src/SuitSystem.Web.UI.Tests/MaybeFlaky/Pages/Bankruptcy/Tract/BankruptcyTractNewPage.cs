using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Bankruptcy.Tract
{
	[TestFixture]
	public class BankruptcyTractFromBatchNewPage : BaseBrowserTestWithCanChangeBankruptciesPermission
	{
        protected override void BeforeFirstTest()
        {
            base.BeforeFirstTest();
            PreserveRavenDb = true;
            EnterprisePropertyAccountData.Populate("BosqueDataload.data");
		}

		[Test][Retry(2)]
		public void Should_be_able_to_add_a_new_Tract_by_picking_from_the_Batch_dropdown()
		{
			Start
				.OnHomePage().Menu().Batches()
				.AddNewBatch()
				.AddFromEnterpriseSearch()
				.AddPropertyAccountToBatch("Bosque County", AddToBatchAngular.AccountWasAddedToYourBatchMessage, "John")
				.Menu() // there are 2 dialogs with 'Add' Button on this page, so go to a diff page
				.WorkingSets()
				.Menu() // now we can click to 'Add' a new suit
				.SearchBankruptcies().AddNew()
				.FillPacerData()
				.SaveWithPacerData()
				.ReturnToBankruptcyCaseDetails()
				.NewTract()
				.CreateFromBatch()
				.Save();
		}
	}

	[TestFixture]
    public class BankruptcyTractNewPage : BaseBrowserTestWithCanChangeBankruptciesPermission
    {
        protected override void BeforeFirstTest()
        {
            base.BeforeFirstTest();
            PreserveRavenDb = true;
            EnterprisePropertyAccountData.Populate("BosqueDataload.data");
		    EnterprisePropertyAccountData.Populate("Harrison.data");
	    }

		[Test][Retry(2)]
		public void Given_property_account_added_manually__Should_not_show_View_in_Enterprise_link_for_that_property_account_on_the_Tract_page()
		{
			var bankruptcyCaseDetailPageWrapper =
				Start.OnTheNewBankruptcyPage()
					.FillPacerData()
					.SaveWithPacerData();
			bankruptcyCaseDetailPageWrapper
				.ReturnToBankruptcyCaseDetails()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount()
				.UiState(
					x => x.Set("Account Number: ").SetTo("ABC132"),
					x => x.Set("Jurisdiction: ").SetTo("Anderson County")
				)
				.Save()
				.ReturnToTractPage()
				.UiState(
					x => x.NavigationControlWithId("lnkViewAccountDetails").IsVisible().ShouldBeFalse()
				);
		}
    }
}
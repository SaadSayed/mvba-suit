using System.Linq;

using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Bankruptcy.BankruptcyPropertyAccount
{
	[TestFixture]
	public class BankruptcyPropertyAccountNewPageTests : BaseBrowserTestWithCanChangeBankruptciesPermission
	{
        protected override void BeforeFirstTest()
        {
            base.BeforeFirstTest();

            PreserveRavenDb = true;
            EnterprisePropertyAccountData.Populate("BosqueDataload.data");
			EnterprisePropertyAccountData.Populate("Harrison.data");
		}

		[Test][Retry(2)]
		public void Given_Save_after_a_PropertyAccount_is_added_from_Enterprise_lookup__should_return_error_message_if_a_PropertyAccount_with_the_same_Enterprise_Id_exists_on_the_case()
		{
			var bankruptcyCaseDetailPageWrapper =
				Start.OnTheNewBankruptcyPage()
					.FillPacerData()
					.SaveWithPacerData()
					.ReturnToBankruptcyCaseDetails();

			bankruptcyCaseDetailPageWrapper
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().AddFromEnterpriseSearch()
				.UiState(
					x => x.InputWithId("searchJurisdiction").SetTo("Bosque County"),
					x => x.InputWithLabel("Name:").SetTo("Jones")
				)
				.SearchWithSingleSelect()
				.UiState(
					x => x.RadioOptionsWithName("accounts").First().ClickAndWaitForAngular()
				)
				.AddReturnsToNewBankruptcyPropertyAccount(bankruptcyCaseDetailPageWrapper)
				.Save()
				.ReturnToBankruptcyCase()
// second add
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().AddFromEnterpriseSearch()
				.UiState(
					x => x.InputWithId("searchJurisdiction").SetTo("Bosque County"),
					x => x.InputWithLabel("Name:").SetTo("Jones")
				)
				.SearchWithSingleSelect()
				.UiState(
					x => x.RadioOptionsWithName("accounts").First().ClickAndWaitForAngular()
				)
				.AddReturnsToNewBankruptcyPropertyAccount(bankruptcyCaseDetailPageWrapper)
				.UiState(
					x => x.get_error_message_angular(PopulateBankruptcyPropertyAccountFromBatchPropertyAccountAngular.ErrorThePropertyAccountYouSelectedIsAlreadyInThisCase)
				);
		}

		[Test][Retry(2)]
		public void Given_property_account_added_from_Enterprise_Search__Should_show_View_in_Enterprise_link_for_that_property_account()
		{
			var bankruptcyCaseDetailPageWrapper =
				Start.OnTheNewBankruptcyPage()
					.FillPacerData()
					.SaveWithPacerData()
					.ReturnToBankruptcyCaseDetails();

			bankruptcyCaseDetailPageWrapper
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().AddFromEnterpriseSearch()
				.UiState("set account number to search",
					x => x.InputWithId("searchAccountNumber").SetTo("N010530085")
				)
				.UiState("search jurisdiction to search",
					x => x.InputWithId("searchJurisdiction").SetTo("Harrison Cent Appr Dist")
				)
				.SearchWithSingleSelect()
				.UiState("select first account",
					x => x.RadioOptionsWithName("accounts").First().ClickAndWaitForAngular()
				)
				.AddReturnsToNewBankruptcyPropertyAccount(bankruptcyCaseDetailPageWrapper)
				.Save()
				.UiState(
					x => x.NavigationControlWithId("lnkViewAccountDetails").IsVisible().ShouldBeTrue()
				);
		}

		[Test][Retry(2)]
		public void Given_bankruptcy_property_account_added_manually__Should_not_show_View_in_Enterprise_link_for_that_property_account()
		{
			var bankruptcyCaseDetailPageWrapper =
				Start.OnTheNewBankruptcyPage()
					.FillPacerData()
					.SaveWithPacerData()
					.ReturnToBankruptcyCaseDetails();

			bankruptcyCaseDetailPageWrapper
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount()
				.UiState(
					x => x.Set("Account Number: ").SetTo("ABC132"),
					x => x.Set("Jurisdiction: ").SetTo("Anderson County")
				)
				.Save()
				.UiState(
					x => x.NavigationControlWithId("lnkViewAccountDetails").IsVisible().ShouldBeFalse()
				);
		}
	}
}
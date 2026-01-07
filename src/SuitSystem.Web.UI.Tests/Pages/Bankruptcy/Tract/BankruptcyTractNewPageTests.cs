using System;
using System.Linq;

using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Pages.Bankruptcy.Tract
{
    [TestFixture]
    public class BankruptcyTractNewPageTests : BaseBrowserTestWithCanChangeBankruptciesPermission
    {
        protected override void BeforeFirstTest()
        {
            base.BeforeFirstTest();
            PreserveRavenDb = true;
		    EnterprisePropertyAccountData.Populate("BosqueDataload.data");
		    EnterprisePropertyAccountData.Populate("Harrison.data");
	    }

		[Test][Retry(2)]
		public void Given_multiple_accounts_with_the_same_account_number_are_selected_from_Enterprise_Search__Should_add_1_Tract_with_multiple_Property_Accounts_to_the_Case()
		{
			Start
				.OnTheNewBankruptcyPage()
				.FillPacerData()
				.SaveWithPacerData()
				.ReturnToBankruptcyCaseDetails()
				.NewTract()
				.AddFromEnterpriseSearch()
				.UiState(
					x => x.InputWithId("searchAccountNumber").SetTo("N010530085")
				)
				.SearchWithMultipleSelect()
				.UiState(
					x => x.CheckBoxesWithName("accounts").First().ClickAndWaitForAngular(),
					x => x.CheckBoxesWithName("accounts").Skip(1).First().ClickAndWaitForAngular(),
					x => x.NavigationControlWithId("btnAddAccounts").ClickAndWaitForAngular(),
					x => x.get_success_message_angular("Bankruptcy Tract was successfully saved"),
					x => x.is_on_Details_page("Bankruptcy Case")
				);
		}

		[Test][Retry(2)]
		public void Given_tract_added_from_Enterprise_Search__Should_show_View_in_Enterprise_link_for_that_property_account()
		{
			Start
				.OnTheNewBankruptcyPage()
				.FillPacerData()
				.SaveWithPacerData()
				.ReturnToBankruptcyCaseDetails()
				.NewTract()
				.AddFromEnterpriseSearch()
				.UiState(
					x => x.InputWithId("searchAccountNumber").SetTo("N010530085"),
					x => x.InputWithId("searchJurisdiction").SetTo("Harrison Cent Appr Dist")
				)
				.SearchWithMultipleSelect()
				.UiState(
					x => x.CheckBoxesWithName("accounts").First().ClickAndWaitForAngular(),
					x => EnterprisePropertySearchModalWrapper.Controls.AddAccounts(x).Click(),
					x => EnterprisePropertySearchModalWrapper.Controls.Save(x).Click(),
					x => x.is_on_Edit_Bankruptcy_Tract_page(),
					x => BankruptcyTractEditPageWrapper.Controls.ViewAccountDetails(x).IsVisible().ShouldBeTrue()
				);
		}

        [Test][Retry(2)]
        public void CreateTract()
        {
            Start
                .OnTheNewBankruptcyPage()
                .FillPacerData()
                .SaveWithPacerData()
	            .ReturnToBankruptcyCaseDetails()
                .NewTract()
                .UiState(x => x.Set("Account Number: ").SetTo(Guid.NewGuid().ToString()),
                    x => x.DropDownListWithLabel("Property Type:").SetTo("Real"))
                .Save();
        }

        [Test][Retry(2)]
        public void Should_be_able_to_add_a_single_Tract_to_a_bankruptcy_case_from_Enterprise_search()
        {
            Start
                .OnTheNewBankruptcyPage()
                .FillPacerData()
                .SaveWithPacerData()
	            .ReturnToBankruptcyCaseDetails()
                .NewTract()
                .AddFromEnterpriseSearch()
                .UiState(
                    x => x.InputWithLabel("Jurisdiction:").SetTo("Bosque County"),
                    x => x.InputWithLabel("Name:").SetTo("Jones")
                )
                .SearchWithMultipleSelect()
                .UiState(
					x => x.CheckBoxesWithName("accounts").First().ClickAndWaitForAngular(),
					x => x.NavigationControlWithId("btnAddAccounts").ClickAndWaitForAngular(),
					x => x.NavigationControlWithId("btnSearchAccounts").Exists().ShouldBeTrue()
                );
        }

        [Test][Retry(2)]
        public void Should_be_able_to_add_multiple_Tracts_to_a_bankruptcy_case_from_Enterprise_search()
        {
            Start
                .OnTheNewBankruptcyPage()
                .FillPacerData()
                .SaveWithPacerData()
	            .ReturnToBankruptcyCaseDetails()
                .NewTract()
                .AddFromEnterpriseSearch()
                .UiState(
                    x => x.InputWithLabel("Jurisdiction:").SetTo("Bosque County"),
                    x => x.InputWithLabel("Name:").SetTo("Jones")
                )
                .SearchWithMultipleSelect()
                .UiState(
		            x => x.CheckBoxesWithName("accounts").First().ClickAndWaitForAngular(),
		            x => x.CheckBoxesWithName("accounts").Skip(1).First().ClickAndWaitForAngular(),
		            x => EnterprisePropertySearchModalWrapper.Controls.AddAccounts(x).Click(),
					x => x.get_success_message_angular("Bankruptcy Tracts were successfully saved"),
                    x => EnterprisePropertySearchModalWrapper.Controls.UpdateTaxes(x).Exists().ShouldBeTrue()
                );
        }

        [Test][Retry(2)]
        public void Should_get_an_error_when_adding_multiple_Tracts_to_a_bankruptcy_case_from_Enterprise_search_and_one_property_account_already_exists_on_the_case()
        {
            var caseDetailPageWrapper = Start
                .OnTheNewBankruptcyPage()
                .FillPacerData()
                .SaveWithPacerData()
	            .ReturnToBankruptcyCaseDetails();

            caseDetailPageWrapper
                .NewTract()
                .AddFromEnterpriseSearch()
                .UiState(
                    x => x.InputWithLabel("Jurisdiction:").SetTo("Bosque County"),
                    x => x.InputWithLabel("Name:").SetTo("Jones")
                )
                .SearchWithMultipleSelect()
                .UiState(
		            x => x.CheckBoxesWithName("accounts").Skip(1).First().ClickAndWaitForAngular(),
		            x => x.CheckBoxesWithName("accounts").Skip(2).First().ClickAndWaitForAngular(),
		            x => EnterprisePropertySearchModalWrapper.Controls.AddAccounts(x).Click(),
					x => x.get_success_message_angular("Bankruptcy Tracts were successfully saved"),
                    x => EnterprisePropertySearchModalWrapper.Controls.UpdateTaxes(x).Exists().ShouldBeTrue()
                );

            caseDetailPageWrapper
                .NewTract()
                .AddFromEnterpriseSearch()
                .UiState(
                    x => x.InputWithLabel("Jurisdiction:").SetTo("Bosque County"),
                    x => x.InputWithLabel("Name:").SetTo("Jones")
                )
                .SearchWithMultipleSelect()
                .UiState(
		            x => x.CheckBoxesWithName("accounts").First().ClickAndWaitForAngular(),
		            x => x.CheckBoxesWithName("accounts").Skip(1).First().ClickAndWaitForAngular(),
		            x => EnterprisePropertySearchModalWrapper.Controls.AddAccounts(x).Click(),
					x => x.get_error_message_angular("Cannot add duplicate Property Accounts to the same case"),
					x => EnterprisePropertySearchModalWrapper.Controls.Search(x).Exists().ShouldBeTrue()
				);
        }
    }
}
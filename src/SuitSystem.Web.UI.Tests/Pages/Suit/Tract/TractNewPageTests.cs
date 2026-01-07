using System;
using System.Linq;

using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Tract
{
	public class TractNewPageTests : BrowserTestBase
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
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFieldsWithCounty("Harrison").Save()
				.ReturnToCaseDetail()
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
					x => x.get_success_message_angular("Tract was successfully saved"),
					x => x.is_on_Details_page("Case")
				);
		}

		[Test][Retry(2)]
		public void Should_be_able_to_add_a_single_Tract_to_a_case_from_Enterprise_search()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFieldsWithCounty("Bosque").Save()
				.ReturnToCaseDetail()
				.NewTract()
				.AddFromEnterpriseSearch()
				.UiState(
					x => x.InputWithLabel("Jurisdiction:").SetTo("Bosque County"),
					x => x.InputWithLabel("Name:").SetTo("Jones")
				)
				.SearchWithMultipleSelect()
				.UiState(
					x => x.CheckBoxesWithName("accounts").First().CheckIt(),
					x => x.NavigationControlWithId("btnAddAccounts").ClickAndWaitForAngular(),
					x => x.NavigationControlWithId("btnSearchAccounts").Exists().ShouldBeTrue()
				);
		}

		[Test][Retry(2)]
		public void Should_be_able_to_add_multiple_Tracts_to_a_case_from_Enterprise_search()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFieldsWithCounty("Bosque").Save()
				.ReturnToCaseDetail()
				.NewTract()
				.CreateFromEnterpriseSearch();
		}

		[Test][Retry(2)]
		public void Should_get_an_error_when_adding_multiple_Tracts_to_a_case_from_Enterprise_search_and_one_property_account_already_exists_on_the_case()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFieldsWithCounty("Bosque").Save()
				.ReturnToCaseDetail()
				.NewTract()
				.CreateFromEnterpriseSearch()
				.NewTract()
				.AddFromEnterpriseSearch()
				.UiState(
					x => x.InputWithLabel("Jurisdiction:").SetTo("Bosque County"),
					x => x.InputWithLabel("Name:").SetTo("Jones")
				)
				.SearchWithMultipleSelect()
				.UiState(
					x => x.CheckBoxesWithName("accounts").First().CheckIt(),
					x => x.CheckBoxesWithName("accounts").Skip(1).First().CheckIt(),
					x => x.NavigationControlWithId("btnAddAccounts").ClickAndWaitForAngular(),
					x => x.get_error_message_angular("Cannot add duplicate Property Accounts to the same case")
				);
		}

		[Test][Retry(2)]
		public void Create2Tracts()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewTract()
				.UiState(x => x.Set("Account Number: ").SetTo(Guid.NewGuid().ToString()))
				.Save()
				.AddNew_Tract()
				.UiState(x => x.Set("Account Number: ").SetTo(Guid.NewGuid().ToString()))
				.Save();
		}

		[Test][Retry(2)]
		public void CreateTract()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewTract()
				.UiState(x => x.DropDownListWithId("batchJurisdiction").IsVisible().ShouldBeFalse())
				.UiState(x => x.Set("Account Number: ").SetTo(Guid.NewGuid().ToString()))
				.Save();
		}

		[Test][Retry(2)]
		public void Given_tract_added_from_Enterprise_Search__Should_show_View_in_Enterprise_link_for_that_property_account()
		{
			Start
				.WithANewSuit_click_Create_Case().FillMinimalFieldsWithCounty("Harrison").Save()
				.ReturnToCaseDetail()
				.NewTract()
				.AddFromEnterpriseSearch()
				.UiState(
					x => x.InputWithId("searchAccountNumber").SetTo("N010530085")
				)
				.SearchWithMultipleSelect()
				.UiState(
					x => x.CheckBoxesWithName("accounts").First().CheckIt(),
					x => EnterprisePropertySearchModalWrapper.Controls.AddAccounts(x).Click(),
					x => EnterprisePropertySearchModalWrapper.Controls.Save(x).Click(),
					x => x.is_on_Edit_Tract_page(),
					x => SuitTractEditPageWrapper.Controls.ViewAccountDetails(x).IsVisible().ShouldBeTrue(),
					x => SuitTractEditPageWrapper.Controls.ViewAccountDetails(x).IsVisible().ShouldBeTrue()
				);
		}

		[Test][Retry(2)]
		public void Given_property_account_added_manually__Should_not_show_View_in_Enterprise_link_for_that_property_account_on_the_Tract_page()
		{
			Start
				.WithANewSuit_click_Create_Case().FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount()
				.UiState(
					x => x.Set("Account Number: ").SetTo("ABC132"),
					x => x.Set("Jurisdiction: ").SetTo("Anderson County")
				)
				.Save()
				.ReturnToTractPage()
				.UiState(
					x => x.NavigationControlWithId("lnkViewInEnterprise_L001_ABC132").Exists().ShouldBeFalse()
				);
		}
	}
}
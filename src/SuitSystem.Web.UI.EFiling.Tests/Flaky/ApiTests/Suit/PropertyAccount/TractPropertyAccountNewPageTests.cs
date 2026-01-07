using System;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.EFiling.Tests.Flaky.ApiTests.Suit.PropertyAccount
{
	[TestFixture]
	public class TractPropertyAccountNewPageTests : BrowserTestBase
	{
		[Test][Retry(2)]
		public void Given_Save_after_a_PropertyAccount_is_added_from_Enterprise_lookup__should_show_an_error_if_a_PropertyAccount_with_the_same_account_exists_in_the_same_Tract_on_the_case()
		{
			var caseDetailPageWrapper =
				Start.OnHomePage()
					.Suits().CreateNewCase().FillMinimalFieldsWithCounty("Bosque").Save().ReturnToCaseDetail();
			caseDetailPageWrapper
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().AddFromEnterpriseSearch()
				.UiState(
					x => x.InputWithId("searchJurisdiction").SetTo("Bosque County"),
					x => x.InputWithId("searchAccountNumber").SetTo("R17556")
				)
				.SearchWithSingleSelect()
				.UiState(
					x => x.RadioOptionsWithName("accounts").First().ClickAndWaitForAngular()
				)
				.AddReturnsToNewPropertyAccount(caseDetailPageWrapper)
				.Save()
				.AddNew()
				// second add
				.AddFromEnterpriseSearch()
				.UiState(
					x => x.InputWithId("searchJurisdiction").SetTo("Bosque County"),
					x => x.InputWithId("searchAccountNumber").SetTo("R17556")
				)
				.SearchWithSingleSelect()
				.UiState(
					x => x.RadioOptionsWithName("accounts").First().ClickAndWaitForAngular()
				)
				.AddReturnsToNewPropertyAccount(caseDetailPageWrapper)
				.UiState(
					x => x.get_error_message_angular("The property account you selected is already in this Case.")
				);
		}

		private IBrowserContext _browserContext;

		protected override void BeforeEachTest()
		{
			base.BeforeEachTest();
			EnterprisePropertyAccountData.Populate("BosqueDataload.data");
			EnterprisePropertyAccountData.Populate("LimeStoneCountyDataload.data");

			_browserContext = Start.GetBrowserContext();
		}

		[Test][Retry(2)]
		public void CreateTractPropertyAccount()
		{
			Test.Verify(
				start_on_the_TractPropertyAccount_New_page,
				set_account_number_to_random_value,
				pick_a_random_property_type,
				set_the_jurisdiction_to_a_random_value,
				click_the__Save__button,
				should_be_on_the_TractPropertyAccount_Edit_page,
				should_get_a_save_TractPropertyAccount_success_message);
		}

		private void click_the__Save__button()
		{
			_browserContext.ButtonWithId("btnSave").ClickAndWaitForAngular();
		}

		private void pick_a_random_property_type()
		{
			_browserContext.InputWithLabel("Property Type: ").SelectAnyOptionExcept("Select");
		}

		private void set_account_number_to_random_value()
		{
			_browserContext.InputWithLabel("Account Number: ").SetTo(Guid.NewGuid().ToString());
		}

		private void set_the_jurisdiction_to_a_random_value()
		{
			_browserContext.InputWithLabel("Jurisdiction: ").SelectAnyOptionExcept("Select");
		}

		private void should_be_on_the_TractPropertyAccount_Edit_page()
		{
			_browserContext.WaitForSpinnerToHide();
			_browserContext.is_on_Edit_Tract_Property_Account_page();
		}

		private void should_get_a_save_TractPropertyAccount_success_message()
		{
			_browserContext.get_save_success_message_angular<Core.Domain.TractPropertyAccount>();
		}

		private static void start_on_the_TractPropertyAccount_New_page()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount()
				.UiState(x => x.WaitForSpinnerToHide());
		}
	}
}
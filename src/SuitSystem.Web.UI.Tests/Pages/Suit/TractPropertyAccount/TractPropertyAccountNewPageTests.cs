using System;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.TractPropertyAccount
{
	[TestFixture]
	public class TractPropertyAccountNewPageTests : BrowserTestBase
	{
		private IBrowserContext _browserContext;

        protected override void BeforeFirstTest()
        {
            base.BeforeFirstTest();
            PreserveRavenDb = true;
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

		[Test][Retry(2)]
		public void Given_suit_property_account_added_manually__Should_not_show_View_in_Enterprise_link_for_that_property_account()
		{
			Start.OnHomePage()
					.Suits().CreateNewCase().FillMinimalFieldsWithCounty("Bosque").Save()
				.ReturnToCaseDetail()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount()
				.UiState(
					x => x.WaitUntil(y=>y.TextBoxWithLabel("Account Number: ").Exists().IsTrue),
					x => x.Set("Account Number: ").SetTo("ABC132"),
					x => x.Set("Property Type: ").SetTo(PropertyAccountType.Real.Description),
					x => x.Set("Jurisdiction: ").SetTo("Bosque County")
				)
				.Save()
				.UiState(
					x => x.NavigationControlWithId("lnkViewInEnterprise").Exists().ShouldBeFalse()
				);
		}

		[Test][Retry(2)]
		public void Given_property_account_added_from_Enterprise_Search__Should_show_View_in_Enterprise_link_for_that_property_account()
		{
			var caseDetailPageWrapper = Start.OnHomePage()
				.Suits().CreateNewCase().FillMinimalFieldsWithCounty("Bosque").Save().ReturnToCaseDetail();
			caseDetailPageWrapper
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().AddFromEnterpriseSearch()
				.UiState(
					x => x.InputWithId("searchAccountNumber").SetTo("R*")
				)
				.SearchWithSingleSelect()
				.UiState(
					x => x.RadioOptionsWithName("accounts").First().ClickAndWaitForAngular()
				)
				.AddReturnsToNewPropertyAccount(caseDetailPageWrapper)
				.Save()
				.UiState(
					x => x.NavigationControlWithId("lnkViewAccountDetails").IsVisible().ShouldBeTrue()
				);
		}

		[Test][Retry(2)]
		public void Given_Save_after_a_PropertyAccount_is_added_from_Enterprise_lookup__should_return_error_message_if_a_PropertyAccount_with_the_same_Enterprise_Id_exists_in_a_different_Tract_on_the_case()
		{
			var caseDetailPageWrapper =
				Start.OnHomePage()
					.Suits().CreateNewCase().FillMinimalFieldsWithCounty("Bosque").Save().ReturnToCaseDetail();
			caseDetailPageWrapper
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
				.AddReturnsToNewPropertyAccount(caseDetailPageWrapper)
				.Save()
				.ReturnToCase()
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
				.AddReturnsToNewPropertyAccount(caseDetailPageWrapper)
				.UiState(
					x => x.get_error_message_angular(PopulateTractPropertyAccountFromRavenDbPropertyAccountAngular.ErrorThePropertyAccountYouSelectedIsAlreadyInThisCase)
				);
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
            _browserContext.WaitUntil(x => x.InputWithLabel("Account Number:").IsVisible().IsTrue);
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
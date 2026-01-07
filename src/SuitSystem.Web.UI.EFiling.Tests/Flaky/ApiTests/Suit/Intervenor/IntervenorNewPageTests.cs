using System;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using NUnit.Framework;

using OpenQA.Selenium;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers;
using SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Suits.Answer;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.EFiling.Tests.Flaky.ApiTests.Suit.Intervenor
{
	[TestFixture]
	public class IntervenorNewPageTests : BaseBrowserTestWithCanChangeLookupDataPermission
	{
		private IBrowserContext _browserContext;
		private const string CountyName = "Anderson";

		protected override void BeforeEachTest()
		{
			_browserContext = Start.GetBrowserContext();
		}

		[Test][Retry(2)]
        public void CreateNonMvbaClient()
        {
            if (IgnoreEfilingTests__due_to_ECF4_code_and_ECF5_on_stage)
            {
                return;
            }
            Start
				.OnHomePage().Menu().Reference().Counties()
				.EditCountyWithName(CountyName)
				.OpenCaseConfiguration()
				.EnableEfiling(true)
				.EnableEfilingLink(true)
				.SetUpCaseConfiguration(EFileTexasSettingConstants.CountyCourt)
				.SetUpSuitCaseType(EFileTexasSettingConstants.SuitCaseType2)
				.SaveCaseConfiguration();

			Test.Static()
				.When(the_test_completes)
				.With(start_on_the_Intervenor_New_page)
				.With(select_non_Mvba_client)
				.With(set_the_Intervenor_name_to_Bob)
				.With(search_icon_for_attorney_not_visible)
				.With(search_no_name_service_contacts)
				.With(go_back_to_case_and_return_to_intervenor_page)
				.With(select_non_Mvba_client)
				.With(set_the_Intervenor_name_to_Bob)
				.With(search_icon_for_attorney_not_visible)
				.With(attorney_name_populated)
				.With(search_icon_for_attorney_visible)
				.With(search_service_contacts)
				.With(click_the__Save__button)
				.Should(be_on_the_Intervenor_Edit_page)
				.Should(get_a_save_Intervenor_success_message)
				.Verify();
		}

		private void search_icon_for_attorney_not_visible()
		{
			_browserContext.NavigationControlWithId("lnkSearchAttorneys").ShouldNotBeVisible();
		}

		private void search_icon_for_attorney_visible()
		{
			_browserContext.NavigationControlWithId("lnkSearchAttorneys").ShouldBeVisible();
		}

		private void attorney_name_populated()
		{
			SuitPlaintiffEditPageWrapper.CreateCachedAttorneyServiceResult(new ServiceContact{FirstName = "John", LastName = "Smith", Email = "john.smith@mvbalaw.com", ServiceContactID = "x"});
			_browserContext.InputWithId("attorney_name").SetTo("John Smith");
		}

		private void search_no_name_service_contacts()
		{
			_browserContext.NavigationControlWithId("btnServiceContactNameSearch").ClickAndWaitForAngular();
			_browserContext.WaitForSpinnerToHide();
			_browserContext.DivsWithClassName("text-danger").FirstOrDefault()?.Text().ShouldBeEqualTo(SearchServiceContactsAngular.PleaseEnterANameEmailAndOrFirmName);
			_browserContext.WaitUntil(y => y.ButtonWithId("btnServiceContactGuidCancel").IsVisible().IsTrue);
			_browserContext.ButtonWithId("btnServiceContactGuidCancel").ClickAndWaitForAngular();
			_browserContext.WaitForSpinnerToHide();
		}

		private void search_service_contacts()
		{
			_browserContext.WaitUntil(x => x.NavigationControlWithId("btnServiceContactNameSearch").Exists().IsTrue);
			_browserContext.NavigationControlWithId("btnServiceContactNameSearch").ClickAndWaitForAngular();
			_browserContext.WaitUntil(x => x.InputWithId("serviceContactSearchFirmName").IsVisible().IsTrue);
			_browserContext.RadioOptionWithId("serviceContactSearchResultId_0").SelectIt();
			_browserContext.WaitUntil(y => y.NavigationControlWithId("btnAddServiceContact2").IsVisible().IsTrue);
			_browserContext.NavigationControlWithId("btnAddServiceContact2").ClickAndWaitForAngular();
		}

		private void be_on_the_Intervenor_Edit_page()
		{
			_browserContext.is_on_Edit_Intervenor_page();
		}

		private void click_the__Save__button()
		{
			_browserContext.ButtonWithText("Save").ClickAndWaitForAngular();
		}

		private void get_a_save_Intervenor_success_message()
		{
			_browserContext.get_success_message_angular("Intervenor was successfully saved");
		}

		private void select_non_Mvba_client()
		{
			_browserContext.InputWithLabel("Client: ").SetTo(ClientType.NonMvbaClient.Description);
		}

		private void set_the_Intervenor_name_to_Bob()
		{
			_browserContext.InputWithLabel("Name: ").SetTo("Bob I " + DateTime.Today.DayOfWeek);
		}

		private void go_back_to_case_and_return_to_intervenor_page()
		{
			_browserContext.NavigationControlWithId("btnReturnToCase").ClickAndWaitForAngular();
			_browserContext.WaitUntil(y => y.DivWithId("unSavedChanges").IsVisible().IsTrue);
			_browserContext.DivWithId("unSavedChanges").Element.FindElement(By.Id("unSavedChanges_btnConfirm")).Click();
			_browserContext.WaitForSpinnerToHide();
            SuitCaseDetailPageWrapper.Controls.AddIntervenor(_browserContext).Click();
			_browserContext.WaitForSpinnerToHide();
		}

		private static void start_on_the_Intervenor_New_page()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFieldsWithCounty(CountyName).Save()
				.ReturnToCaseDetail()
				.NewIntervenor();
		}

		private static void the_test_completes()
		{
		}
	}
}
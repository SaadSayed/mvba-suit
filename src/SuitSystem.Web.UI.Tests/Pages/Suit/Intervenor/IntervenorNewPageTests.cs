using System;

using FluentAssert;

using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Intervenor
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
		public void CreateMvbaClient()
		{
			Test.Static()
				.When(the_test_completes)
				.With(start_on_the_Intervenor_New_page_with_tract_property_account)
				.With(select_Mvba_client)
				.With(click_the__Save__button)
				.Should(be_on_the_Intervenor_Edit_page)
				.Should(get_a_save_Intervenor_success_message)
				.Verify();
		}

		[Test][Retry(2)]
		public void CreateOneMvbaClientAndOneNonMvbaClient()
		{
			Test.Static()
				.When(the_test_completes)
				.With(start_on_the_Intervenor_New_page)
				.With(select_Mvba_client)
				.With(click_the__Save__button)
				.With(click_the__Add_New__button)
				.With(select_non_Mvba_client)
				.With(set_the_Intervenor_name_to_Bob)
				.With(click_the__Save__button)
				.Should(be_on_the_Intervenor_Edit_page)
				.Should(get_a_save_Intervenor_success_message)
				.Verify();
		}

		private void be_on_the_Intervenor_Edit_page()
		{
			_browserContext.is_on_Edit_Intervenor_page();
		}

		private void click_the__Add_New__button()
		{
			_browserContext.LinkWithId("lnkAddNew").ClickAndWaitForAngular();
		}

		private void click_the__Save__button()
		{
			_browserContext.ButtonWithText("Save").ClickAndWaitForAngular();
		}

		private void get_a_save_Intervenor_success_message()
		{
			_browserContext.get_save_success_message_angular<Party>();
		}

		private void select_Mvba_client()
		{
			_browserContext.InputWithLabel("Client: ").SelectAnyOptionExcept("Select", ClientType.NonMvbaClient.Description);
		}

		private void select_non_Mvba_client()
		{
			_browserContext.InputWithLabel("Client: ").SetTo(ClientType.NonMvbaClient.Description);
		}

		private void set_the_Intervenor_name_to_Bob()
		{
			_browserContext.InputWithLabel("Name: ").SetTo("Bob I " + DateTime.Today.DayOfWeek);
		}

		private static void start_on_the_Intervenor_New_page()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFieldsWithCounty(CountyName).Save()
				.ReturnToCaseDetail()
				.NewIntervenor();
		}

		private static void start_on_the_Intervenor_New_page_with_tract_property_account()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save()
				.ReturnToCase()
				.NewIntervenor();
		}

		private static void the_test_completes()
		{
		}
	}
}
using System.Linq;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Search
{
	[UsedImplicitly]
	public class NewSuitTractEnterprisePropertyAccountSearchTests
	{
		[TestFixture]
		public class AddSuitTractFromEnterpriseSearch : BrowserTestBase
		{
            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
				EnterprisePropertyAccountData.Populate("BosqueDataload.data");
			}

			[Test][Retry(2)]
			public void Given_a_property_account_is_selected_from_enterprise_search__should_add_a_new_tract()
			{
				var caseDetailPageWrapper = Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty("Bosque")
					.Save()
					.ReturnToCaseDetail();

				caseDetailPageWrapper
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
						x => x.WaitForSpinnerToHide(),
						x => x.InputWithLabel("Account Number:").ShouldNotBeEmpty(),
						x => x.NavigationControlWithId("btnSearchPropertyAccounts").Exists().ShouldBeTrue(),
						x => x.NavigationControlWithId("btnSave").ClickAndWaitForAngular(),
						x => x.WaitForSpinnerToHide(),
						x => x.get_save_success_message_angular<Tract>(),
						x => x.TableWithId("propertyAccounts").Rows().First().MoveMouseToIt(),
						x => x.LinkWithId("lnkViewAccountDetails").Exists().ShouldBeTrue()
					);
			}
		}

		[TestFixture]
		public class When_search_is_attempted : BrowserTestBase
		{
            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
				EnterprisePropertyAccountData.Populate("BosqueDataload.data");
			}

			[Test][Retry(2)]
			public void Given_a_county_and_name_and_Search_is_clicked__should_return_search_results()
			{
				var caseDetailPageWrapper = Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty("Bosque")
					.Save()
					.ReturnToCaseDetail();

				caseDetailPageWrapper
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
						x => x.WaitForSpinnerToHide(),
						x => x.InputWithLabel("Account Number:").ShouldNotBeEmpty(),
						x => x.NavigationControlWithId("btnSearchPropertyAccounts").Exists().ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Given_a_county_and_name_and_enter_key_is_pressed__should_return_search_results()
			{
				var caseDetailPageWrapper = Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty("Bosque")
					.Save()
					.ReturnToCaseDetail();

				caseDetailPageWrapper
					.NewTract()
					.AddFromEnterpriseSearch()
					.UiState(
						x => x.InputWithLabel("Jurisdiction:").SetTo("Bosque County"),
						x => x.InputWithLabel("Name:").SetTo("Jones").Newline(),
						x => x.WaitUntil(y => y.TableWithId("lstEnterprisePropertyAccounts").IsVisible().IsTrue, 360, "wait for search result table to show"),
						x => x.WaitUntil(y => y.InputWithId("selectAllAccounts").IsVisible().IsTrue, errorMessage: "wait for search result item to show", secondsToWait: 30),
						x => x.CheckBoxesWithName("accounts").First().CheckIt(),
						x => x.NavigationControlWithId("btnAddAccounts").ClickAndWaitForAngular(),
						x => x.WaitForSpinnerToHide(),
						x => x.InputWithLabel("Account Number:").ShouldNotBeEmpty(),
						x => x.NavigationControlWithId("btnSearchPropertyAccounts").Exists().ShouldBeTrue()
					);
			}
		}
	}
}
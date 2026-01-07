using System.Linq;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Pages.Search
{
	[UsedImplicitly]
	public class NewBankruptcyTractEnterprisePropertyAccountSearchTests
	{
		[TestFixture]
		public class AddBankruptcyTractFromEnterpriseSearch : BaseBrowserTestWithCanChangeBankruptciesPermission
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
					.OnTheNewBankruptcyPage()
					.FillPacerData()
					.UiState(
						x => x.TextBoxWithId("pacerSummary").KeyboardSelectAll().KeyboardCopy()
					).SaveWithPacerData()
					.ReturnToBankruptcyCaseDetails();

				caseDetailPageWrapper
					.NewTract()
					.AddFromEnterpriseSearch()
					.UiState(
						x => x.InputWithId("searchJurisdiction").SetTo("Bosque County"),
						x => x.InputWithLabel("Name:").SetTo("Jones").Newline(),
						x => x.WaitUntil(y => y.CheckBoxesWithName("accounts").Any(), errorMessage: "wait for search results"),
						x => x.CheckBoxesWithName("accounts").First().ClickAndWaitForAngular(),
						x => EnterprisePropertySearchModalWrapper.Controls.AddAccounts(x).Click(),
                        x => x.WaitUntil(y => !y.InputWithLabel("Account Number:").HasTextValue(""), errorMessage: "wait for search results top populate tract"),
						x => x.InputWithLabel("Account Number:").ShouldNotBeEmpty(),
						x => EnterprisePropertySearchModalWrapper.Controls.SearchPropertyAccounts(x).Exists().ShouldBeTrue(),
						x => EnterprisePropertySearchModalWrapper.Controls.Save(x).Click(),
						x => x.get_save_success_message_angular<BankruptcyTract>(),
						x => x.WaitUntil(y=>y.TableWithId("propertyAccounts").Exists().IsTrue),
						x => x.WaitUntil(y=>y.TableWithId("propertyAccounts").Rows().Any()),
						x => x.TableWithId("propertyAccounts").Rows().First().MoveMouseToIt(),
						x => BankruptcyTractEditPageWrapper.Controls.ViewAccountDetails(x).IsVisible().ShouldBeTrue()
					);
			}
		}

		[TestFixture]
		public class When_search_is_attempted : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
				EnterprisePropertyAccountData.Populate("BosqueDataload.data");
			}

			[Test][Retry(2)]
			public void Given_a_cancel_button_is_clicked__should_reset_button_from_Processing()
			{
				var caseDetailPageWrapper = Start
					.OnTheNewBankruptcyPage()
					.FillPacerData()
					.UiState(
						x => x.TextBoxWithId("pacerSummary").KeyboardSelectAll().KeyboardCopy()
					).SaveWithPacerData()
					.ReturnToBankruptcyCaseDetails();

				caseDetailPageWrapper
					.NewTract()
					.AddFromEnterpriseSearch()
					.CancelReturnsToNewBankruptcyTract(caseDetailPageWrapper)
					.UiState(
						x => x.NavigationControlWithId("btnSearchPropertyAccounts").Exists().ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Given_a_county_and_name_and_Search_is_clicked__should_return_search_results()
			{
				var caseDetailPageWrapper = Start
					.OnTheNewBankruptcyPage()
					.FillPacerData()
					.UiState(
						x => x.TextBoxWithId("pacerSummary").KeyboardSelectAll().KeyboardCopy()
					).SaveWithPacerData()
					.ReturnToBankruptcyCaseDetails();

				caseDetailPageWrapper
					.NewTract()
					.AddFromEnterpriseSearch()
					.UiState(
						x => x.InputWithId("searchJurisdiction").SetTo("Bosque County"),
						x => x.InputWithLabel("Name:").SetTo("Jones")
					)
					.SearchWithMultipleSelect()
					.UiState(
						x => x.CheckBoxesWithName("accounts").First().ClickAndWaitForAngular(),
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
					.OnTheNewBankruptcyPage()
					.FillPacerData()
					.UiState(
						x => x.TextBoxWithId("pacerSummary").KeyboardSelectAll().KeyboardCopy()
					).SaveWithPacerData()
					.ReturnToBankruptcyCaseDetails();

				caseDetailPageWrapper
					.NewTract()
					.AddFromEnterpriseSearch()
					.UiState(
						x => x.InputWithId("searchJurisdiction").SetTo("Bosque County"),
						x => x.InputWithLabel("Name:").SetTo("Jones").Newline(),
						x => x.WaitUntil(y => y.CheckBoxesWithName("accounts").Any(), errorMessage: "wait for search results"),
						x => x.CheckBoxesWithName("accounts").First().ClickAndWaitForAngular(),
						x => x.NavigationControlWithId("btnAddAccounts").ClickAndWaitForAngular(),
						x => x.WaitForSpinnerToHide(),
						x => x.InputWithLabel("Account Number:").ShouldNotBeEmpty(),
						x => x.NavigationControlWithId("btnSearchPropertyAccounts").Exists().ShouldBeTrue()
					);
			}
		}
	}
}
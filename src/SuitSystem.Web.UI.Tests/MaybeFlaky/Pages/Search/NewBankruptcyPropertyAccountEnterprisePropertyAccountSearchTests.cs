using System.Linq;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Search
{
	[UsedImplicitly]
	public class NewBankruptcyPropertyAccountEnterprisePropertyAccountSearchTests
	{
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
					.FillMinimalFields()
					.Save()
					.AddNew_PropertyAccount()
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
					.FillMinimalFields()
					.Save()
					.AddNew_PropertyAccount()
					.AddFromEnterpriseSearch()
					.UiState(
						x => x.InputWithId("searchJurisdiction").SetTo("Bosque County"),
						x => x.InputWithLabel("Name:").SetTo("Jones")
					)
					.SearchWithSingleSelect()
					.UiState(
						x => x.RadioOptionsWithName("accounts").First().ClickAndWaitForAngular(),
						x => x.NavigationControlWithId("btnAddAccounts").ClickAndWaitForAngular(),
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
					.FillMinimalFields()
					.Save()
					.AddNew_PropertyAccount()
					.AddFromEnterpriseSearch()
					.UiState(
						x => x.InputWithId("searchJurisdiction").SetTo("Bosque County"),
						x => x.InputWithLabel("Name:").SetTo("Jones").Newline(),
						x => x.WaitUntil(y => y.TableWithId("lstEnterprisePropertyAccounts").IsVisible().IsTrue, 360, "wait for search result table to show"),
						x => x.WaitUntil(y => x.RadioOptionsWithName("accounts").Any(), 360, "wait for radio options to show"),
						x => x.RadioOptionsWithName("accounts").First().ClickAndWaitForAngular(),
						x => x.NavigationControlWithId("btnAddAccounts").ClickAndWaitForAngular(),
						x => x.InputWithLabel("Account Number:").ShouldNotBeEmpty(),
						x => x.NavigationControlWithId("btnSearchPropertyAccounts").Exists().ShouldBeTrue()
					);
			}
		}
	}
}
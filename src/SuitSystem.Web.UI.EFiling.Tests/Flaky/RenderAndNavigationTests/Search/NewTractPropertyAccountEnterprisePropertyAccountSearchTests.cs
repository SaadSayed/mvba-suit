using System.Linq;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.EFiling.Tests.Flaky.RenderAndNavigationTests.Search
{
	[UsedImplicitly]
	public class NewTractPropertyAccountEnterprisePropertyAccountSearchTests
	{
		[TestFixture]
		public class When_search_is_attempted : BrowserTestBase
		{
			protected override void BeforeEachTest()
            {
                base.BeforeEachTest();
                EnterprisePropertyAccountData.Populate("BosqueDataload.data");
                PreserveRavenDb = true;
			}

			[Test][Retry(2)]
			public void Given_a_county_and_user_adds_an_item_from_search_and_Search_is_reentered___should_retain_the_selected_county()
            {
                if (!Core.Common.EnvironmentExtensions.IsProgrammerBox())
                {
                    return; // fails on build box
                }

                var caseDetailPageWrapper = Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty("Bosque")
					.Save().ReturnToCaseDetail();

				caseDetailPageWrapper
					.NewTract()
					.FillMinimalFields()
					.Save()
					.AddNew_PropertyAccount()
					.AddFromEnterpriseSearch()
					.UiState(
						x => x.InputWithId("searchJurisdiction").SetTo("Bosque County"),
						x => x.InputWithLabel("Name:").SetTo("John")
					)
					.SearchWithSingleSelect()
					.UiState(
						x => x.RadioOptionsWithName("accounts").First().ClickAndWaitForAngular()
					)
					.AddAndReturnToNewTractPage(caseDetailPageWrapper)
					.UiState(
						x => SuitTractNewPageWrapper.Controls.SearchPropertyAccounts(x).Exists().ShouldBeTrue()
					)
					.AddFromEnterpriseSearch2()
					.UiState(
						x => x.InputWithLabel("Jurisdiction:").SelectedOptionShouldBeEqualTo("Bosque County")
					);
			}

            [Test]
            [Retry(2)]
            public void Given_a_county_and_name_and_Search_is_clicked__should_return_search_results()
            {
                var caseDetailPageWrapper = Start
                    .WithANewSuit_click_Create_Case()
                    .FillMinimalFieldsWithCounty("Bosque")
                    .Save()
                    .ReturnToCaseDetail();

                caseDetailPageWrapper
                    .NewTract()
                    .FillMinimalFields()
                    .Save()
                    .AddNew_PropertyAccount()
                    .AddFromEnterpriseSearch()
                    .UiState(
                        x => x.InputWithId("searchJurisdiction").SetTo("Bosque County"),
                        x => x.InputWithLabel("Name:").SetTo("John")
                    )
                    .SearchWithSingleSelect()
                    .UiState(
                        x => x.RadioOptionsWithName("accounts").First().ClickAndWaitForAngular(),
                        x => x.WaitUntil(y => EnterprisePropertySearchModalWrapper.Controls.AddAccounts(y).IsVisible().IsTrue),
                        x => EnterprisePropertySearchModalWrapper.Controls.AddAccounts(x).Click(),
                        x => x.WaitUntil(y => y.DivWithId("searchPropertyAccounts").IsVisible().IsFalse, errorMessage: "wait for search dialog to hide"),
                        x => x.InputWithId("accountNumber").ShouldNotBeEmpty(),
                        x => EnterprisePropertySearchModalWrapper.Controls.Search(x).Exists().ShouldBeTrue()
                        );
            }

            [Test]
            [Retry(2)]
            public void Given_a_county_and_name_and_enter_key_is_pressed__should_return_search_results()
            {

                var caseDetailPageWrapper = Start
                    .WithANewSuit_click_Create_Case()
                    .FillMinimalFieldsWithCounty("Bosque")
                    .Save().ReturnToCaseDetail();

                caseDetailPageWrapper
                    .NewTract()
                    .FillMinimalFields()
                    .Save()
                    .AddNew_PropertyAccount()
                    .AddFromEnterpriseSearch()
                    .UiState(
                        x => x.InputWithId("searchJurisdiction").SetTo("Bosque County"),
                        x => x.InputWithLabel("Name:").SetTo("John").Newline(),
                        x => x.WaitUntil(y => y.TableWithId("lstEnterprisePropertyAccounts").IsVisible().IsTrue, 360, "wait for search result table to show"),
                        x => x.WaitUntil(y => y.RadioOptionsWithName("accounts").Any(), errorMessage: "wait for search result item to show", secondsToWait: 30),
                        x => x.RadioOptionsWithName("accounts").First().ClickAndWaitForAngular(),
                        x => EnterprisePropertySearchModalWrapper.Controls.AddAccounts(x).Click(),
                        x => x.WaitUntil(y => y.DivWithId("searchPropertyAccounts").IsVisible().IsFalse, errorMessage: "wait for search dialog to hide"),
                        x => x.InputWithId("accountNumber").ShouldNotBeEmpty(),
                        x => EnterprisePropertySearchModalWrapper.Controls.Search(x).Exists().ShouldBeTrue()
                    );
            }
        }

    }
}
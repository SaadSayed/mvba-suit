using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.Tests.Controllers.SearchControllerTests;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.AdvancedCaseSearch
{
    [UsedImplicitly]
    public class AdvancedSearchPageTests
    {
        [TestFixture]
        public class When_asked_to_Search_by_citation : BrowserTestBase
        {
            protected override void BeforeEachTest()
            {
                base.BeforeEachTest();
                AdvancedSearchData.Populate();
            }

            [Test][Retry(2)]
            public void Should_display_appropriate_search_fields()
            {
                Start
                    .OnHomePage().Menu().Cases().AdvancedSearch()
                    .SelectCitation()
                    .UiState(
                        x =>
                        {
                            x.MultiSelectWithLabel("Plaintiff/Intervenor Jurisdictions:").IsVisible().ShouldBeTrue();
                            x.MultiSelectWithLabel("Filing Counties:").IsVisible().ShouldBeTrue();
                            x.TextBoxWithId("filingDateRangeTo").ShouldBeVisible();
                            x.TextBoxWithId("citationDateRangeTo").ShouldBeVisible();
                            x.TextBoxWithId("judgmentDateRangeFrom").ShouldNotBeVisible();
                            x.TextBoxWithId("judgmentDateRangeTo").ShouldNotBeVisible();
                            x.TextBoxWithId("createDateRangeTo").ShouldNotBeVisible();
                            x.MultiSelectWithLabel("Courts:").IsVisible().ShouldBeTrue();
                            x.MultiSelectWithLabel("Outcomes:").IsVisible().ShouldBeTrue();
                            x.MultiSelectWithLabel("Case Status:").IsVisible().ShouldBeFalse();
                            x.DropDownListWithId("sortBy1").IsVisible().ShouldBeFalse();
                            x.DropDownListWithId("sortBy1c").IsVisible().ShouldBeTrue();
                            x.DropDownListWithId("sortBy1c").ShouldHaveOption("Citation Date");
                            x.DropDownListWithId("sortBy1c").ShouldNotHaveOption("Create Date");
                            x.DropDownListWithId("sortBy1c").ShouldNotHaveOption("Judgment Date");
                        });
            }
        }

        [TestFixture]
        public class When_asked_to_Search_by_case : BrowserTestBase
        {
            protected override void BeforeEachTest()
            {
                base.BeforeEachTest();
                AdvancedSearchData.Populate(true);
            }

            [Test][Retry(2)]
            public void Should_display_appropriate_search_fields()
            {
                Start
                .OnHomePage().Menu().Cases().AdvancedSearch()
                .UiState(
                    x =>
                    {
                        x.MultiSelectWithLabel("Plaintiff/Intervenor Jurisdictions:").IsVisible().ShouldBeTrue();
                        x.MultiSelectWithLabel("Filing Counties:").IsVisible().ShouldBeTrue();
                        x.TextBoxWithId("filingDateRangeTo").ShouldBeVisible();
                        x.TextBoxWithId("judgmentDateRangeFrom").ShouldBeVisible();
                        x.TextBoxWithId("judgmentDateRangeTo").ShouldBeVisible();
                        x.TextBoxWithId("createDateRangeTo").ShouldBeVisible();
                        x.TextBoxWithId("citationDateRangeTo").ShouldNotBeVisible();
                        x.MultiSelectWithLabel("Courts:").IsVisible().ShouldBeTrue();
                        x.MultiSelectWithLabel("Case Status:").IsVisible().ShouldBeTrue();
                        x.MultiSelectWithLabel("Outcomes:").IsVisible().ShouldBeFalse();
                        x.DropDownListWithId("sortBy1").IsVisible().ShouldBeTrue();
                        x.DropDownListWithId("sortBy1c").IsVisible().ShouldBeFalse();
                        x.DropDownListWithId("sortBy1").ShouldHaveOption("Create Date");
                        x.DropDownListWithId("sortBy1").ShouldHaveOption("Judgment Date");
                        x.DropDownListWithId("sortBy1").ShouldNotHaveOption("Citation Date");
                    });
            }

            [Test][Retry(2)]
            public void Should_download_cases()
            {
                Start
                    .OnHomePage().Menu().Cases().AdvancedSearch()
                    .SelectJurisdictions("Anderson County")
                    .Download()
                    .UiState(x =>
                    {
                        x.WaitForSpinnerToHide();
                        x.get_success_message_angular("Export file is ready to be downloaded...");
                    });
            }

            [Test][Retry(2)]
            public void Should_download_selected_cases()
            {
                Start
                    .OnHomePage().Menu().Cases().AdvancedSearch()
                    .SelectJurisdictions("Anderson County")
                    .Search()
                    .UiState(x => x.WaitForSpinnerToHide())
                    .UiState(x => x.CheckBoxesWithName("cases").First().CheckIt())
                    .UiState(x => x.NavigationControlWithId("btnDownload").ClickAndWaitForAngular())
                    .UiState(x => x.NavigationControlWithId("btnDownloadSelectedCsv").ClickAndWaitForAngular())
                    .UiState(x =>
                    {
                        x.WaitForSpinnerToHide();
                        x.get_success_message_angular("Export file is ready to be downloaded...");
                    });
            }

            [Test][Retry(2)]
            public void When_there_are_no_working_sets()
            {
                Start
                    .OnHomePage().Menu().Cases().AdvancedSearch()
                    .SelectJurisdictions("Anderson County")
                    .Search()
                    .UiState(
                        x =>
                        {
                            x.SpanWithId("searchResultsMessage").ShouldContainText("Search returned 2 results");
                            var rows = x.DivsWithClassName("caseDetailsRow").ToList();
                            rows.Any(y => y.Text().Contains("Styling: P1 vs. D1").IsTrue).ShouldBeTrue();
                            var cases = x.CheckBoxesWithName("cases");
                            cases.First().CheckIt();
                            x.ButtonWithText("No Working Sets!").ShouldBeVisible();
                        });
            }

            [Test][Retry(2)]
            public void When_you_add_a_case_to_working_set()
            {
                Start
                    .OnHomePage().Menu().Cases().AdvancedSearch()
                    .SelectJurisdictions("Anderson County")
                    .Search()
                    .UiState(
                        x =>
                        {
                            x.SpanWithId("searchResultsMessage").ShouldContainText("Search returned 2 results");
                            var rows = x.DivsWithClassName("caseDetailsRow").ToList();
                            rows.Any(y => y.Text().Contains("Styling: P1 vs. D1").IsTrue).ShouldBeTrue();
                            var cases = x.CheckBoxesWithName("cases");
                            cases.First().CheckIt();
                            x.ButtonWithText("No Working Sets!").ShouldBeVisible();
                            x.LinkWithId("lnkCases").ClickAndWaitForAngular();
                            x.LinkWithId("lnkAddWorkingSet").ClickAndWaitForAngular();
                            x.WaitUntil(y => y.DivWithId("addWorkingSetModal").IsVisible().IsTrue);
                            x.TextBoxWithId("workingSetName").SetTo("W1");
                            x.ButtonWithText("Add").ClickAndWaitForAngular();
                            x.get_success_message_angular("Working Set was successfully saved.");
                            x.ButtonWithText("Add to W1 (Normal)").ClickAndWaitForAngular();
                            x.get_success_message_angular("Cases have been successfully added to Working Set: W1");
                            x.LinkWithId("lnkCases").ClickAndWaitForAngular();
                            x.LinkWithId("lnkWorkingSets").ClickAndWaitForAngular();
                            x.CheckBoxWithId("selectAll_workingSetIds").CheckIt();
                            x.ButtonWithText("Remove from My Working Sets").ClickAndWaitForAngular();
                            x.ButtonWithText("Yes").ClickAndWaitForAngular();
                            x.get_success_message_angular("Working sets were successfully removed");
                        });
            }

            [Test][Retry(2)]
            public void When_asked_to_return_anderson_county_and_269th_district_court_cases()
            {
                Start
                    .OnHomePage().Menu().Cases().AdvancedSearch()
                    .CheckIntervention()
                    .SelectCounties("Anderson")
                    .SelectCourts("369th Judicial District")
                    .Search()
                    .UiState(
                        x =>
                        {
                            x.SpanWithId("searchResultsMessage").ShouldContainText("Search returned 1 results");
                            var rows = x.DivsWithClassName("caseDetailsRow").ToList();
                            rows.Any(y => y.Text().Contains("Styling: P1 vs. D1").IsTrue).ShouldBeTrue();
                        });
            }
        }
    }
}
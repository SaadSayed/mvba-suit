using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Bankruptcy.Tract
{
    [UsedImplicitly]
    public class BankruptcyTractMergePageTests
    {
        [TestFixture]
        public class When_merging_Tracts : BaseBrowserTestWithCanChangeBankruptciesPermission
        {
            [Test][Retry(2)]
            public void Given_tracts_having_different_numbers_should_save_the_Tracts()
            {
                Start
                    .OnTheNewBankruptcyPage()
                    .FillPacerData()
                    .SaveWithPacerData()
                    .ReturnToBankruptcyCaseDetails()
                    .NewTract().FillMinimalFields().Save()
                    .AddNew_PropertyAccount().FillMinimalFields().Save()
                    .ReturnToBankruptcyCase()
                    .NewTract().FillMinimalFields().Save()
                    .AddNew_PropertyAccount().FillMinimalFields().Save()
                    .ReturnToBankruptcyCase()
                    .MergeTracts()
                    .UiState(
                        x => x.CheckBoxesWithName("propertyAccountIds").ForEach(y => y.CheckIt())
                    )
                    .UiState(
                        x => MergeTractsPageWrapper.Controls.Merge(x).Click(),
                        x => x.WaitUntil(y => y.DivWithId("mergeTractModal").IsVisible().IsTrue),
                        x => x.WaitUntil(y => y.DropDownListWithLabel("Legal Description:").IsVisible().IsTrue),
                        x => x.WaitUntil(y => y.DropDownListWithLabel("Legal Description:").HasOption("Legal Description")),
                        x => x.ButtonWithId("btnMergeTracts").ClickAndWaitForAngular(),
                        x => x.WaitForPendingRequests(),
                        x => x.WaitForSpinnerToHide()
                    )
                    .UiState(
                        x => x.is_on_page_with_title("Merge Bankruptcy Tracts"),
                        x => x.get_success_message_angular("Bankruptcy Tracts were successfully merged")
                    )
                    .UiState(
                        x =>
                        {
                            x.WaitForSpinnerToHide();
                            var spanWrappers = x.SpansWithClassName("tractNumbers").Select(y => y.Text()).ToList();
                            spanWrappers.Count.ShouldBeEqualTo(2);
                            spanWrappers[0].ShouldBeEqualTo("1");
                            spanWrappers[1].ShouldBeEqualTo("1");
                        });
            }
        }

        [TestFixture]
        public class When_ordering_a_tract : BaseBrowserTestWithCanChangeBankruptciesPermission
        {
            [Test][Retry(2)]
            public void Given_a_list_of_tracts_should_order_them()
            {
                Start.OnTheNewBankruptcyPage()
                    .FillPacerData()
                    .SaveWithPacerData()
                    .ReturnToBankruptcyCaseDetails()
                    .NewTract().FillMinimalFields().Save()
                    .AddNew_PropertyAccount().FillMinimalFields().Save()
                    .ReturnToBankruptcyCase()
                    .NewTract().FillMinimalFields().Save()
                    .AddNew_PropertyAccount().FillMinimalFields().Save()
                    .ReturnToBankruptcyCase()
                    .SortTracts()
                    .UiState(
                        x => SortBankruptcyTractsPageWrapper.Controls.Sort(x).Click(),
                        x => x.WaitUntil(y => y.DivsWithClassName("sort-panel").Any()),
                        x => x.TextBoxes().First(y => y.Name == "sortOrder").SetTo("2 \n"),
                        x => x.WaitForSpinnerToHide(),
                        x => x.get_success_message_angular("Bankruptcy Tracts were successfully ordered")
                    )
                    .UiState(
                        x =>
                        {
                            x.TextBoxes().First(y => y.Name == "sortOrder").ShouldHaveTextValue("1");
                            x.TextBoxes().Last(y => y.Name == "sortOrder").ShouldHaveTextValue("2");
                        });
            }
        }
    }
}
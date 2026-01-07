using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Tract
{
	[UsedImplicitly]
	public class TractMergePageTests
	{
		[TestFixture]
		public class When_splitting_a_tract : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_tract_with_2_property_accounts__should_split_them_into_2_tracts()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFields().Save()
					.ReturnToCaseDetail()
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save()
					.ReturnToTractPage()
					.AddNew_PropertyAccount().FillMinimalFields().Save()
					.ReturnToTractPage()
					.UiState(
						x => x.LinkWithId("lnkSplitTract").ClickAndWaitForAngular(),
						x => x.WaitForSpinnerToHide(),
						x => x.CheckBoxesWithName("propertyAccountIds").First().CheckIt(),
						x => x.ButtonWithText("Split Tract").ClickAndWaitForAngular(),
						x => x.WaitForSpinnerToHide(),
						x => x.get_success_message_angular("Tract was successfully split")
					)
					.UiState(
						x =>
						{
							var spanWrappers = x.SpansWithClassName("tractNumbers").Select(y => y.Text()).ToList();
							spanWrappers.Count.ShouldBeEqualTo(2);
							spanWrappers.Any(y => y == "1").ShouldBeTrue();
							spanWrappers.Any(y => y == "2").ShouldBeTrue();
						});
			}
		}

		[TestFixture]
		public class When_ordering_a_tract : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_list_of_tracts_should_order_them()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFields().Save()
					.ReturnToCaseDetail()
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save()
					.ReturnToCase()
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save()
					.ReturnToCase()
					.UiState(
						x => x.LinkWithId("lnkSortTracts").ClickAndWaitForAngular(),
						x => x.WaitForPendingRequests(),
						x => x.ButtonWithText("Sort").ClickAndWaitForAngular(),
						x => x.WaitForPendingRequests(),
						x => x.WaitForSpinnerToHide(),
						x => x.WaitUntil(y=> y.TextBoxes().Any(z => z.Name == "sortOrder")),
						x =>
						{
							var textBox = x.TextBoxes().First(y => y.Name == "sortOrder").AsTextBox();
							textBox.SetTo("2");
							textBox.Blur();
						},
						x => x.WaitForSpinnerToHide(),
						x => x.get_success_message_angular("Tracts were successfully ordered")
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
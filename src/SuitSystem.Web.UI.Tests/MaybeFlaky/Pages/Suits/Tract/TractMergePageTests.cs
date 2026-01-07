using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Suits.Tract
{
	[UsedImplicitly]
	public class TractMergePageTests
	{
		[TestFixture]
		public class When_merging_Tracts : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_tracts_having_different_numbers_should_save_the_Tracts()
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
					.MergeTracts()
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.CheckBoxesWithName("propertyAccountIds").ForEach(y => y.CheckIt())
					)
					.UiState(
						x => MergeTractsPageWrapper.Controls.Merge(x).ClickAndWait(y => y.DivWithId("mergeTractModal").IsVisible().IsTrue),
						x => new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(1000)),
						x => x.NavigationControlWithId("btnMergeTracts").ClickAndWaitForAngular(),
						x => x.WaitForPendingRequests(),
						x => x.WaitForSpinnerToHide()
					)
					.UiState(
						x => x.is_on_page_with_title("Merge Tracts"),
						x => x.get_success_message_angular("Tracts were successfully merged")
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
	}
}
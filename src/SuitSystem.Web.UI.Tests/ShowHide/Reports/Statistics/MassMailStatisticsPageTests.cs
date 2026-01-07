using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.ShowHide.Reports.Statistics
{
	[UsedImplicitly]
	public class MassMailStatisticsPageTests
	{
		[TestFixture]
		public class When_just_arrived_on_the_MassMailStatistics_report_page : BrowserTestBase
		{
			private MassMailStatisticsPageWrapper _wrapper;

			protected override void BeforeFirstTest()
			{
				base.BeforeFirstTest();
				_wrapper = Start.OnHomePage().Statistics().SelectMassMail();
			}

			[Test][Retry(2)]
			public void Should_not_have_include_history_checkbox_visible()
			{
				_wrapper
					.UiState(
						x => StatisticsPageWrapper.Controls.MassMail.IncludeHistoryLabel(x).ShouldNotBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Should_not_have_subjurisdiction_selection_visible()
			{
				_wrapper
					.UiState(
						x => StatisticsPageWrapper.Controls.Subjurisdictions(x).Label().ShouldNotBeVisible()
					);
			}
		}
	}
}
using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.ShowHide.Reports.TEA
{
	[UsedImplicitly]
	public class TeaReportPageTests
	{
		[TestFixture]
		public class Show_hide_tests : BaseBrowserTestWithCanChangeTeaDataPermission
		{
			[Test][Retry(2)]
			public void Given_a_County_and_District_and_Year__Summary_Report_button_should_be_visible()
			{
				Start.OnHomePage()
					.TeaReports()
					.UiState(
						x => TeaReportPageWrapper.Controls.Counties(x).Select("Bosque"),
						x => TeaReportPageWrapper.Controls.SchoolDistricts(x).Select("Clifton ISD (018-901)"),
						x => x.Set("Year:").SetTo("2011")
					)
					.UiState(
						x => TeaReportPageWrapper.Controls.SummaryReport(x).ShouldBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Given_a_County_and_District_but_no_Year__Report_buttons_should_be_hidden()
			{
				Start.OnHomePage()
					.TeaReports()
					.UiState(
						x => TeaReportPageWrapper.Controls.Counties(x).Select("Bosque"),
						x => TeaReportPageWrapper.Controls.SchoolDistricts(x).Select("Clifton ISD (018-901)")
					)
					.UiState(
						x => TeaReportPageWrapper.Controls.ListErrors(x).ShouldNotBeVisible(),
						x => TeaReportPageWrapper.Controls.SummaryReport(x).ShouldNotBeVisible(),
						x => TeaReportPageWrapper.Controls.LevyCollectionReport(x).ShouldNotBeVisible(),
						x => TeaReportPageWrapper.Controls.DelinquentCollectionReport(x).ShouldNotBeVisible(),
						x => TeaReportPageWrapper.Controls.FirstYearCollectionReport(x).ShouldNotBeVisible()
					);
			}
		}
	}
}
using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Reports.TEA
{
	[UsedImplicitly]
	public class TeaReportPageTests
	{
		[TestFixture]
		public class Row_field_coloration_tests : BaseBrowserTestWithCanChangeTeaDataPermission
		{
			private static TeaReportEditPageWrapper GotoEditPage()
			{
				return Start.OnHomePage()
						.TeaReports()
                        .Edit("Bosque", "Clifton ISD (018-901)", "2011")
					;
			}

			[Test][Retry(2)]
			public void Given_Beginning_Balance_throws_the_row_out_of_balance__it_should_be_red()
			{
				GotoEditPage()
					.UiState(
						x => TeaReportEditPageWrapper.Controls.BeginningBalance(x, 1).SetTo("50"),
						x => TeaReportEditPageWrapper.Controls.BeginningBalance(x, 1).ShouldHaveRedOutline(),
						x => TeaReportEditPageWrapper.Controls.EndingBalance(x, 1).ShouldHaveRedOutline(),
						x => TeaReportEditPageWrapper.Controls.TotalBeginningBalance(x).ShouldHaveRedOutline()
					);
			}

			[Test][Retry(2)]
			public void Given_Maintenance_Collections_throws_the_row_out_of_balance__it_should_be_red()
			{
				GotoEditPage()
					.UiState(
						x => TeaReportEditPageWrapper.Controls.MaintenanceCollections(x, 1).SetTo("50"),
						x => TeaReportEditPageWrapper.Controls.MaintenanceCollections(x, 1).ShouldHaveRedOutline(),
						x => TeaReportEditPageWrapper.Controls.EndingBalance(x, 1).ShouldHaveRedOutline(),
						x => TeaReportEditPageWrapper.Controls.TotalMaintenanceCollections(x).ShouldHaveRedOutline()
					);
			}

			[Test][Retry(2)]
			public void Given_Debt_Service_Collections_throws_the_row_out_of_balance__it_should_be_red()
			{
				GotoEditPage()
					.UiState(
						x => TeaReportEditPageWrapper.Controls.DebtServiceCollections(x, 1).SetTo("50"),
						x => TeaReportEditPageWrapper.Controls.DebtServiceCollections(x, 1).ShouldHaveRedOutline(),
						x => TeaReportEditPageWrapper.Controls.EndingBalance(x, 1).ShouldHaveRedOutline(),
						x => TeaReportEditPageWrapper.Controls.TotalDebtServiceCollections(x).ShouldHaveRedOutline()
					);
			}

			[Test][Retry(2)]
			public void Given_Adjustment_throws_the_row_out_of_balance__it_should_be_red()
			{
				GotoEditPage()
					.UiState(
						x => TeaReportEditPageWrapper.Controls.Adjustment(x, 1).SetTo("50"),
						x => TeaReportEditPageWrapper.Controls.Adjustment(x, 1).ShouldHaveRedOutline(),
						x => TeaReportEditPageWrapper.Controls.EndingBalance(x, 1).ShouldHaveRedOutline(),
						x => TeaReportEditPageWrapper.Controls.TotalAdjustment(x).ShouldHaveRedOutline()
					);
			}

			[Test][Retry(2)]
			public void Given_Current_Year_Levy_throws_the_row_out_of_balance__it_should_be_red()
			{
				GotoEditPage()
					.UiState(
						x => TeaReportEditPageWrapper.Controls.CurrentYearLevy(x, 10).SetTo("50"),
						x => TeaReportEditPageWrapper.Controls.CurrentYearLevy(x, 10).ShouldHaveRedOutline(),
						x => TeaReportEditPageWrapper.Controls.EndingBalance(x, 10).ShouldHaveRedOutline(),
						x => TeaReportEditPageWrapper.Controls.TotalLevy(x).ShouldHaveRedOutline()
					);
			}

			[Test][Retry(2)]
			public void Given_ChangeMaintenanceCollectionSign_button__is_clicked_throws_ending_balance_the_column_out_of_balance__it_should_be_red()
			{
				GotoEditPage()
					.UiState(
						x => TeaReportEditPageWrapper.Controls.ChangeMaintenanceCollectionSign(x).Click(),
						x => TeaReportEditPageWrapper.Controls.MaintenanceCollections(x, 1).Text().Contains("-").ShouldBeTrue(),
						x => TeaReportEditPageWrapper.Controls.EndingBalance(x, 1).ShouldHaveRedOutline(),
						x => TeaReportEditPageWrapper.Controls.TotalEndingBalance(x).ShouldHaveRedOutline()
					);
			}

			[Test][Retry(2)]
			public void Given_DebtServiceCollectionSign_button__is_clicked_throws_the_ending_balance_column_out_of_balance__it_should_be_red()
			{
				GotoEditPage()
					.UiState(
						x => TeaReportEditPageWrapper.Controls.ChangeDebtServiceCollectionSign(x).Click(),
						x => TeaReportEditPageWrapper.Controls.DebtServiceCollections(x, 2).Text().Contains("-").ShouldBeTrue(),
						x => TeaReportEditPageWrapper.Controls.EndingBalance(x, 2).ShouldHaveRedOutline(),
						x => TeaReportEditPageWrapper.Controls.TotalEndingBalance(x).ShouldHaveRedOutline()
					);
			}

			[Test][Retry(2)]
			public void Given_AdjustmentSign_button__is_clicked_throws_the_ending_balance_column_out_of_balance__it_should_be_red()
			{
				GotoEditPage()
					.UiState(
						x => TeaReportEditPageWrapper.Controls.AdjustmentSign(x).Click(),
						x => TeaReportEditPageWrapper.Controls.Adjustment(x, 1).Text().Contains("-").ShouldBeTrue(),
						x => TeaReportEditPageWrapper.Controls.EndingBalance(x, 1).ShouldHaveRedOutline(),
						x => TeaReportEditPageWrapper.Controls.TotalEndingBalance(x).ShouldHaveRedOutline()
					);
			}

			[Test][Retry(2)]
			public void Given__UpdateRowTotals_button_is_clicked_shows_row_totals_and_column_totals()
			{
				GotoEditPage()
					.UiState(
						x => TeaReportEditPageWrapper.Controls.UpdateRowTotals(x).Click(),
						x => TeaReportEditPageWrapper.Controls.LabelColumnSums(x).ShouldBeVisible(),
						x => TeaReportEditPageWrapper.Controls.LabelRowSums(x).ShouldBeVisible(),
						x => TeaReportEditPageWrapper.Controls.RowTotalWithId(x, 1).ShouldBeVisible(),
						x => TeaReportEditPageWrapper.Controls.ColumnBeginningBalanceSum(x).ShouldBeVisible(),
						x => TeaReportEditPageWrapper.Controls.ColumnCurrentLevySum(x).ShouldBeVisible(),
						x => TeaReportEditPageWrapper.Controls.ColumnMaintenanceCollectionSum(x).ShouldBeVisible(),
						x => TeaReportEditPageWrapper.Controls.ColumnDebtServiceCollectionSum(x).ShouldBeVisible(),
						x => TeaReportEditPageWrapper.Controls.ColumnAdjustmentSum(x).ShouldBeVisible(),
						x => TeaReportEditPageWrapper.Controls.ColumnEndingBalanceSum(x).ShouldBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Given__Comment_is_updated_and_saved_should_save_the_comment()
			{
				GotoEditPage()
					.UiState(
						x => TeaReportEditPageWrapper.Controls.Comment(x).SetTo("text"),
						TeaReportEditPageWrapper.Controls.Save,
						x => TeaReportEditPageWrapper.Controls.Comment(x).ShouldBeEqualTo("text")
					);
			}

			[Test][Retry(2)]
			public void Given__new_search_is_clicked_should_redirect_to_tea_report_index_page()
			{
				GotoEditPage()
					.UiState(
						x => TeaReportEditPageWrapper.Controls.NewSearch(x).Click(),
						x => x.is_on_Details_page("TEA Reporting")
					);
			}

			[Test][Retry(2)]
			public void Given__previous_and_next_year_is_clicked_should_change_the_year()
			{
				GotoEditPage()
					.UiState(
						x => TeaReportEditPageWrapper.Controls.Year(x).ShouldContainText("2011"),
						x => TeaReportEditPageWrapper.Controls.NextYear(x).Click(),
						x => TeaReportEditPageWrapper.Controls.Year(x).ShouldContainText("2012"),
						x => TeaReportEditPageWrapper.Controls.PreviousYear(x).Click(),
						x => TeaReportEditPageWrapper.Controls.Year(x).ShouldContainText("2011")
					);
			}

			[Test][Retry(2)]
			public void Given__previous_and_next_school_district_is_clicked_should_change_the_school_district()
			{
				GotoEditPage()
					.UiState(
						x => TeaReportEditPageWrapper.Controls.SchoolDistrict(x).ShouldContainText("Clifton ISD (018-901)"),
						x => TeaReportEditPageWrapper.Controls.NextSchoolDistrict(x).Click(),
						x => TeaReportEditPageWrapper.Controls.SchoolDistrict(x).ShouldContainText("Cranfills Gap ISD (018-908)"),
						x => TeaReportEditPageWrapper.Controls.PreviousSchoolDistrict(x).Click(),
						x => TeaReportEditPageWrapper.Controls.SchoolDistrict(x).ShouldContainText("Clifton ISD (018-901)")
					);
			}

			[Test][Retry(2)]
			public void Given_the_fiscal_date_is_changed__Should_preserve_the_change()
			{
				GotoEditPage()
					.UiState(
						x => x.TextBoxWithId("fiscalYearEnd").SetTo("08/31/2011"),
						x => x.ButtonWithText("Save").ClickAndWaitForAngular(),
						x => x.TextBoxWithId("fiscalYearEnd").ShouldBeEqualTo("08/31/2011"),
						x => x.TextBoxWithId("fiscalYearEnd").SetTo("06/30/2011"),
						x => x.ButtonWithText("Save").ClickAndWaitForAngular(),
						x => x.TextBoxWithId("fiscalYearEnd").ShouldBeEqualTo("06/30/2011")
					);
			}
		}

		[TestFixture]
		public class Tea_Report_field_search_tests : BaseBrowserTestWithCanChangeTeaDataPermission
		{
			[Test][Retry(2)]
			public void Given_the_list_errors_is_clicked__Should_list_errors()
			{
				Start.OnHomePage()
					.TeaReports()
					.UiState(
						x => x.MultiSelectWithLabel("Counties:").Select("Anderson"),
						x => x.MultiSelectWithLabel("School Districts:").SelectAll("schoolDistricts"),
						x => x.Set("Year:").SetTo("2016"),
						x => x.ButtonWithText("List Errors").ClickAndWaitForAngular()
					)
					.UiState(
						x => x.TableWithId("tbl_listErrors").Exists().ShouldBeTrue()
					);
			}
		}
	}
}
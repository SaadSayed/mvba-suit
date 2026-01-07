using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class TeaReportEditPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public TeaReportEditPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public static class Controls
		{
			public static TextBoxAndLabelWrapper BeginningBalance(IBrowserContext x, int rowId)
			{
				return new TextBoxAndLabelWrapper(x, id: "row_" + rowId + "_beginning_balance");
			}

			public static TextBoxAndLabelWrapper MaintenanceCollections(IBrowserContext x, int rowId)
			{
				return new TextBoxAndLabelWrapper(x, id: "row_" + rowId + "_maintenance_collection");
			}

			public static TextBoxAndLabelWrapper DebtServiceCollections(IBrowserContext x, int rowId)
			{
				return new TextBoxAndLabelWrapper(x, id: "row_" + rowId + "_debt_service_collection");
			}

			public static TextBoxAndLabelWrapper Adjustment(IBrowserContext x, int rowId)
			{
				return new TextBoxAndLabelWrapper(x, id: "row_" + rowId + "_adjustment");
			}

			public static TextBoxAndLabelWrapper CurrentYearLevy(IBrowserContext x, int rowId)
			{
				return new TextBoxAndLabelWrapper(x, id: "row_" + rowId + "_current_levy");
			}

			public static AngularNavigationControlWrapper ChangeMaintenanceCollectionSign(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.ButtonWithId("btn_changeMaintenanceCollectionSign"));
			}

			public static AngularNavigationControlWrapper ChangeDebtServiceCollectionSign(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.ButtonWithId("btn_changeDebtServiceCollectionSign"));
			}

			public static AngularNavigationControlWrapper AdjustmentSign(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.ButtonWithId("btn_changeAdjustmentSign"));
			}

			public static TextBoxAndLabelWrapper EndingBalance(IBrowserContext x, int rowId)
			{
				return new TextBoxAndLabelWrapper(x, id: "row_" + rowId + "_ending_balance");
			}

			public static SpanWrapper RowTotalWithId(IBrowserContext x, int rowId)
			{
				return x.SpanWithId("row_" + rowId + "_sum");
			}

			public static TextBoxAndLabelWrapper TotalBeginningBalance(IBrowserContext x)
			{
				return new TextBoxAndLabelWrapper(x, id: "total_beginning_balance");
			}

			public static SpanWrapper ColumnBeginningBalanceSum(IBrowserContext x)
			{
				return x.SpanWithId("column_beginning_balance_sum");
			}

			public static SpanWrapper ColumnEndingBalanceSum(IBrowserContext x)
			{
				return x.SpanWithId("column_ending_balance_sum");
			}

			public static SpanWrapper ColumnMaintenanceCollectionSum(IBrowserContext x)
			{
				return x.SpanWithId("column_maintenance_collection_sum");
			}

			public static SpanWrapper ColumnDebtServiceCollectionSum(IBrowserContext x)
			{
				return x.SpanWithId("column_debt_service_collection_sum");
			}

			public static SpanWrapper ColumnAdjustmentSum(IBrowserContext x)
			{
				return x.SpanWithId("column_adjustment_sum");
			}

			public static SpanWrapper ColumnCurrentLevySum(IBrowserContext x)
			{
				return x.SpanWithId("column_current_levy_sum");
			}

			public static TextBoxAndLabelWrapper TotalMaintenanceCollections(IBrowserContext x)
			{
				return new TextBoxAndLabelWrapper(x, id: "total_maintenance_collection");
			}

			public static TextBoxAndLabelWrapper TotalDebtServiceCollections(IBrowserContext x)
			{
				return new TextBoxAndLabelWrapper(x, id: "total_debt_service_collection");
			}

			public static TextBoxAndLabelWrapper TotalAdjustment(IBrowserContext x)
			{
				return new TextBoxAndLabelWrapper(x, id: "total_adjustment");
			}

			public static TextBoxAndLabelWrapper TotalLevy(IBrowserContext x)
			{
				return new TextBoxAndLabelWrapper(x, id: "total_levy");
			}

			public static TextBoxAndLabelWrapper TotalEndingBalance(IBrowserContext x)
			{
				return new TextBoxAndLabelWrapper(x, id: "total_ending_balance");
			}

			public static AngularNavigationControlWrapper UpdateRowTotals(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.ButtonWithId("btn_updateRowColumnTotalsVisibility"));
			}

			public static LabelWrapper LabelColumnSums(IBrowserContext x)
			{
				return x.LabelWithText("Column Sums:");
			}

			public static SpanWrapper LabelRowSums(IBrowserContext x)
			{
				return x.SpanWithText("Row Sums");
			}

			public static TextBoxAndLabelWrapper Comment(IBrowserContext x)
			{
				return new TextBoxAndLabelWrapper(x, id: "comments");
			}

			public static void Save(IBrowserContext x)
			{
				x.ButtonWithText("Save").ClickAndWaitForAngular(500);
				x.get_success_message_angular("Your changes were saved.");
			}

			public static AngularNavigationControlWrapper NewSearch(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.LinkWithText("New Search"));
			}

			public static SpanWrapper Year(IBrowserContext x)
			{
				return x.SpanWithId("year");
			}

			public static SpanWrapper SchoolDistrict(IBrowserContext x)
			{
				return x.SpanWithId("school_district");
			}

			public static AngularNavigationControlWrapper PreviousYear(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.LinkWithId("btn_previous_year"));
			}

			public static AngularNavigationControlWrapper NextYear(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.LinkWithId("btn_next_year"));
			}

			public static AngularNavigationControlWrapper PreviousSchoolDistrict(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.LinkWithId("btn_previous_school_district"));
			}

			public static AngularNavigationControlWrapper NextSchoolDistrict(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.LinkWithId("btn_next_school_district"));
			}
        }
	}
}
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.ShowHide.Reports.Statistics
{
	[UsedImplicitly]
	public class StatisticsPageTests
	{
		[TestFixture]
		public class When_on_the_Statistics_report_page : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_1_Jurisdiction_select_and_System_Bankruptcies__Should_have_Download_Bankruptcy_buttons_visible()
			{
				Start
					.OnHomePage().Statistics()
					.UiState(
						x => StatisticsPageWrapper.Controls.Jurisdictions(x).SetTo("Bosque County")
					)
					.UiState(
						x => StatisticsPageWrapper.Controls.SystemType.Bankruptcies(x).SelectIt()
					)
					.SwitchToAllReportTypes()
					.UiState(
						x => StatisticsPageWrapper.Controls.Bankruptcy.DownloadSummaryButton(x).ShouldBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.DownloadDetailsButton(x).ShouldBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.DownloadStatusDetailsButton(x).ShouldBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Given_1_Jurisdiction_select_and_System_Bankruptcies_and_All_Report_Types__Should_not_have_specific_statistics_controls_visible()
			{
				Start
					.OnHomePage().Statistics()
					.UiState(
						x => StatisticsPageWrapper.Controls.Jurisdictions(x).SetTo("Bosque County")
					)
					.UiState(
						x => StatisticsPageWrapper.Controls.SystemType.Bankruptcies(x).SelectIt()
					)
					.SwitchToAllReportTypes()
					.UiState(
						x => StatisticsPageWrapper.Controls.Bankruptcy.DocumentTypesDiv(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.StatusTypesDiv(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.DocumentTypesDiv(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.LetterTypesDiv(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.StatusTypesDiv(x).ShouldNotBeVisible()
					);
			}
			
			[Test][Retry(2)]
			public void Given_1_Jurisdiction_select_and_System_Bankruptcies_and_Report_Type__Documents__unchecked__Should_hide_Download_Bankruptcy_Document_Details_button_and_Bankruptcy_Document_Types_select_box()
			{
				Start
					.OnHomePage().Statistics()
					.UiState(
						x => StatisticsPageWrapper.Controls.Jurisdictions(x).SetTo("Bosque County")
					)
					.UiState(
						x => StatisticsPageWrapper.Controls.SystemType.Bankruptcies(x).SelectIt()
					)
					.SwitchToSpecificReportTypes()
					.UiState(
						x => StatisticsPageWrapper.Controls.Bankruptcy.Documents(x).UncheckIt()
					)
					.UiState(
						x => StatisticsPageWrapper.Controls.Bankruptcy.DownloadDetailsButton(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.DocumentTypesDiv(x).ShouldNotBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Given_1_Jurisdiction_select_and_System_Bankruptcies_and_Report_Type__Status__unchecked__Should_hide_Download_Bankruptcy_Status_Details_button_and_Bankruptcy_Status_Details_select_box()
			{
				Start
					.OnHomePage().Statistics()
					.UiState(
						x => StatisticsPageWrapper.Controls.Jurisdictions(x).SetTo("Bosque County")
					)
					.UiState(
						x => StatisticsPageWrapper.Controls.SystemType.Bankruptcies(x).SelectIt()
					)
					.SwitchToSpecificReportTypes()
					.UiState(
						x => StatisticsPageWrapper.Controls.Bankruptcy.Status(x).UncheckIt()
					)
					.UiState(
						x => StatisticsPageWrapper.Controls.Bankruptcy.DownloadStatusDetailsButton(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.StatusTypesDiv(x).ShouldNotBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Given_1_Jurisdiction_select_and_System_Bankruptcies_and_Specific_Report_Types__Should_have_specific_bankruptcy_controls_visible()
			{
				Start
					.OnHomePage().Statistics()
					.UiState(
						x => StatisticsPageWrapper.Controls.Jurisdictions(x).SetTo("Bosque County")
					)
					.UiState(
						x => StatisticsPageWrapper.Controls.SystemType.Bankruptcies(x).SelectIt()
					)
					.SwitchToSpecificReportTypes()
					.UiState(
						x => StatisticsPageWrapper.Controls.Bankruptcy.Status(x).CheckedState().ShouldBeTrue(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.Documents(x).CheckedState().ShouldBeTrue(),
						x => StatisticsPageWrapper.Controls.Suit.Status(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.Documents(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.Letters(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.Sales(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.Resales(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.DownloadSummaryButton(x).ShouldBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.DownloadDetailsButton(x).ShouldBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.DownloadStatusDetailsButton(x).ShouldBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.StatusTypesDiv(x).ShouldBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.DocumentTypesDiv(x).ShouldBeVisible()
					);
			}
			
			[Test][Retry(2)]
			public void Given_1_Jurisdiction_select_and_System_Suits__Should_show_the_Download_Suit_buttons()
			{
				Start
					.OnHomePage().Statistics()
					.UiState(
						x => StatisticsPageWrapper.Controls.Jurisdictions(x).SetTo("Bosque County")
					)
					.UiState(
						x => StatisticsPageWrapper.Controls.Suit.DownloadDetailsButton(x).ShouldBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.DownloadSummaryButton(x).ShouldBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Given_1_Jurisdiction_select_and_System_Suits_and_Report_Type__Documents__unchecked__Should_not_show_the_Suit_Document_Types_select_box()
			{
				Start
					.OnHomePage().Statistics()
					.UiState(
						x => StatisticsPageWrapper.Controls.Jurisdictions(x).SetTo("Bosque County")
					)
					.SwitchToSpecificReportTypes()
					.UiState(
						x => StatisticsPageWrapper.Controls.Suit.Documents(x).UncheckIt()
					)
					.UiState(
						x => StatisticsPageWrapper.Controls.Suit.DocumentTypesDiv(x).ShouldNotBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Given_1_Jurisdiction_select_and_System_Suits_and_Report_Type__Letters__unchecked__Should_not_show_the_Suit_Letter_Types_select_box()
			{
				Start
					.OnHomePage().Statistics()
					.UiState(
						x => StatisticsPageWrapper.Controls.Jurisdictions(x).SetTo("Bosque County")
					)
					.SwitchToSpecificReportTypes()
					.UiState(
						x => StatisticsPageWrapper.Controls.Suit.Letters(x).UncheckIt()
					)
					.UiState(
						x => StatisticsPageWrapper.Controls.Suit.LetterTypesDiv(x).ShouldNotBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Given_1_Jurisdiction_select_and_System_Suits_and_Report_Type__Status__unchecked__Should_not_show_the_Suit_Status_Types_select_box()
			{
				Start
					.OnHomePage().Statistics()
					.UiState(
						x => StatisticsPageWrapper.Controls.Jurisdictions(x).SetTo("Bosque County")
					)
					.SwitchToSpecificReportTypes()
					.UiState(
						x => StatisticsPageWrapper.Controls.Suit.Status(x).UncheckIt()
					)
					.UiState(
						x => StatisticsPageWrapper.Controls.Suit.StatusTypesDiv(x).ShouldNotBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Given_1_Jurisdiction_select_and_System_Suits_and_Specific_Report_Types__Should_have_all_Suit_Document_Types_selected()
			{
				Start
					.OnHomePage().Statistics()
					.UiState(
						x => StatisticsPageWrapper.Controls.Jurisdictions(x).SetTo("Bosque County")
					)
					.SwitchToSpecificReportTypes()
					.UiState(
						x => StatisticsPageWrapper.Controls.Suit.StatusTypes(x).AvailableDropDownList.GetSelectedTexts().Count().ShouldBeEqualTo(0)
					);
			}

			[Test][Retry(2)]
			public void Given_1_Jurisdiction_select_and_System_Suits_and_Specific_Report_Types__Should_have_all_Suit_Letter_Types_selected()
			{
				Start
					.OnHomePage().Statistics()
					.UiState(
						x => StatisticsPageWrapper.Controls.Jurisdictions(x).SetTo("Bosque County")
					)
					.SwitchToSpecificReportTypes()
					.UiState(
						x => StatisticsPageWrapper.Controls.Suit.LetterTypes(x).AvailableDropDownList.GetSelectedTexts().Count().ShouldBeEqualTo(0)
					);
			}

			[Test][Retry(2)]
			public void Given_1_Jurisdiction_select_and_System_Suits_and_Specific_Report_Types__Should_have_specific_report_type_controls()
			{
				Start
					.OnHomePage().Statistics()
					.UiState(
						x => StatisticsPageWrapper.Controls.Jurisdictions(x).SetTo("Bosque County")
					)
					.SwitchToSpecificReportTypes()
					.UiState(
						x => StatisticsPageWrapper.Controls.Suit.Status(x).CheckedState().ShouldBeTrue(),
						x => StatisticsPageWrapper.Controls.Suit.Documents(x).CheckedState().ShouldBeTrue(),
						x => StatisticsPageWrapper.Controls.Suit.Letters(x).CheckedState().ShouldBeTrue(),
						x => StatisticsPageWrapper.Controls.Suit.Sales(x).CheckedState().ShouldBeTrue(),
						x => StatisticsPageWrapper.Controls.Suit.Resales(x).CheckedState().ShouldBeTrue(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.Status(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.Documents(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.StatusTypesDiv(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.DocumentTypesDiv(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.DocumentTypesDiv(x).ShouldBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.LetterTypesDiv(x).ShouldBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.StatusTypesDiv(x).ShouldBeVisible()

					);
			}
			
			[Test][Retry(2)]
			public void Given_1_Jurisdiction_select_and_System_Suits_and_only_report_types_Sale_and_Resale_are_checked__Should_not_show_the_Download_Suit_Details_button()
			{
				Start
					.OnHomePage().Statistics()
					.UiState(
						x => StatisticsPageWrapper.Controls.Jurisdictions(x).SetTo("Bosque County")
					)
					.SwitchToSpecificReportTypes()
					.UiState(
						x => StatisticsPageWrapper.Controls.Suit.Status(x).UncheckIt(),
						x => StatisticsPageWrapper.Controls.Suit.Documents(x).UncheckIt(),
						x => StatisticsPageWrapper.Controls.Suit.Letters(x).UncheckIt(),
						x => StatisticsPageWrapper.Controls.Suit.DownloadDetailsButton(x).ShouldNotBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Given_just_arrived_on_the_page__Should_have_no_Statistic_Report_Types_and_Buttons_visible()
			{
				Start
					.OnHomePage().Statistics()
					.UiState(
						x => StatisticsPageWrapper.Controls.DisplayButton(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.DisplayDetailsButton(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.DownloadSummaryButton(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.DownloadDetailsButton(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.DownloadSummaryButton(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.DownloadStatusDetailsButton(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.DownloadDetailsButton(x).ShouldNotBeVisible(),

						x => StatisticsPageWrapper.Controls.Suit.Status(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.Documents(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.Letters(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.Sales(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.Resales(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.Status(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.Documents(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Bankruptcy.DocumentTypesDiv(x).ShouldNotBeVisible(),
						x => StatisticsPageWrapper.Controls.Suit.DocumentTypesDiv(x).ShouldNotBeVisible()
					);
			}
		}

		[TestFixture]
		public class When_display_is_requested : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_1_Jurisdiction_and_1_Subjurisdiction_are_selected___Should_retain_the_user_selections()
			{
				Start
					.OnHomePage().Statistics()
					.SwitchToSpecificReportTypes()
					.UiState(
						x => StatisticsPageWrapper.Controls.Jurisdictions(x).SetTo("Bosque County"),
						x => StatisticsPageWrapper.Controls.ShowSubjurisdictions(x).CheckIt(), // divSubjurisdictions
						x => StatisticsPageWrapper.Controls.Subjurisdictions(x).RemoveAll(),
						x => x.WaitUntil(y => StatisticsPageWrapper.Controls.SubjurisdictionsDiv(y).IsVisible().IsTrue, errorMessage:"wait for subjurisdictions to be displayed"),
						x => x.WaitUntil(y => StatisticsPageWrapper.Controls.Subjurisdictions(y).AvailableDropDownList.HasOption("BPP"), errorMessage: "wait for Bosque County subjurisdictions to display"),
						x => StatisticsPageWrapper.Controls.Subjurisdictions(x).SetTo("BPP"),
						x => StatisticsPageWrapper.Controls.EventDateFrom(x).SetTo("03/22/2013"),
						x => StatisticsPageWrapper.Controls.EventDateTo(x).SetTo("3/23/2013"),
						x => StatisticsPageWrapper.Controls.CreateDateFrom(x).SetTo("04/01/2013"),
						x => StatisticsPageWrapper.Controls.CreateDateTo(x).SetTo("4/2/2013"),
						x => StatisticsPageWrapper.Controls.AllReportTypes(x).SelectIt(),
						x => StatisticsPageWrapper.Controls.DisplaySummaryButton(x).Click(),
						x => x.WaitUntil(y => StatisticsPageWrapper.Controls.Subjurisdictions(y).AvailableDropDownList.HasOption("Bosque County"), errorMessage: "wait for subjurisdiction to contain Bosque County"),
						x => StatisticsPageWrapper.Controls.Jurisdictions(x).SelectedDropDownList.ShouldHaveOption("Bosque County"),
						x => StatisticsPageWrapper.Controls.ShowSubjurisdictions(x).ShouldBeChecked(),
						x => StatisticsPageWrapper.Controls.Subjurisdictions(x).SelectedDropDownList.ShouldHaveOption("BPP"),
						x => StatisticsPageWrapper.Controls.EventDateFrom(x).ShouldBeEqualTo("03/22/2013"),
						x => StatisticsPageWrapper.Controls.EventDateTo(x).ShouldBeEqualTo("03/23/2013"),
						x => StatisticsPageWrapper.Controls.CreateDateFrom(x).ShouldBeEqualTo("04/01/2013"),
						x => StatisticsPageWrapper.Controls.CreateDateTo(x).ShouldBeEqualTo("04/02/2013"),
						x => StatisticsPageWrapper.Controls.AllReportTypes(x).ShouldBeSelected()
					);
			}
		}

		[TestFixture]
		public class When_a_date_range_is_entered : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_an_error_message__should_retain_the_inputs()
			{
				Start.OnHomePage()
					.Statistics()
					.UiState(
						x => StatisticsPageWrapper.Controls.SystemType.Bankruptcies(x).SelectIt(),
						x => StatisticsPageWrapper.Controls.Jurisdictions(x).SetTo("Bosque County"),
						x => StatisticsPageWrapper.Controls.CreateDateFrom(x).SetTo("06/25/2013")
					)
					.DisplaySummary()
					.UiState(
						x => StatisticsPageWrapper.Controls.SystemType.Bankruptcies(x).ShouldBeSelected(),
						x => StatisticsPageWrapper.Controls.CreateDateFrom(x).ShouldHaveTextValue("06/25/2013")
					);
			}
		}
	}
}
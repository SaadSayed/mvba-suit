using System;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using OpenQA.Selenium;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Case
{
	[UsedImplicitly]
	public class FutureFileDateAndJudgmentDateTests
	{
		[TestFixture]
		public class LastAmendedPetitionDateFiled_date_picker_tests : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_date_picker_icon_is_clicked__should_show_the_date_picker()
			{
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.UiState(
						x => x.SpanWithId("latestPetitionAmendFileDate-picker").ClickAndWaitForAngular(),
						x => x.DivsWithClassName("datepicker-days").Single().IsVisible().ShouldBeTrue()
					);
			}
			[Test][Retry(2)]
			public void Given_date_is_set_to_before_1970__date_picker_should_display_correct_year()
			{
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.UiState(
						x => x.TextBoxWithLabel("Latest Amended Petition Date Filed:").SetTo("2/3/1969"),
						x => x.SpanWithId("latestPetitionAmendFileDate-picker").ClickAndWaitForAngular(),
						x => x.DivsWithClassName("datepicker-days").Single().IsVisible().ShouldBeTrue(),
						x =>
						{
							var cell = x.TablesWithClassName("table-condensed").Single(y => y.IsVisible().IsTrue)
								.Headers().First(y => y.CellWithClassName("datepicker-switch").Exists().IsTrue)
								.CellWithClassName("datepicker-switch");
							cell.IsVisible().ShouldBeTrue();
							cell.Text().ShouldBeEqualTo("February 1969");
						}
					);
			}

            [Test][Retry(2)]
            [Ignore("manual")]
            public void Given_date_is_set_to_before_1970_and_saved__edit_page_should_not_complain_about_unsaved_changes()
			{
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.UiState(
						x => x.TextBoxWithLabel("Latest Amended Petition Date Filed:").SetTo("2/3/1969")
					)
					.Save()
					.Edit()
					.ReturnToCaseDetail()
					.UiState(
						x => x.ButtonWithText("Search Bankruptcies").Exists().ShouldBeTrue()
						);
			}
			[Test][Retry(2)]
			public void Given_date_before_1970_is_set_from_the_date_picker__should_display_correctly_when_retrieved_from_the_database()
			{
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.UiState(
						x => x.TextBoxWithLabel("Latest Amended Petition Date Filed:").SetTo("2/3/1969"),
						x => x.SpanWithId("latestPetitionAmendFileDate-picker").ClickAndWaitForAngular(),
						x => x.DivsWithClassName("datepicker-days").Single().IsVisible().ShouldBeTrue(),
						x =>
						{
							var cell = x.TablesWithClassName("table-condensed").Single(y => y.IsVisible().IsTrue)
								.Headers().First(y => y.CellWithClassName("prev").Exists().IsTrue)
								.CellWithClassName("prev");
							cell.ClickAndWaitForAngular();
						},
						x =>
						{
							var cell = x.TablesWithClassName("table-condensed").Single(y => y.IsVisible().IsTrue)
								.Rows().First(y => y.CellWithClassName("old").Exists().IsTrue)
								.CellWithClassName("old");
							cell.ClickAndWaitForAngular();
						}
					)
					.Save()
					.Edit()
					.UiState(
						x => x.TextBoxWithLabel("Latest Amended Petition Date Filed:").ShouldBeEqualTo("12/29/1968")
					);
			}
			[Test][Retry(2)]
			public void Given_date_before_1970_is_set_from_the_date_picker__should_populate_the_field_correctly()
			{
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.UiState(
						x => x.TextBoxWithLabel("Latest Amended Petition Date Filed:").SetTo("2/3/1969"),
						x => x.SpanWithId("latestPetitionAmendFileDate-picker").ClickAndWaitForAngular(),
						x => x.DivsWithClassName("datepicker-days").Single().IsVisible().ShouldBeTrue(),
						x =>
						{
							var cell = x.TablesWithClassName("table-condensed").Single(y => y.IsVisible().IsTrue)
								.Headers().First(y => y.CellWithClassName("prev").Exists().IsTrue)
								.CellWithClassName("prev");
							cell.ClickAndWaitForAngular();
						},
						x =>
						{
							var cell = x.TablesWithClassName("table-condensed").Single(y => y.IsVisible().IsTrue)
								.Rows().First(y => y.CellWithClassName("old").Exists().IsTrue)
								.CellWithClassName("old");
							cell.ClickAndWaitForAngular();
						},
						x => x.TextBoxWithLabel("Latest Amended Petition Date Filed:").ShouldBeEqualTo("12/29/1968")
					);
			}
			[Test][Retry(2)]
			// ReSharper disable once IdentifierTypo
			public void Given_todays_date_is_set_from_the_date_picker__should_populate_the_field_correctly()
			{
				var today = DateTime.Now.ToString("MM/dd/yyyy");
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.UiState(
						x => x.SpanWithId("latestPetitionAmendFileDate-picker").ClickAndWaitForAngular(),
						x =>
						{
							var cell = x.TablesWithClassName("table-condensed").Single(y => y.IsVisible().IsTrue)
								.Rows().First(y => y.CellWithClassName("today").Exists().IsTrue)
								.CellWithClassName("today");
							cell.IsVisible().ShouldBeTrue();
							cell.ClickAndWaitForAngular();
						},
						x => x.TextBoxWithLabel("Latest Amended Petition Date Filed:").ShouldBeEqualTo(today)
						);
			}
			[Test][Retry(2)]
			// ReSharper disable once IdentifierTypo
			public void Given_todays_date_is_set_from_the_date_picker__should_display_correctly_when_retrieved_from_the_database()
			{
				var today = DateTime.Now.ToString("MM/dd/yyyy");
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.UiState(
						x => x.SpanWithId("latestPetitionAmendFileDate-picker").ClickAndWaitForAngular(),
						x =>
						{
							var cell = x.TablesWithClassName("table-condensed").Single(y => y.IsVisible().IsTrue)
								.Rows().First(y => y.CellWithClassName("today").Exists().IsTrue)
								.CellWithClassName("today");
							cell.IsVisible().ShouldBeTrue();
							cell.ClickAndWaitForAngular();
						})
					.Save()
					.Edit()
					.UiState(
						x => x.TextBoxWithLabel("Latest Amended Petition Date Filed:").ShouldBeEqualTo(today)
						);
			}
		}
		[TestFixture]
		public class When_saved_with_FileDate_and_JudgmentDate_set_to_future_dates : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Show_alert_and_return_to_previous_page()
			{
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.UiState(
						x => x.TextBoxWithLabel("Cause Number:").SetTo("C1234"),
						x => x.DropDownListWithLabel("Court Number:").SelectAnyOptionExcept("Select"),
						x => x.TextBoxWithLabel("Date Filed:").SetTo(DateTime.Now.AddDays(8).Date.ToShortDateString()),
						x => x.DropDownListWithLabel("Judgment Type:").SelectAnyOptionExcept("Select"),
						x => x.TextBoxWithLabel("Judgment Date:").SetTo(DateTime.Now.AddDays(10).Date.ToShortDateString())
					)
					.UiState(
						x => SuitCaseEditPageWrapper.Controls.Save(x).ClickAndWait(y=>y.DivWithId("modalFutureDates").IsVisible().IsTrue),
						x => x.DivWithId("modalFutureDates").Element.FindElement(By.ClassName("modal-body")).Text.ShouldContain("File Date and Judgment Date are set to dates in the future. Do you still want to save?"),
						x => SuitCaseEditPageWrapper.Controls.CancelInput(x).Click(),
						x => x.is_on_Edit_page<Core.Domain.Case>()
					);
			}

			[Test][Retry(2)]
			public void Show_alert_and_save()
			{
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.UiState(
						x => x.TextBoxWithLabel("Cause Number:").SetTo("C1234"),
						x => x.DropDownListWithLabel("Court Number:").SelectAnyOptionExcept("Select"),
						x => x.TextBoxWithLabel("Date Filed:").SetTo(DateTime.Now.AddDays(8).Date.ToShortDateString()),
						x => x.DropDownListWithLabel("Judgment Type:").SelectAnyOptionExcept("Select"),
						x => x.TextBoxWithLabel("Judgment Date:").SetTo(DateTime.Now.AddDays(10).Date.ToShortDateString())
					)
					.UiState(
						x => SuitCaseEditPageWrapper.Controls.Save(x).ClickAndWait(y => y.DivWithId("modalFutureDates").IsVisible().IsTrue),
						x => x.DivWithId("modalFutureDates").Element.FindElement(By.ClassName("modal-body")).Text.ShouldContain("File Date and Judgment Date are set to dates in the future. Do you still want to save?"),
						x => SuitCaseEditPageWrapper.Controls.ConfirmInput(x).Click(),
						x => x.get_save_success_message_angular<Core.Domain.Case>(),
						x => x.is_on_page_with_title("Suit")
					);
			}
		}

		[TestFixture]
		public class When_saved_with_FileDate_and_JudgmentDate_set_to_past_dates : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Not_show_alert_and_save()
			{
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.UiState(
						x => x.TextBoxWithLabel("Cause Number:").SetTo("C1234"),
						x => x.DropDownListWithLabel("Court Number:").SelectAnyOptionExcept("Select"),
						x => x.TextBoxWithLabel("Date Filed:").SetTo(DateTime.Now.AddDays(-2).Date.ToShortDateString()),
						x => x.DropDownListWithLabel("Judgment Type:").SelectAnyOptionExcept("Select"),
						x => x.TextBoxWithLabel("Judgment Date:").SetTo(DateTime.Now.AddDays(-1).Date.ToShortDateString())
					)
					.Save();
			}
		}

		[TestFixture]
		public class When_saved_with_FileDate_set_to_future_date : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Show_alert_and_return_to_previous_page()
			{
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.UiState(
						x => x.TextBoxWithLabel("Cause Number:").SetTo("C1234"),
						x => x.DropDownListWithLabel("Court Number:").SelectAnyOptionExcept("Select"),
						x => x.TextBoxWithLabel("Date Filed:").SetTo(DateTime.Now.AddDays(10).Date.ToShortDateString())
					)
					.UiState(
						x => SuitCaseEditPageWrapper.Controls.Save(x).ClickAndWait(y => y.DivWithId("modalFutureDates").IsVisible().IsTrue),
						x => x.DivWithId("modalFutureDates").Element.FindElement(By.ClassName("modal-body")).Text.ShouldContain("File Date is set to a date in the future. Do you still want to save?"),
						x => SuitCaseEditPageWrapper.Controls.CancelInput(x).Click()
					);
			}

			[Test][Retry(2)]
			public void Show_alert_and_save()
			{
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.UiState(
						x => x.TextBoxWithLabel("Cause Number:").SetTo("C1234"),
						x => x.DropDownListWithLabel("Court Number:").SelectAnyOptionExcept("Select"),
						x => x.TextBoxWithLabel("Date Filed:").SetTo(DateTime.Now.AddDays(10).Date.ToShortDateString())
					)
					.UiState(
						x => SuitCaseEditPageWrapper.Controls.Save(x).ClickAndWait(y => y.DivWithId("modalFutureDates").IsVisible().IsTrue),
						x => x.DivWithId("modalFutureDates").Element.FindElement(By.ClassName("modal-body")).Text.ShouldContain("File Date is set to a date in the future. Do you still want to save?"),
						x => SuitCaseEditPageWrapper.Controls.ConfirmInput(x).Click(),
						x => x.get_save_success_message_angular<Core.Domain.Case>(),
						x => x.is_on_page_with_title("Suit")
					);
			}
		}

		[TestFixture]
		public class When_saved_with_JudgmentDate_set_to_future_date : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Show_alert_and_return_to_previous_page()
			{
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.UiState(
						x => x.TextBoxWithLabel("Cause Number:").SetTo("C1234"),
						x => x.DropDownListWithLabel("Court Number:").SelectAnyOptionExcept("Select"),
						x => x.TextBoxWithLabel("Date Filed:").SetTo(DateTime.Now.Date.ToShortDateString()),
						x => x.DropDownListWithLabel("Judgment Type:").SelectAnyOptionExcept("Select"),
						x => x.TextBoxWithLabel("Judgment Date:").SetTo(DateTime.Now.AddDays(10).Date.ToShortDateString())
					)
					.UiState(
						x => SuitCaseEditPageWrapper.Controls.Save(x).ClickAndWait(y => y.DivWithId("modalFutureDates").IsVisible().IsTrue),
						x => x.DivWithId("modalFutureDates").Element.FindElement(By.ClassName("modal-body")).Text.ShouldContain("Judgment Date is set to a date in the future. Do you still want to save?"),
						x => SuitCaseEditPageWrapper.Controls.CancelInput(x).Click()
					);
			}

			[Test][Retry(2)]
			public void Show_alert_and_save()
			{
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.UiState(
						x => x.TextBoxWithLabel("Cause Number:").SetTo("C1234"),
						x => x.DropDownListWithLabel("Court Number:").SelectAnyOptionExcept("Select"),
						x => x.TextBoxWithLabel("Date Filed:").SetTo(DateTime.Now.Date.ToShortDateString()),
						x => x.DropDownListWithLabel("Judgment Type:").SelectAnyOptionExcept("Select"),
						x => x.TextBoxWithLabel("Judgment Date:").SetTo(DateTime.Now.AddDays(10).Date.ToShortDateString())
					)
					.UiState(
						x => SuitCaseEditPageWrapper.Controls.Save(x).ClickAndWait(y => y.DivWithId("modalFutureDates").IsVisible().IsTrue),
						x => x.DivWithId("modalFutureDates").Element.FindElement(By.ClassName("modal-body")).Text.ShouldContain("Judgment Date is set to a date in the future. Do you still want to save?"),
						x => SuitCaseEditPageWrapper.Controls.ConfirmInput(x).Click(),
						x => x.get_save_success_message_angular<Core.Domain.Case>(),
						x => x.is_on_page_with_title("Suit")
					);
			}
		}
	}

	[TestFixture]
	public class CaseNewPageTests : BrowserTestBase
	{
		private BrowserContext _browserContext;

		protected override void BeforeEachTest()
		{
			_browserContext = Start.GetBrowserContext();
		}

		[Test][Retry(2)]
		public void CreateMinimalCase()
		{
			Test.Verify(
				start_on_the_Case_New_page,
				select_the_legal_assistant,
				select_the_county,
				enter_a_defendant_styling,
				click_the__Save__button,
				should_get_a_save_Case_success_message);
		}

		[Test][Retry(2)]
		public void Given_saved_case__judgment_date_and_judgment_type_should_be_visible()
		{
			Start.OnHomePage()
				.Suits()
				.CreateNewCase()
				.FillMinimalFields()
				.Save()
				.UiState(
					x => x.TextBoxWithLabel("Judgment Date:").ShouldBeVisible(),
					x => x.DropDownListWithLabel("Judgment Type:").ShouldBeVisible()
				);
		}

		[Test][Retry(2)]
		public void Given_saved_case__return_to_case_button_should_be_visible()
		{
			Start.OnHomePage()
				.Suits()
				.CreateNewCase()
				.FillMinimalFields()
				.Save()
				.UiState(
					x => x.NavigationControlWithId("btnReturnToCase").ShouldBeVisible()
				);
		}

		[Test][Retry(2)]
		public void Given_unsaved_case__judgment_date_and_judgment_type_fields_should_not_be_visible()
		{
			Start.OnHomePage()
				.Suits()
				.CreateNewCase()
				.UiState(
					x => x.TextBoxWithId("judgmentDate").ShouldNotBeVisible(),
					x => x.DropDownListWithId("judgmentType").ShouldNotBeVisible()
				);
		}

		[Test][Retry(2)]
		public void Given_unsaved_case__return_to_case_button_should_not_exist()
		{
			Start.OnHomePage()
				.Suits()
				.CreateNewCase()
				.UiState(
					x => x.NavigationControlWithId("lnkCancel").Exists().ShouldBeFalse()
				);
		}

		private void click_the__Save__button()
		{
			_browserContext.ButtonWithText("Save").ClickAndWaitForAngular();
		}

		private void enter_a_defendant_styling()
		{
			_browserContext.InputWithId("defendantStyling").SetTo("Bob Jones");
		}

		private void select_the_county()
		{
			_browserContext.InputWithLabel("County: ").SelectAnyOptionExcept("Select");
		}

		private void select_the_legal_assistant()
		{
			_browserContext.InputWithLabel("Legal Assistant: ").SelectAnyOptionExcept("Select");
		}

		private void should_get_a_save_Case_success_message()
		{
			_browserContext.get_save_success_message_angular<Core.Domain.Case>();
		}

        private static void start_on_the_Case_New_page()
		{
			Start.WithANewSuit_click_Create_Case();
		}
	}
}
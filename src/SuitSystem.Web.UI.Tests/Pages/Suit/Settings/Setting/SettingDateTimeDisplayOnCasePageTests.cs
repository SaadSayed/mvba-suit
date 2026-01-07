using System;
using System.Linq;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Settings.Setting
{
	[UsedImplicitly]
	public class SettingDateTimeDisplayOnCasePageTests
	{
		[TestFixture]
		public class ActiveCaseInSettingShouldHaveTheSettingDateAndTimeIfJudgmentHasNotBeenTaken : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_case_without_judgment_taken()
			{
				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("Setting"),
						x => x.InputWithLabel("Setting Type:").SetTo("MVBA"),
						x => x.InputWithLabel("Setting Date:").SetTo("6/1/2013"),
						x => x.InputWithLabel("Setting Time:").SetTo("9:30 am"),
						x => x.InputWithLabel("County:").SetTo("Anderson"),
						x => x.InputWithLabel("Setting Location:").SetTo("Individual Court"))
					.SetCourtType(CourtType.District)
					.SetCourtNumber("3rd")
					.Save_Setting()
					.CreateNewCase_click_Add().FillMinimalFields()
					.SetCauseNumber(Guid.NewGuid().ToString())
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.ReturnToCaseDetail()
					.AddToActiveWorkingSet()
					.NavigateToCaseHistory()
					.ReturnToCase()
					.UiState(
						x => x.LinkWithId("lnkSettingSummary").ShouldContainText("06/01/2013 09:30 AM")
					);
			}
		}

		[TestFixture]
		public class ActiveCaseInSettingShouldNotHaveTheSettingDateAndTimeIfJudgmentHasBeenTaken : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_case_with_judgment_taken()
			{
				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("Setting"),
						x => x.InputWithLabel("Setting Type:").SetTo("MVBA"),
						x => x.InputWithLabel("Setting Date:").SetTo("6/1/2013"),
						x => x.InputWithLabel("Setting Time:").SetTo("9:30 am"),
						x => x.InputWithLabel("County:").SetTo("Anderson"),
						x => x.InputWithLabel("Setting Location:").SetTo("Individual Court"))
					.SetCourtType(CourtType.District)
					.SetCourtNumber("3rd")
					.Save_Setting()
					.CreateNewCase_click_Add().FillMinimalFields()
					.SetCauseNumber(Guid.NewGuid().ToString())
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.ReturnToCaseDetail()
					.AddToActiveWorkingSet()
					.Edit().UiState(
						x => x.InputWithLabel("Judgment Type:").SetTo("Judgment"),
						x => x.InputWithLabel("Judgment Date:").SetTo("06/01/2013")
					).Save()
					.UiState(
						x => x.LinkWithId("lnkSettingSummary").Exists().ShouldBeFalse()
					);
			}
		}

		[TestFixture]
		public class Given_a_case_that_has_been_withdrawn_from_one_setting_and_added_to_another_setting : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_have_the_setting_date_and_time_of_the_remaining_setting()
			{
				var url = "";
                var firstSettingName = "First " + Guid.NewGuid();
                var secondSettingName = "Second " + Guid.NewGuid();

                Start
                    .OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(firstSettingName),
						x => x.InputWithLabel("Working Set Type:").SetTo("Setting"),
						x => x.InputWithLabel("Setting Type:").SetTo("MVBA"),
						x => x.InputWithLabel("Setting Date:").SetTo("6/1/2013"),
						x => x.InputWithLabel("Setting Time:").SetTo("9:30 am"),
						x => x.InputWithLabel("County:").SetTo("Anderson"),
						x => x.InputWithLabel("Setting Location:").SetTo("Individual Court"),
                        x => x.InputWithLabel("Court Type:").SetTo(CourtType.District.Description),
                        x => x.WaitUntil(y => y.DropDownListWithLabel("Court Number:").HasOption("3rd")),
                        x => x.InputWithLabel("Court Number:").SetTo("3rd")
                        )
					.Save_Setting()
					.CreateNewCase_click_Add().FillMinimalFields()
					.SetCauseNumber(Guid.NewGuid().ToString())
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.ReturnToCaseDetail()
					.NavigateToCaseHistory()
					.ReturnToCase()
					.SetUrl(x => url = x)
					.AddToActiveWorkingSet()
					.Menu().WorkingSets()
					.EditFirstAsSetting()
					.NavigateToRemoveFromSettingsPage()
					.SelectAll()
					.WithdrawCasesFromSetting()
					.UiState(
						x => x.GoToUrl(url)
					).Menu().AddNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(secondSettingName),
						x => x.InputWithLabel("Working Set Type:").SetTo("Setting"),
						x => x.InputWithLabel("Setting Type:").SetTo("MVBA"),
						x => x.InputWithLabel("Setting Date:").SetTo("7/1/2013"),
						x => x.InputWithLabel("Setting Time:").SetTo("10:30 am"),
						x => x.InputWithLabel("County:").SetTo("Anderson"),
						x => x.InputWithLabel("Setting Location:").SetTo("Individual Court"),
                        x => x.InputWithLabel("Court Type:").SetTo(CourtType.District.Description),
                        x => x.WaitUntil(y => y.DropDownListWithLabel("Court Number:").HasOption("3rd")),
                        x => x.InputWithLabel("Court Number:").SetTo("3rd")
                        )
					.Save_Setting()
                    .NavigateToCaseHistory()
                    .ReturnToCase()
                    .AddToActiveWorkingSet()
                    // .AddToWorkingSet(secondSettingName, WorkingSetType.Setting)
					.NavigateToCaseHistory()
					.ReturnToCase()
					.UiState(
						x => x.LinkWithId("lnkSettingSummary").ShouldContainText("07/01/2013 10:30 AM")
					);
			}
		}

		[TestFixture]
		public class CaseInSettingShouldNotHaveTheSettingDateAndTimeIfItHasBeenDismissed : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_case_that_has_been_dismissed()
			{
				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("Setting"),
						x => x.InputWithLabel("Setting Type:").SetTo("MVBA"),
						x => x.InputWithLabel("Setting Date:").SetTo("6/1/2013"),
						x => x.InputWithLabel("Setting Time:").SetTo("9:30 am"),
						x => x.InputWithLabel("County:").SetTo("Anderson"),
						x => x.InputWithLabel("Setting Location:").SetTo("Individual Court"))
					.SetCourtType(CourtType.District)
					.SetCourtNumber("3rd")
					.Save_Setting()
					.CreateNewCase_click_Add().FillMinimalFields()
					.SetCauseNumber(Guid.NewGuid().ToString())
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.ReturnToCaseDetail()
					.AddToActiveWorkingSet()
					.NewDefendant().FillMinimalFields().Save().BackToCase()
					.NavigateToCaseHistory()
					.ReturnToCase()
					.UiState(
						x => x.LinkWithId("lnkSettingSummary").ShouldContainText("06/01/2013 09:30 AM")
					)
					.SelectDocuments()
					.DismissalsAndReleases()
					.Select(DocumentType.DismissalMotionAndOrderWithCostsDue)
					.Continue()
					.UiState(
						x => x.DropDownListWithLabel("Signing Attorney:").SelectAnyOptionExcept("Select")
						)
					.Generate()
					.ReturnToCase()
					.UiState(
						x => x.LinkWithId("lnkSettingSummary").Exists().ShouldBeFalse()
					);
			}
		}

		[TestFixture]
		public class CaseInSettingShouldNotHaveTheSettingDateAndTimeIfItHasBeenWithdrawnFromTheSetting : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_case_that_has_been_withdrawn_from_the_setting()
			{
				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("Setting"),
						x => x.InputWithLabel("Setting Type:").SetTo("MVBA"),
						x => x.InputWithLabel("Setting Date:").SetTo("6/1/2013"),
						x => x.InputWithLabel("Setting Time:").SetTo("9:30 am"),
						x => x.InputWithLabel("County:").SetTo("Anderson"),
						x => x.InputWithLabel("Setting Location:").SetTo("Individual Court"))
					.SetCourtType(CourtType.District)
					.SetCourtNumber("3rd")
					.Save_Setting()
					.CreateNewCase_click_Add().FillMinimalFields()
					.SetCauseNumber(Guid.NewGuid().ToString())
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.ReturnToCaseDetail()
					.AddToActiveWorkingSet()
					.NavigateToCaseHistory()
					.ReturnToCase()
					.UiState(
						x => x.LinkWithId("lnkSettingSummary").ShouldContainText("06/01/2013 09:30 AM")
					)
					.Menu().WorkingSets()
					.EditFirstAsSetting()
					.NavigateToRemoveFromSettingsPage()
					.SelectAll()
					.WithdrawCasesFromSetting()
					.ReturnToSetting()
					.NavigateToSettingHistory()
					.UiState(
						x => x.TableWithId(SettingHistoryPageWrapper.SettingHistoryTable).Rows().First().CellWithIndex(0).ClickAndWaitForAngular(),
						x => x.WaitForPendingRequests(),
						x => SettingHistoryPageWrapper.Controls.SettingSummary(x).Exists().ShouldBeFalse(),
						x => SettingHistoryPageWrapper.Controls.SelectDocuments(x).Exists().ShouldBeTrue()
					);
			}
		}
	}
}
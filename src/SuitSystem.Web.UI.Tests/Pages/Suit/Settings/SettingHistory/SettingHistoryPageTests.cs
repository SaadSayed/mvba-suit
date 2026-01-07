using System;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Settings.SettingHistory
{
	[TestFixture]
	public class SettingHistoryPageTests : BrowserTestBase
	{
		[Test][Retry(2)]
		public void Given_history_filter_is_changed__should_properly_filter_the_history_entries()
		{
			var historyPage = Start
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
				.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
				.NewDefendant().FillMinimalFields().Save().BackToCase()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save().ReturnToCase()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save().ReturnToCase()
				.AddToActiveWorkingSet()
				.NavigateToCases()
				.CreateNewCase()
				.FillMinimalFields()
				.SetCauseNumber(Guid.NewGuid().ToString())
				.SetDateFiled("5/2/2013")
				.SetCounty("Anderson")
				.SetCourtNumber("3rd")
				.Save()
				.ReturnToCaseDetail()
				.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
				.NewDefendant().FillMinimalFields().Save().BackToCase()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save().ReturnToCase()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save().ReturnToCase()
				.AddToActiveWorkingSet()
				.Menu().WorkingSets()
				.EditFirstAsSetting()
				.SelectDocuments()
				.SetList()
				.Select(DocumentType.SetList)
				.Continue()
				.Generate()
				.ReturnToSetting()
				.NavigateToPostJudgmentsPage()
				.SelectAll()
				.PostJudgments()
				.ReturnToSetting()
				.NavigateToSettingHistory()
				.UiState(
					x => x.NavigationControlWithId("lnkAddComment").ClickAndWaitForAngular(),
					x => x.WaitUntil(y => y.DivWithId("addComment").IsVisible().IsTrue),
					x => x.InputWithId("comment").SetTo("Initial Comment"))
				.Save()
				.ChangeFirstCommentTo(SettingHistoryPageWrapper.CommentText)
				.Save();
			historyPage
				.ListEvents(1, new[] { DocumentType.SetList.Description }, () => historyPage.FilterByDocuments())
				.ListEvents(3, new[] { SettingEventType.SettingCreated.Description, SettingEventType.CaseAdded.Description, SettingEventType.JudgmentPosted.Description }, () => historyPage.FilterBySettingEvents())
				.ListEvents(1, new[] { SettingHistoryPageWrapper.CommentText }, ()=> historyPage.FilterByCommentsOnly())
				.ListEvents(5, () => historyPage.FilterByAllEvents())
				.RollDownEvents(5, 7);
		}

		[TestFixture]
		public class SettingHistoryCommentsTest : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			[Test][Retry(2)]
			public void AddEditAndDeleteComments()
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
					.SetDateFiled("5/2/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.ReturnToCaseDetail()
					.AddToActiveWorkingSet()
					.Menu().WorkingSets()
					.EditFirstAsSetting()
					.NavigateToSettingHistory()
					.UiState("add a comment",
						x => x.NavigationControlWithId("lnkAddComment").ClickAndWaitForAngular(),
						x => x.WaitUntil(y => y.DivWithId("addComment").IsVisible().IsTrue),
						x => x.InputWithId("comment").SetTo("Initial Comment"))
					.Save()
					.ChangeFirstCommentTo(SettingHistoryPageWrapper.CommentText)
					.Save()
					.UiState(
						x => x.TableWithId(SettingHistoryPageWrapper.SettingHistoryTable).Rows().Count().ShouldBeEqualTo(3)
					).DeleteFirstComment()
					.UiState(
						x => x.WaitUntil(y => y.TableWithId(SettingHistoryPageWrapper.SettingHistoryTable).Exists().IsTrue, errorMessage:"wait for setting history table to exist"),
						x => x.TableWithId(SettingHistoryPageWrapper.SettingHistoryTable).Rows().Count(y => y.Element.Text?.Trim().Length > 0).ShouldBeEqualTo(2),
						x => x.get_success_message_angular("Comment was successfully deleted.")
					);
			}
		}
	}
}
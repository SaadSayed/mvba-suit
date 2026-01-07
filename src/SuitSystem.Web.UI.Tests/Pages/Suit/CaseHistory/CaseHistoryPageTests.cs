using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.CaseHistory
{
	[UsedImplicitly]
	public class CaseHistoryPageTests
	{
		[TestFixture]
		public class CaseHistoryCommentsTest : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			[Test][Retry(2)]
			public void Can_add_a_history_comment()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields().Save()
					.ReturnToCaseDetail()
					.NavigateToCaseHistory()
                    .AddComment("Initial comment")
                    .UiState("verify case history row count after addition",
                        x => x.WaitUntil(y => y.TableWithId(SuitCaseHistoryPageWrapper.CaseHistoryTable).Exists().IsTrue, errorMessage: "wait for case history table to exist"),
                        x => x.TableWithId(SuitCaseHistoryPageWrapper.CaseHistoryTable).Rows().Count().ShouldBeEqualTo(2),
                        x => x.get_success_message_angular("Comment was successfully added.")
                    )
                    ;
			}

			[Test][Retry(2)]
			public void Can_edit_a_history_comment()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields().Save()
					.ReturnToCaseDetail()
					.NavigateToCaseHistory()
                    .AddComment("Initial comment")
					.ChangeFirstCommentTo(SuitCaseHistoryPageWrapper.CommentText)
					.Save()
					.UiState(x => x.WaitForSpinnerToHide())
					.UiState("verify case history row count after changing comment",
						x => x.TableWithId(SuitCaseHistoryPageWrapper.CaseHistoryTable).Rows().Count().ShouldBeEqualTo(2)
					);
			}

			[Test][Retry(2)]
			public void Can_delete_a_comment()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields().Save()
					.ReturnToCaseDetail()
					.NavigateToCaseHistory()
                    .AddComment("Initial comment")
                    .DeleteFirstComment()
					.UiState(x => x.WaitForSpinnerToHide())
					.UiState("verify case history row count after deletion",
                        x => x.WaitUntil(y => y.TableWithId(SuitCaseHistoryPageWrapper.CaseHistoryTable).Exists().IsTrue, errorMessage: "wait for case history table to exist"),
                        x => x.TableWithId(SuitCaseHistoryPageWrapper.CaseHistoryTable).Rows().Count().ShouldBeEqualTo(1),
						x => x.get_success_message_angular("Comment was successfully deleted.")
					);
			}
		}
	}
}
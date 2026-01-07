using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Bankruptcy.BankruptcyCaseHistory
{
	[UsedImplicitly]
	public class BankruptcyCaseHistoryPageTests
	{
		[TestFixture]
		public class BankruptcyCaseHistoryCommentsTest : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			[Test][Retry(2)]
			public void AddEditAndDeleteComments()
			{
				var bankruptcyCaseDetailPageWrapper =
					Start.OnTheNewBankruptcyPage()
						.FillPacerData()
						.SaveWithPacerData()
						.ReturnToBankruptcyCaseDetails();

				bankruptcyCaseDetailPageWrapper
					.NavigateToBankruptcyCaseHistory()
					.UiState("enter a history comment",
						x => x.NavigationControlWithId("lnkAddComment").ClickAndWaitForAngular(),
						x => x.WaitUntil(y => y.DivWithId("addComment").IsVisible().IsTrue),
						x => x.InputWithId("comment").SetTo("Initial Comment"))
					.Save()
					.ChangeFirstCommentTo(BankruptcyCaseHistoryPageWrapper.CommentText)
					.Save()
					.UiState("verify history row count after changing comment",
                        x => x.TableWithId(BankruptcyCaseHistoryPageWrapper.CaseHistoryTable).Rows().Count().ShouldBeEqualTo(2)
					).DeleteFirstComment()
					.UiState("verify history row count after deleting comment",
						x => x.TableWithId(BankruptcyCaseHistoryPageWrapper.CaseHistoryTable).Rows().Count().ShouldBeEqualTo(1),
						x => x.get_success_message_angular("Comment was successfully deleted.")
					);
			}
		}
	}
}
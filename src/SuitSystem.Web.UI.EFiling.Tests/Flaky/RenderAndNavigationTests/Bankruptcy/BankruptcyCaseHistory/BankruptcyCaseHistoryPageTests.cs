using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.EFiling.Tests.Flaky.RenderAndNavigationTests.Bankruptcy.BankruptcyCaseHistory
{
	[UsedImplicitly]
	public class BankruptcyCaseHistoryPageTests
	{
		[TestFixture]
		public class BankruptcyClaimantCommentsTest : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				EnterprisePropertyAccountData.Populate("BosqueDataload.data");
			}

			[Test][Retry(2)]
			public void Can_edit_Claimant_comments_from_the_case_history_page()
            {
                if (!Core.Common.EnvironmentExtensions.IsProgrammerBox())
                {
                    return; // fails on build box
                }

                var bankruptcyCaseDetailPageWrapper =
					Start.OnTheNewBankruptcyPage()
						.FillPacerData()
						.SaveWithPacerData()
						.ReturnToBankruptcyCaseDetails();
				var historyPage = bankruptcyCaseDetailPageWrapper
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().AddFromEnterpriseSearch()
					.UiState("select county and enter name",
						x => x.InputWithId("searchJurisdiction").SetTo("Bosque County"),
						x => x.InputWithLabel("Name:").SetTo("Jones")
					)
					.SearchWithSingleSelect()
					.UiState("select a property account",
						x => x.RadioOptionsWithName("accounts").First().ClickAndWaitForAngular()
					)
					.AddReturnsToNewBankruptcyPropertyAccount(bankruptcyCaseDetailPageWrapper)
					.Save()
					.ReturnToBankruptcyCase()
					.AddClaimant()
					.ListJurisdictionsBasedOnPropertyAccountAndCaseDebtorCounty()
					.Save()
					.EditFirstPotentialClaimant()
					.AddComment("Potential Claimant Comment")
					.Delete()
					.NavigateToBankruptcyCaseHistory();

                historyPage
                    .ListEvents(4, () => historyPage.FilterByAllEvents())
                    .ChangeFirstCommentTo(BankruptcyCaseHistoryPageWrapper.CommentText)
					.Save()
                    .FilterByAllEvents()
                    .UiState("verify history row count after adding comment",
						x => x.TableWithId(BankruptcyCaseHistoryPageWrapper.CaseHistoryTable).Rows().Count().ShouldBeEqualTo(4)
					);
			}

			[Test][Retry(2)]
			public void Can_delete_Claimant_comments()
            {
                if (!Core.Common.EnvironmentExtensions.IsProgrammerBox())
                {
                    return; // fails on build box
                }

                var bankruptcyCaseDetailPageWrapper =
					Start.OnTheNewBankruptcyPage()
						.FillPacerData()
						.SaveWithPacerData()
						.ReturnToBankruptcyCaseDetails();
				var historyPage = bankruptcyCaseDetailPageWrapper
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().AddFromEnterpriseSearch()
					.UiState("select county and enter name",
						x => x.InputWithId("searchJurisdiction").SetTo("Bosque County"),
						x => x.InputWithLabel("Name:").SetTo("Jones")
					)
					.SearchWithSingleSelect()
					.UiState("select a property account",
						x => x.RadioOptionsWithName("accounts").First().ClickAndWaitForAngular()
					)
					.AddReturnsToNewBankruptcyPropertyAccount(bankruptcyCaseDetailPageWrapper)
					.Save()
					.ReturnToBankruptcyCase()
					.AddClaimant()
					.ListJurisdictionsBasedOnPropertyAccountAndCaseDebtorCounty()
					.Save()
//					.ShowHidePotentialClaimants()
					.EditFirstPotentialClaimant()
					.AddComment("Potential Claimant Comment")
					.Delete()
					.NavigateToBankruptcyCaseHistory();
                historyPage
                    .ListEvents(4, () => historyPage.FilterByAllEvents())
                    .ChangeFirstCommentTo(BankruptcyCaseHistoryPageWrapper.CommentText)
					.Save()
                    .FilterByAllEvents()
                    .UiState("verify history row count after adding comment",
						x => x.TableWithId(BankruptcyCaseHistoryPageWrapper.CaseHistoryTable).Rows().Count().ShouldBeEqualTo(4)
					)
					.DeleteFirstComment()
                    .FilterByAllEvents()
                    .UiState("verify history row count after deleting comment",
                        x => x.TableWithId(BankruptcyCaseHistoryPageWrapper.CaseHistoryTable).Rows().Count().ShouldBeEqualTo(3),
						x => x.get_success_message_angular("Comment was successfully deleted.")
					);
			}
		}
	}
}
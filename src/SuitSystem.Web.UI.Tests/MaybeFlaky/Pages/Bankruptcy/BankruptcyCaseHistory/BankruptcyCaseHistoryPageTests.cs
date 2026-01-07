using System.Linq;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Bankruptcy.BankruptcyCaseHistory
{
	[UsedImplicitly]
	public class BankruptcyCaseHistoryPageTests
	{
		[TestFixture]
		public class BankruptcyCaseHistoryRegressionTest : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
                EnterprisePropertyAccountData.Populate("BosqueDataload.data");
			}

			[Test][Retry(2)]
			public void Given_history_filter_is_changed__should_properly_filter_the_history_entries()
			{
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
						x => x.InputWithLabel("Name:").SetTo("John"),
						x => x.InputWithId("searchAccountNumber").SetTo("R23455")
					)
					.SearchWithSingleSelect()
					.UiState("select a property account",
						x => x.RadioOptionsWithName("accounts").First().SelectIt(),
						x => x.WaitForPendingRequests()
					)
					.AddReturnsToNewBankruptcyPropertyAccount(bankruptcyCaseDetailPageWrapper)
					.Save()
					.ReturnToBankruptcyCase()
					.AddClaimant()
					.ListJurisdictionsBasedOnPropertyAccountAndCaseDebtorCounty()
					.Save()
					.SelectDocuments()
					.Claims()
					.Select(DocumentType.NoticeOfAppearance)
					.Continue()
					.SelectSigningAttorney()
					.SelectPotentialClaimants()
					.Generate()
					.SelectDocuments()
					.ClientLetters()
					.Select(DocumentType.DropBalanceLetter)
					.Continue()
					.SelectSigningAttorney()
					.SelectClaimants()
					.Generate()
					.SelectDocuments()
					.ClientLetters()
					.Select(DocumentType.DropBalanceLetter)
					.Continue()
					.SelectSigningAttorney()
					.SelectClaimants()
					.Generate()
					.ReturnToCase()
					.NavigateToBankruptcyCaseHistory()
					.UiState("add comment",
						x => x.NavigationControlWithId("lnkAddComment").ClickAndWaitForAngular(),
						x => x.WaitUntil(y => y.DivWithId("addComment").IsVisible().IsTrue),
						x => x.InputWithId("comment").SetTo("Initial Comment"))
					.Save()
					.ChangeFirstCommentTo(BankruptcyCaseHistoryPageWrapper.CommentText)
					.Save();
			historyPage
					.ListEvents(2, new[] { DocumentType.DropBalanceLetter.Description, DocumentType.NoticeOfAppearance.Description }, () => historyPage.FilterByDocuments())
					.ListEvents(1, new[] { BankruptcyCaseHistoryPageWrapper.CommentText }, () => historyPage.FilterByCommentsOnly())
					.ListEvents(6, () => historyPage.FilterByAllEvents())
					.RollDownEvents(6, 8)
					;
			}
		}
	}
}
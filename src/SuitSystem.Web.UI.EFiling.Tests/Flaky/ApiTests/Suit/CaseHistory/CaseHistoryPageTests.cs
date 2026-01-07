using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.EFiling.Tests.Flaky.ApiTests.Suit.CaseHistory
{
	[UsedImplicitly]
	public class CaseHistoryPageTests
	{
		[TestFixture]
		public class CaseHistoryRegressionTest : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			[Test][Retry(2)]
			public void Given_history_filter_is_changed__should_properly_filter_the_history_entries()
			{
				var historyPage = Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields().Save()
					.ReturnToCaseDetail()
					.NewPlaintiff().AsNonMvbaClient().Save().ReturnToCase()
					.NewIntervenor().AsNonMvbaClient().Save().ReturnToCase()
					.NewDefendant().FillMinimalFields()
					.SetServiceAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665").Blur()
					).Save().BackToCase()
					.AddAnswer().Populate().Save().BackToCase()
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save()
					.AddTaxRecordsForYear("2010")
					.UiState(
						x => x.TextBoxWithId("addBaseTax_0").SetTo("121"),
						x => x.NavigationControlWithText("Save").ClickAndWaitForAngular(),
						x => x.get_success_message_angular("Property Account with tax records was successfully saved."),
						x => x.WaitUntil(y => y.NavigationControlWithId("delete_all_taxes").Exists().IsTrue, errorMessage: "wait for delete tax record total to exist")
					).ReturnToCase()
					.SelectDocuments()
					.NewCase()
					.Select(DocumentType.Petition)
					.Continue()
					.Generate()
					.SelectDocuments()
					.NewCase()
					.Select(DocumentType.Citation)
					.Continue()
					.Generate()
					.SelectDocuments()
					.NewCase()
					.Select(DocumentType.Citation)
					.Continue()
					.Generate()
					.ReturnToCase()
					.Edit()
					.UiState(
						x => x.InputWithLabel("Cause Number:").SetTo("C1234"),
						x => x.InputWithLabel("Date Filed:").SetTo("02/05/2013"),
						x => x.DropDownListWithLabel("Court Number:").SelectAnyOptionExcept("Select"),
						x => x.DropDownListWithLabel("Judgment Type:").SetTo("Judgment"),
						x => x.InputWithLabel("Judgment Date:").SetTo("04/05/2013")
					)
					.Save()
					.NavigateToCaseHistory()
                    .AddComment("Initial Comment")
					.RefreshAndWaitUntil(x => x.DivWithId("pageSpinnerModal").IsVisible().IsFalse)
					.ChangeFirstCommentTo(SuitCaseHistoryPageWrapper.CommentText)
					.Save();
				historyPage
					.ListEvents(4, new[] { SuitCaseEventType.CaseCreated.Description, SuitCaseEventType.SuitFiled.Description, SuitCaseEventType.JudgmentTaken.Description }, () => historyPage.FilterByCaseEvents())
					.ListEvents(1, new[] { SuitCaseHistoryPageWrapper.CommentText }, () => historyPage.FilterByCommentsOnly())
					.ListEvents(8, () => historyPage.FilterByAllEvents())
					;
			}
		}
	}
}
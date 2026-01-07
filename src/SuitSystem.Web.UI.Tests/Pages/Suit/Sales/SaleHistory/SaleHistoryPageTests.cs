using System;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Sales.SaleHistory
{
	[TestFixture]
	public class SaleHistoryPageTests : BrowserTestBase
    {
        protected override void BeforeEachTest()
        {
            base.BeforeEachTest();

            var mediator = IoCUtility.GetInstance<IMediator>();
            var lawOfficers = mediator.GetAllLawOfficers();
            const string countyName = "Anderson";
            var andersonCounty = mediator.GetAllCounties().First(x => x.Name == countyName);
            if (lawOfficers.All(x => x.County != andersonCounty))
            {
                var unitOfWorkForWeb = IoCUtility.GetInstance<IUnitOfWork>();
                var lawOfficer = new LawOfficer
                {
                    Name = "Bob Law",
                    LawOfficerType = LawOfficerType.Sheriff,
                    County = andersonCounty
                };
                var alert = mediator.SaveToSqlServer(lawOfficer);
                alert.IsSuccess().ShouldBeTrue(alert.Text);
                unitOfWorkForWeb.Commit();
            }
        }
        [Test][Retry(2)]
		public void Given_history_filter_is_changed__should_properly_filter_the_history_entries()
		{
			var workingSetGuid = Guid.NewGuid().ToString();
			var historyPage = Start
				.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
					"create working set",
					x => x.InputWithLabel("Name:").SetTo(workingSetGuid),
					x => x.InputWithLabel("Working Set Type:").SetTo("Sale"),
					x => x.InputWithLabel("Sale Date:").SetTo("6/1/2013"),
					x => x.InputWithLabel("County:").SetTo("Anderson"))
				.Save_Sale_click_button_with_id_addWorkingSet()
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
				.Edit().UiState(
					"set judgment type and date",
					x => x.InputWithLabel("Judgment Type:").SetTo("Judgment"),
					x => x.InputWithLabel("Judgment Date:").SetTo("5/2/2013")
				).Save()
				.AddToActiveWorkingSet()
				.Menu().WorkingSets().EditFirstAsSale()
				.AddTracts().SelectAll().AddTractsToSale()
				.Save()
				.SelectDocuments()
				.Sale()
				.Select(DocumentType.NoticeOfSaleCoverLetter)
				.Continue()
				.UiState(
					"select all defendants",
					x => x.InputWithId("selectAll_defendants").CheckIt()
				)
				.Generate()
				.ReturnToSale()
				.NavigateToSaleHistory()
				.UiState(
					"add a history comment",
					x => x.NavigationControlWithId("lnkAddComment").ClickAndWaitForAngular(),
					x => x.WaitUntil(y => y.DivWithId("addComment").IsVisible().IsTrue),
					x => x.InputWithId("comment").SetTo(SaleHistoryPageWrapper.CommentText+" "+ workingSetGuid))
				.Save();
			historyPage
				.ListEvents(1, new[] { DocumentType.NoticeOfSaleCoverLetter.Description }, () => historyPage.FilterByDocuments())
				.ListEvents(2, new[] { SaleEventType.TractAdded.Description, SaleEventType.SaleCreated.Description }, () => historyPage .FilterBySaleEvents())
				.ListEvents(1, new[] { SaleHistoryPageWrapper.CommentText+" "+ workingSetGuid }, () => historyPage .FilterByCommentsOnly())
				.ListEvents(4, ()=> historyPage .FilterByAllEvents())
				.RollDownEvents(4, 6);
		}

		[TestFixture]
		public class SaleHistoryCommentsTest : BaseBrowserTestWithCanChangeBankruptciesPermission
        {
            protected override void BeforeEachTest()
            {
                base.BeforeEachTest();

                var mediator = IoCUtility.GetInstance<IMediator>();
                var lawOfficers = mediator.GetAllLawOfficers();
                const string countyName = "Anderson";
                var andersonCounty = mediator.GetAllCounties().First(x => x.Name == countyName);
                if (lawOfficers.All(x => x.County != andersonCounty))
                {
                    var unitOfWorkForWeb = IoCUtility.GetInstance<IUnitOfWork>();
                    var lawOfficer = new LawOfficer
                    {
                        Name = "Bob Law",
                        LawOfficerType = LawOfficerType.Sheriff,
                        County = andersonCounty
                    };
                    var alert = mediator.SaveToSqlServer(lawOfficer);
                    alert.IsSuccess().ShouldBeTrue(alert.Text);
                    unitOfWorkForWeb.Commit();
                }
            }

            [Test][Retry(2)]
			public void AddEditAndDeleteComments()
			{
				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						"create a working set",
						x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("Sale"),
						x => x.InputWithLabel("Sale Date:").SetTo("6/1/2013"),
						x => x.InputWithLabel("County:").SetTo("Anderson"))
					.Save_Sale_click_button_with_id_addWorkingSet()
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
					.Edit()
					.SetJudgmentType(JudgmentType.Judgment)
					.SetJudgmentDate(new DateTime(2013, 5, 2))
					.Save()
					.AddToActiveWorkingSet()
					.Menu().WorkingSets()
					.EditFirstAsSale()
					.NavigateToSaleHistory()
					.AddAHistoryComment("Initial Comment")
					.ChangeFirstCommentTo(SaleHistoryPageWrapper.CommentText)
					.Save()
					.UiState(x => x.WaitForSpinnerToHide())
					.UiState("verify sale history row count after save",
						x => x.TableWithId(SaleHistoryPageWrapper.SaleHistoryTable).Rows().Count().ShouldBeEqualTo(2)
					).DeleteFirstComment()
					.UiState(x => x.WaitForSpinnerToHide())
					.UiState("verify sale history row count after deleting comment",
						x => x.WaitUntil(y => y.TableWithId(SaleHistoryPageWrapper.SaleHistoryTable).Exists().IsTrue, errorMessage:"wait for sale history table to exist"),
						x => x.TableWithId(SaleHistoryPageWrapper.SaleHistoryTable).Rows().Count().ShouldBeEqualTo(1),
						x => x.get_success_message_angular("Comment was successfully deleted.")
					);
			}
		}
	}
}
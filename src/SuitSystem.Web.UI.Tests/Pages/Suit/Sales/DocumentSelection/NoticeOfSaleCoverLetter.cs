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

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Sales.DocumentSelection
{
	[TestFixture]
	public class NoticeOfSaleCoverLetter : BrowserTestBase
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
		public void Given_the_Sale_issue_date_is_set__Should_not_change_the_issue_date()
		{
			Start
				.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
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
				.Edit().UiState(
					x => x.InputWithLabel("Judgment Type:").SetTo("Judgment"),
					x => x.InputWithLabel("Judgment Date:").SetTo("5/2/2013")
				).Save()
				.AddToActiveWorkingSet()
				.Menu().WorkingSets().EditFirstAsSale()
				.AddTracts().SelectAll().AddTractsToSale()
				.UiState(
					x => x.InputWithId("issueDay").SetTo("9"),
					x => x.InputWithId("issueMonth").SetTo("July"),
					x => x.InputWithId("issueYear").SetTo("2013")
				)
				.Save()
				.UiState(x => x.WaitForSpinnerToHide())
				.SelectDocuments()
				.Sale()
				.Select(DocumentType.NoticeOfSaleCoverLetter)
				.Continue()
				.UiState(
					x => x.InputWithId("selectAll_defendants").CheckIt()
				)
				.Generate()
				.ReturnToSale()
				.UiState(
					x => x.InputWithId("issueDay").HasTextValue("9").ShouldBeTrue(),
					x => x.InputWithId("issueMonth").HasTextValue("July").ShouldBeTrue(),
					x => x.InputWithId("issueYear").HasTextValue("2013").ShouldBeTrue()
				);
		}
	}
}
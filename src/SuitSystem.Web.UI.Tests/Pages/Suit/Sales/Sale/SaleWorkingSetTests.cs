using System;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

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

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Sales.Sale
{
	[UsedImplicitly]
	public class SaleWorkingSetTests
	{
		[TestFixture]
		public class SaleTractTests : BrowserTestBase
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
			public void Cannot_save_tract_as_bidintrust_if_it_is_a_resale()
			{
				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("Sale"),
						x => x.InputWithLabel("Sale Date:").SetTo("6/2/2013"),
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
						x => x.InputWithLabel("Judgment Date:").SetTo("6/2/2013")
					).Save()
					.EditARandomTract()
					.AddPriorSale("08/27/2012", "Trustee")
					.ReturnToCase()
					.AddToActiveWorkingSet()
					.Menu().WorkingSets().EditFirstAsSale()
					.AddTracts().SelectAll()
					.AddTractsToSale()
					.EditFirstTract()
					.SetBidInTrust()
					.Save("Cannot save resale tract with Bid In Trust Outcome.");
			}
		}
	}
}
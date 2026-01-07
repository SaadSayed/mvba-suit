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

namespace SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Suits.Sales
{
	[UsedImplicitly]
	public class SalePageTests
	{
		[TestFixture]
		public class RemoveSalePendingTractsFromSale : BrowserTestBase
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
			public void Given_tracts_with_sale_pending__should_be_able_to_remove_them_from_sale_and_then_delete_the_sale()
			{
				Start.OnHomePage()
					.Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo("A"+Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("Sale"),
						x => x.InputWithLabel("Sale Date:").SetTo("6/1/2013"),
						x => x.InputWithLabel("County:").SetTo("Anderson"))
					.Save_Sale_click_button_with_text_Add()
					.CreateNewCase_click_Add().FillMinimalFields()
					.SetCauseNumber(Guid.NewGuid().ToString())
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.ReturnToCaseDetail()
					.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
					.NewDefendant().FillMinimalFields().Save().ReturnToCase()
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save().ReturnToCase()
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save().ReturnToCase()
					.Edit().UiState(
						x => x.InputWithLabel("Judgment Type:").SetTo("Judgment"),
						x => x.InputWithLabel("Judgment Date:").SetTo("5/2/2013")
					).Save()
					.AddToActiveWorkingSet()
					.Menu().WorkingSets().EditFirstAsSale()
					.AddTracts().SelectAll()
					.AddTractsToSale()
					.UiState(
						x => SaleWorkingSetPageWrapper.Controls.NoTractsToAdd(x).ShouldBeVisible()
					)
					.RemoveTracts()
					.SelectAll()
					.RemoveTractsFromSale()
					.ReturnToSale()
					.UiState(
						x => SaleWorkingSetPageWrapper.Controls.NoTractsToRemove(x).ShouldBeVisible()
					);
			}
		}

		[TestFixture]
		public class WithdrawTractsFromSale : BrowserTestBase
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
			public void Given_tracts_with_sale_pending__should_be_able_to_withdraw_them_from_sale_and_then_reactivate_them()
			{
				Start.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("Sale"),
						x => x.InputWithLabel("Sale Date:").SetTo("6/1/2013"),
						x => x.InputWithLabel("County:").SetTo("Anderson"))
					.Save_Sale_click_button_with_text_Add()
					.CreateNewCase_click_Add().FillMinimalFields()
					.SetCauseNumber(Guid.NewGuid().ToString())
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.ReturnToCaseDetail()
					.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
					.NewDefendant().FillMinimalFields().Save().ReturnToCase()
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save().ReturnToCase()
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save().ReturnToCase()
					.Edit().UiState(
						x => x.InputWithLabel("Judgment Type:").SetTo("Judgment"),
						x => x.InputWithLabel("Judgment Date:").SetTo("5/2/2013")
					).Save()
					.AddToActiveWorkingSet()
					.Menu().WorkingSets().EditFirstAsSale()
					.AddTracts().SelectAll()
					.AddTractsToSale()
					.RemoveTracts()
					.SelectAll()
					.WithdrawTractsFromSale()
					.ReturnToSale()
					.UiState(
						x => x.SpanWithId("withdrawnSaleTractsTitle").ClickAndWaitForAngular(),
						x => x.WaitUntil(y => y.ListWithId("lstWithdrawnSaleTracts").IsVisible().IsTrue, errorMessage:"wait for withdrawn tracks to be visible")
					)
					.ReactivateTracts()
					.SelectAll()
					.ReactivateTractsInSale();
			}
		}
	}
}
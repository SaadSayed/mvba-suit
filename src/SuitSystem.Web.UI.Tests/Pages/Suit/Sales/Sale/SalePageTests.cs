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
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Sales.Sale
{
	[UsedImplicitly]
	public class SalePageTests
	{
		[TestFixture]
		public class When_asked_to_edit_a_Sale_Tract : BrowserTestBase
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
			public void Given_tracts_with_sale_sold_and_Tract_deactivated__should_not_be_able_to_clear_the_purchaser_address_in_the_Sale()
			{
				var wrapper = Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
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
					.Edit().UiState(
						x => x.InputWithLabel("Judgment Type:").SetTo("Judgment"),
						x => x.InputWithLabel("Judgment Date:").SetTo("6/1/2013")
					).Save()
					.AddToActiveWorkingSet()
					.Menu().WorkingSets().EditFirstAsSale()
					.AddTracts().SelectAll()
					.AddTractsToSale()
					.UiState(
						x => SaleWorkingSetPageWrapper.Controls.NoTractsToRemove(x).Exists().ShouldBeFalse()
					)
					.EditFirstTract()
					.SetSold()
					.UiState(
						x => x.InputWithLabel("Purchase Price:").SetTo("2,000.00"),
						x => x.InputWithLabel("Purchaser Name:").SetTo("William Adcock"),
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413"),
						x => x.ButtonWithText("Clear").Exists().ShouldBeTrue()
					)
					.Save()
					.ReturnToSale()
					.UiState(
						x => SaleWorkingSetPageWrapper.Controls.NoTractsToRemove(x).ShouldBeVisible(),
						x => x.DivsWithClassName("saleTractStatus").First().Text().Contains("Sold: William Adcock")
					).UiState(
						x => x.Links().First(y => y.Text.Contains("Bob D Jones")).ClickAndWaitForAngular()
					);

				new SuitCaseDetailPageWrapper(wrapper)
					.SwitchToNewTabAndCloseCurrentTab(x => x.Title == "iMPACT - Case Detail")
					.EditARandomTract()
					.Deactivate()
					.Menu().WorkingSets().EditFirstAsSale()
					.EditFirstTract();
			}
		}

		[TestFixture]
		public class When_asked_to_list_Tracts_in_a_Sale : BrowserTestBase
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
			public void Given_sold_tracts_with_judgment_released__should_be_able_to_see_the_case_in_the_Sale_list()
			{
				var wrapper = Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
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
					.Edit().UiState(
						x => x.InputWithLabel("Judgment Type:").SetTo("Judgment"),
						x => x.InputWithLabel("Judgment Date:").SetTo("6/1/2013")
					).Save()
					.AddToActiveWorkingSet()
					.Menu().WorkingSets().EditFirstAsSale()
					.AddTracts().SelectAll()
					.AddTractsToSale()
					.UiState(
						x => SaleWorkingSetPageWrapper.Controls.NoTractsToRemove(x).Exists().ShouldBeFalse()
					)
					.EditFirstTract()
					.SetSold()
					.UiState(
						x => x.InputWithLabel("Purchase Price:").SetTo("2,000.00"),
						x => x.InputWithLabel("Purchaser Name:").SetTo("William Adcock"),
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					)
					.Save()
					.ReturnToSale()
					.UiState(
						x => SaleWorkingSetPageWrapper.Controls.NoTractsToRemove(x).ShouldBeVisible(),
						x => x.DivsWithClassName("saleTractStatus").First().Text().Contains("Sold: William Adcock")
					).UiState(
						x => x.Links().First(y => y.Text.Contains("Bob D Jones")).ClickAndWaitForAngular(),
						x => x.WaitForSpinnerToHide()
					);

				new SuitCaseDetailPageWrapper(wrapper)
					.SwitchToNewTabAndCloseCurrentTab(x => x.Title == "Suit")
					.SelectDocuments()
					.DismissalsAndReleases()
					.Select(DocumentType.ReleaseOfJudgment)
					.Continue()
					.Generate()
					.ReturnToCase()
					.Menu().WorkingSets().EditFirstAsSale()
					.UiState(
						x => x.WaitForPendingRequests(),
						x => x.WaitUntil(y=>y.DivsWithClassName("saleTractStatus").Any()),
						x => x.DivsWithClassName("saleTractStatus").First().Text().Contains("Sold: William Adcock (Judgment Released)")
					);
			}
		}

		[TestFixture]
		public class EditTractsInSaleToBidInTrust : BrowserTestBase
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
			public void Given_tracts_with_sale_pending__should_be_able_to_change_the_status_to_bid_in_trust()
			{
				Start.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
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
					.AddToActiveWorkingSet()
					.Menu().WorkingSets().EditFirstAsSale()
					.AddTracts().SelectAll()
					.AddTractsToSale()
					.UiState(
						x => SaleWorkingSetPageWrapper.Controls.NoTractsToRemove(x).ShouldNotBeVisible()
					).EditFirstTract()
					.UiState(
						x => x.WaitUntil(y =>
						{
							y.InputWithLabel("Outcome:").SetTo("Bid In Trust");
							return AddressWrapper.Controls.Generic.Street(x).IsVisible().IsTrue;
						}, errorMessage:"select outcome, wait for street to show"),
						x => x.InputWithLabel("Trustee:").SetTo("William Adcock"),
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					)
					.Save()
					.ReturnToSale()
					.UiState(
						x => SaleWorkingSetPageWrapper.Controls.NoTractsToRemove(x).ShouldBeVisible(),
						x => x.DivsWithClassName("saleTractStatus").First().Text().Contains("Bid In Trust: William Adcock")
					);
			}
		}

		[TestFixture]
		public class RemoveCasesFromSaleIfAnyOfItsTractsAreInSalePending : BrowserTestBase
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
			public void Given_a_case_with_tracts_that_are_sale_pending__should_be_able_to_remove_the_case_from_the_sale()
			{
				Start.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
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
					.AddToActiveWorkingSet()
					.Menu().WorkingSets().EditFirstAsSale()
					.AddTracts().SelectAll()
					.AddTractsToSale()
					.EditFirstTract()
					.DeleteTractFromSale();
			}
		}

		[TestFixture]
		public class NotBeAbleToRemoveCasesFromSaleIfAnyOfItsTractsAreInSale : BrowserTestBase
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
			public void Given_a_case_with_tracts_that_are_sale_pending__should_not_be_able_to_remove_the_case_from_the_sale()
			{
				Start.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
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
					.AddToActiveWorkingSet()
					.Menu().WorkingSets().EditFirstAsSale()
					.AddTracts().SelectAll()
					.AddTractsToSale()
					.UiState(
						x => SaleWorkingSetPageWrapper.Controls.NoTractsToRemove(x).ShouldNotBeVisible()
					)
					.SortCases()
					.UiState(x => x.ButtonWithText("Remove from Sale").ShouldNotBeVisible());
			}
		}

		[TestFixture]
		public class AddingPriorSaleAddsADummySale : BrowserTestBase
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
			public void Given_a_case_with_tracts_that_has_prior_sale_should_create_a_sale()
			{
				Start
					.OnHomePage()
					.Menu()
					.WorkingSets()
					.CreateNewWorkingSet()
					.UiState(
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
					.AddPriorSale("8/27/2012", "Trustee")
					.UiState(
						x => x.get_save_success_message_angular<SaleTract>()
					);
			}
		}

		[TestFixture]
		public class AddingPriorSaleToCaseWithOutJudgmentDoeNotAddADummySale : BrowserTestBase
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
			public void Given_a_case_with_tracts_that_has_no_judgment_should_not_create_a_sale()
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
					.EditARandomTract()
					.AddPriorSale("8/27/2012", "Trustee")
					.UiState(
						x => x.get_angular_error_message("Tract cannot be added to Sale as the judgment has not been taken.")
					);
			}
		}

		[TestFixture]
		public class ChangeSalePendingToSold : BrowserTestBase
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
			public void Given_tracts_with_sale_pending__should_be_able_to_change_the_status_to_sold()
			{
				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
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
					.Edit().UiState(
						x => x.InputWithLabel("Judgment Type:").SetTo("Judgment"),
						x => x.InputWithLabel("Judgment Date:").SetTo("6/1/2013")
					).Save()
					.AddToActiveWorkingSet()
					.Menu().WorkingSets().EditFirstAsSale()
					.AddTracts().SelectAll()
					.AddTractsToSale()
					.UiState(
						x => SaleWorkingSetPageWrapper.Controls.NoTractsToRemove(x).Exists().ShouldBeFalse()
					)
					.EditFirstTract()
					.SetSold()
					.UiState(
						x => x.InputWithLabel("Minimum Bid:").SetTo("1500.00"),
						x => x.InputWithLabel("Purchase Price:").SetTo("2000.01"),
						x => x.InputWithLabel("Purchaser Name:").SetTo("William Adcock"),
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					)
					.Save()
					.UiState(
						x => x.InputWithLabel("Minimum Bid:").ShouldBeEqualTo("1500.00"),
						x => x.InputWithLabel("Purchase Price:").ShouldBeEqualTo("2000.01")
					)
					.ReturnToSale()
					.UiState(
						x => SaleWorkingSetPageWrapper.Controls.NoTractsToRemove(x).ShouldBeVisible(),
						x => x.DivsWithClassName("saleTractStatus").First().Text().Contains("Sold: William Adcock")
					);
			}
		}

		[TestFixture]
		public class When_asked_to_search_for_a_sale_in_menu_search_box : BrowserTestBase
        {
            const string saleCounty = "Anderson";
            protected override void BeforeEachTest()
            {
                base.BeforeEachTest();

                var mediator = IoCUtility.GetInstance<IMediator>();
                var lawOfficers = mediator.GetAllLawOfficers();
                var andersonCounty = mediator.GetAllCounties().First(x => x.Name == saleCounty);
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
			public void Given_a_sale_to_search__should_be_able_to_search_the_sale()
			{
				const string saleDate = "06/01/2013";

				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Name:").SetTo(Guid.NewGuid().ToString()),
						x => x.InputWithLabel("Working Set Type:").SetTo("Sale"),
						x => x.InputWithLabel("Sale Date:").SetTo(saleDate),
						x => x.InputWithLabel("County:").SetTo(saleCounty))
					.Save_Sale_click_button_with_id_addWorkingSet()
					.Menu()
					.SearchSales($"{saleCounty.ToLower()} 2013 June")
					.UiState(
						x => x.is_on_page_with_title("Sales"),
						x => x.WaitForSpinnerToHide(),
						x => x.TableWithId("lstWorkOrders").Rows().Count().ShouldBeEqualTo(1)
					);
			}
		}

		[TestFixture]
		public class When_on_sale_add_tracts_page : BrowserTestBase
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
			public void Given_tracts_not_in_the_sale_and_try_to_edit_one__should_go_to_the_case_Tract_edit_page()
			{
				Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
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
					.Edit().UiState(
						x => x.InputWithLabel("Judgment Type:").SetTo("Judgment"),
						x => x.InputWithLabel("Judgment Date:").SetTo("6/1/2013")
					).Save()
					.AddToActiveWorkingSet()
					.Menu().WorkingSets().EditFirstAsSale()
					.AddTracts()
					.EditFirstTract();
			}
		}
	}
}
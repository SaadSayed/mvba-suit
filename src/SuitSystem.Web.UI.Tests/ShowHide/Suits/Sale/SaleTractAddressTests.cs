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

namespace SuitSystem.Web.UI.Tests.ShowHide.Suits.Sale
{
	[UsedImplicitly]
	public class SaleTractAddressTests
	{
		[TestFixture]
		public class When_editing_a_sale_tract : BrowserTestBase
		{
			private SaleTractEditPageWrapper _wrapper;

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

                _wrapper = Start
					.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().UiState(
						x => x.InputWithLabel("Working Set Type:").SetTo("Sale"),
						x => x.InputWithLabel("Sale Date:").SetTo("6/1/2013"),
						x => x.InputWithLabel("County:").SetTo(countyName))
					.Save_Sale_click_button_with_id_addWorkingSet()
					.CreateNewCase_click_Add().FillMinimalFields()
					.SetCauseNumber(Guid.NewGuid().ToString())
					.SetDateFiled("5/1/2013")
					.SetCounty(countyName)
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
					.EditFirstTract()
					.SetSold().UiState(
					x =>
					{
						if (x.NavigationControlWithId("clear").IsVisible().IsTrue)
						{
							x.NavigationControlWithId("clear").ClickAndWaitForAngular();
						}
					},
					x => x.WaitUntil(y => ((string)AddressWrapper.Controls.Generic.ZipCode(y).Text()).Length == 0, errorMessage: "wait for zip to change")
				);
			}

			[Test][Retry(2)]
			public void Given_a_value_in_City_field_and_focus_leaves_the_City_field__Should_move_focus_to_State_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.City(x).SetTo("Austin").Blur(),
						x => AddressWrapper.Controls.Generic.State(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_clear_is_clicked__Should_clear_the_address_fields_and_move_focus_to_the_street_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					)
					.UiState(
						x => x.NavigationControlWithId("clear").ClickAndWaitForAngular(),
						x => x.WaitUntil(y => !AddressWrapper.Controls.Generic.ZipCode(y).HasTextValue("78665"), errorMessage: "Wait for zip to change")
					)
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).ShouldHaveFocus(),
						x => AddressWrapper.Controls.Generic.Street(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.Generic.City(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Select"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("")
					);
			}

			[Test][Retry(2)]
			public void Given_street_and_zipcode_are_entered_and_focus_leaves_the_Zip_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.Generic.AccumailedStreet(y).IsVisible().IsTrue, errorMessage:"wait for addressStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_street_city_and_state_are_entered_and_focus_leaves_the_State_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.City(x).SetTo("round rock"),
						x => AddressWrapper.Controls.Generic.State(x).SetTo("Texas"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.Generic.AccumailedStreet(y).IsVisible().IsTrue, errorMessage:"wait for addressStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("round rock"),
						x => AddressWrapper.Controls.Generic.AccumailedCity(x).Element.Click(),
						x => AddressWrapper.Controls.Generic.AccumailedCity(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).ShouldBeEqualTo("78665"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_street_is_entered_and_focus_leaves_the_Street_field__Should_move_focus_to_ZipCode_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Blur(),
						x => AddressWrapper.Controls.Generic.ZipCode(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_street_is_entered_and_no_value_in_ZipCode_field_and_focus_leaves_the_ZipCode_field__Should_move_focus_to_City()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => AddressWrapper.Controls.Generic.City(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_street_is_entered_and_no_value_in_Zip_field_and_focus_leaves_the_Zip_field__Should_move_focus_to_City_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => x.WaitUntil(y => !AddressWrapper.Controls.Generic.Street(x).HasFocus().IsTrue, errorMessage: "wait for street to lose focus"),
						x => AddressWrapper.Controls.Generic.City(x).ShouldHaveFocus()
					);
			}
		}
	}
}
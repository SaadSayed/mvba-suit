using System;
using System.Threading;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.ShowHide.Suits.Defendant
{
	[UsedImplicitly]
	public class DefendantPageTests
	{
		[TestFixture]
		public class When_editing_a_new_Corporate_Defendant : BrowserTestBase
		{
			private SuitDefendantNewPageWrapper _wrapper;

			protected override void BeforeFirstTest()
			{
				base.BeforeFirstTest();
				_wrapper = Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.EnableMailingAddress()
					.SetMailingAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_the_Defendant_is_a_corporation__Business_incorporation_state_should_contain_Foreign_and_Unknown_options()
			{
				_wrapper
					.UiState(
						x => x.InputWithLabel("Defendant Type: ").SetTo("corporation"),
						x => x.WaitUntil(y => y.InputWithLabel("State: ").HasOption("Texas")),
						x => x.InputWithLabel("State: ").ShouldHaveOption("Foreign"),
						x => x.InputWithLabel("State: ").ShouldHaveOption("Unknown")
					);
			}

			[Test][Retry(2)]
			public void Given_the_Defendant_is_a_corporation__Business_incorporation_state_should_not_contain_foreign_States()
			{
				_wrapper
					.UiState(
						x => x.InputWithLabel("Defendant Type: ").SetTo("corporation"),
						x => x.InputWithLabel("State: ").ShouldNotHaveOption("British Columbia"),
						x => x.InputWithLabel("State: ").ShouldNotHaveOption("Sinaloa"),
						x => x.InputWithLabel("State: ").ShouldHaveOption("Texas")
					);
			}

			[Test][Retry(2)]
			public void Given_the_Defendant_is_a_corporation_and_business_incorporation_state_is_changed__Should_not_try_to_accumail_the_address()
			{
				_wrapper
					.UiState(
						x => x.InputWithLabel("Defendant Type: ").SetTo("corporation"),
						x => x.InputWithLabel("State: ").SetTo("tx").Blur(),
						x => x.SpanWithId("message").ShouldNotBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Given_user_tabs_off_Business_State__Should_not_fire_accumail()
			{
				_wrapper
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Foreign Corporate Fiduciary"),
						x => x.WaitUntil(y => y.InputWithId("businessIncorporationState").IsVisible().IsTrue, errorMessage:"Wait for Corporate Information to display"),
						x => x.InputWithId("businessIncorporationState").SetTo("Texas").Blur(),
						x => new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(5000)),
						x => x.WaitForPendingRequests(5000),
						x => x.SpanWithId("message").Text().ShouldNotBeEqualTo("Unable to accumail the address at this time Unable to accumail the address. Please verify the address.")
					);
			}
		}

		[TestFixture]
		public class When_editing_a_new_Defendant_international_mailing_address : BrowserTestBase
		{
			private SuitDefendantNewPageWrapper _wrapper;

			protected override void BeforeFirstTest()
			{
				base.BeforeFirstTest();
				_wrapper = Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.EnableMailingAddress();
			}

			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				_wrapper.UiState(
					x =>
					{
						if (AddressWrapper.Controls.MailingAddressPrefix.ClearButton(x).IsVisible().IsTrue)
						{
							AddressWrapper.Controls.MailingAddressPrefix.ClearButton(x).ClickAndWaitForAngular();
						}
					},
					x => x.WaitUntil(y => ((string)AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(y).Text()).Length == 0, errorMessage:"Wait for mailing postal code to hide")
				);
			}

			[Test][Retry(2)]
			public void Given_Canada_is_selected_and_mailing_address_Clear_is_clicked__should_clear_the_address_fields_and_move_focus_to_the_street_field()
			{
				_wrapper
					.SetMailingAddressCountry(Country.Canada)
					.UiState(
						x => x.WaitUntil(y => AddressWrapper.Controls.MailingAddressPrefix.PostalCode(y).IsVisible().IsTrue),
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).SetTo("835, boul. René-Lévesque Est"),
						x => AddressWrapper.Controls.MailingAddressPrefix.PostalCode(x).SetTo("G1A 1B4"),
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).SetTo("Québec"),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).SetTo("Quebec")
					)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.ClearButton2(x).ClickAndWaitForAngular()
					)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).ShouldHaveFocus(),
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).SelectedOptionShouldBeEqualTo("Select"),
						x => AddressWrapper.Controls.MailingAddressPrefix.CountryType(x).SelectedOptionShouldBeEqualTo(Country.Canada.Description),
						x => AddressWrapper.Controls.MailingAddressPrefix.PostalCode(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.MailingAddressPrefix.CountryName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(x).ShouldNotBeVisible()
					);
			}
		}

		[TestFixture]
		public class When_editing_a_new_Defendant_mailing_address : BrowserTestBase
		{
			private SuitDefendantNewPageWrapper _wrapper;

			protected override void BeforeFirstTest()
			{
				base.BeforeFirstTest();
				_wrapper = Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
					.EnableMailingAddress();
			}

			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				_wrapper.UiState(
					x =>
					{
						if (AddressWrapper.Controls.MailingAddressPrefix.ClearButton(x).IsVisible().IsTrue)
						{
							AddressWrapper.Controls.MailingAddressPrefix.ClearButton(x).ClickAndWaitForAngular();
						}
					},
					x => x.WaitUntil(y => ((string)AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(y).Text()).Length == 0, errorMessage:"Wait for mailing postal code to hide")
				);
			}

			[Test][Retry(2)]
			public void Given_a_value_in_City_field_and_focus_leaves_the_mailing_City_field__Should_move_focus_to_State_field()
			{
				_wrapper
					.SetMailingAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).SetTo("Austin").Blur(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_mailing_address_Clear_is_clicked__Should_clear_the_address_fields_and_move_focus_to_the_street_field()
			{
				_wrapper
					.SetMailingAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.MailingAddressPrefix.CountryType(x).SelectedOptionShouldBeEqualTo("U.S."),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(x).ShouldBeEqualTo("2413")
					)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.ClearButton(x).ClickAndWaitForAngular(),
						x => x.WaitUntil(y => !AddressWrapper.Controls.MailingAddressPrefix.ZipCode(y).HasTextValue("78665"), errorMessage:"Wait for mailing zip to change")
					)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).ShouldHaveFocus(),
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).SelectedOptionShouldBeEqualTo("Select"),
						x => AddressWrapper.Controls.MailingAddressPrefix.CountryType(x).SelectedOptionShouldBeEqualTo("U.S."),
						x => AddressWrapper.Controls.MailingAddressPrefix.PostalCode(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.CountryName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(x).ShouldBeEqualTo("")
					);
			}

			[Test][Retry(2)]
			public void Given_mailing_street_and_zipcode_are_entered_and_focus_leaves_the_Zip_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				_wrapper
					.SetMailingAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.MailingAddressPrefix.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.MailingAddressPrefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage: "wait for mailingAddressStreetAccumail to become visible"),
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.MailingAddressPrefix.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_mailing_street_city_and_state_are_entered_and_focus_leaves_the_State_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				_wrapper
					.SetMailingAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).SetTo("round rock"),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).SetTo("Texas"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.MailingAddressPrefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage:"wait for mailingAddressStreetAccumail to become visible"),
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.MailingAddressPrefix.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.MailingAddressPrefix.AccumailedCity(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).ShouldBeEqualTo("78665"),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_mailing_street_is_entered_and_focus_leaves_the_Street_field__Should_move_focus_to_ZipCode_field()
			{
				_wrapper
					.SetMailingAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).SetTo("700 Jeffrey Way").Blur(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).ShouldHaveFocus()
					);
			}

            [Test][Retry(2)]
            [Ignore("manual")]
            public void Given_mailing_address_is_displayed_and_tabbing_off_the_Phone_Extn_field__should_move_focus_to_the_Mailing_CareOf_field()
			{
				_wrapper
					.UiState(
						x => x.InputWithId("phone_Extension").Focus().Blur(),
						x => AddressWrapper.Controls.MailingAddressPrefix.CareOf(x).ShouldHaveFocus()
					);
			}

            [Test][Retry(2)]
            [Ignore("manual")]
            public void Given_no_value_in_State_field_and_focus_leaves_the_State_field__Should_move_focus_to_Zipcode()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_no_value_in_Zip_field_and_focus_leaves_the_mailing_Zip_field__Should_move_focus_to_City_field()
			{
				_wrapper
					.SetMailingAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => x.WaitUntil(y => !AddressWrapper.Controls.MailingAddressPrefix.Street(x).HasFocus().IsTrue, errorMessage:"wait for mailing street to lose focus"),
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).ShouldHaveFocus()
					);
			}
		}

		[TestFixture]
		public class When_editing_a_new_Defendant_service_address : BrowserTestBase
		{
			private SuitDefendantNewPageWrapper _wrapper;

			protected override void BeforeFirstTest()
			{
				base.BeforeFirstTest();
				_wrapper = Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant();
			}

			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				_wrapper.UiState(
					x =>
					{
						if (AddressWrapper.Controls.ServiceAddressPrefix.ClearButton(x).IsVisible().IsTrue)
						{
							AddressWrapper.Controls.ServiceAddressPrefix.ClearButton(x).ClickAndWaitForAngular();
						}
					},
					x => x.WaitUntil(y => ((string)AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(y).Text()).Length == 0, errorMessage:"Wait for zip code to clear")
				);
			}

			[Test][Retry(2)]
			public void Given_a_value_in_City_field_and_focus_leaves_the_service_City_field__Should_move_focus_to_County_field()
			{
				_wrapper
					.SetServiceAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).SetTo("Austin").Blur(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_no_value_in_City_field__Should_move_focus_to_County_field()
			{
				_wrapper
					.SetServiceAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).SetTo("").Blur(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_no_value_in_State_field_and_focus_leaves_the_State_field__Should_move_focus_to_Zip()
			{
				_wrapper
					.SetServiceAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).SetTo("Austin"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).SetTo("").Blur(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_no_value_in_Zip_field_and_focus_leaves_the_service_Zip_field__Should_move_focus_to_City_field()
			{
				_wrapper
					.SetServiceAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => x.WaitUntil(y => !AddressWrapper.Controls.ServiceAddressPrefix.Street(x).HasFocus().IsTrue, errorMessage:"wait for service street to lose focus"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_service_address_Clear_is_clicked__Should_clear_the_address_fields_and_move_focus_to_the_street_field()
			{
				_wrapper
					.SetServiceAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldBeEqualTo("Williamson"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldBeEqualTo("2413")
					)
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.ClearButton(x).ClickAndWaitForAngular(),
						x => x.WaitUntil(y => !AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(y).HasTextValue("78665"), errorMessage:"Wait for service zip to change")
					)
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).ShouldHaveFocus(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldBeEqualTo(""),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).SelectedOptionShouldBeEqualTo("Select"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldBeEqualTo("")
					);
			}

			[Test][Retry(2)]
			public void Given_service_street_and_zipcode_are_entered_and_focus_leaves_the_Zip_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				_wrapper
					.SetServiceAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.ServiceAddressPrefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage:"wait for serviceAddressStreetAccumail to become visible"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldBeEqualTo("Williamson"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_service_street_city_and_state_are_entered_and_focus_leaves_the_State_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				_wrapper
					.SetServiceAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).SetTo("round rock"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).SetTo("Texas"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.ServiceAddressPrefix.AccumailedStreet(x).Exists().IsTrue, errorMessage: "focus on care-of, wait for serviceAddressStreetAccumail to show"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.AccumailedCity(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldBeEqualTo("Williamson"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).ShouldBeEqualTo("78665"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_service_street_is_entered_and_focus_leaves_the_Street_field__Should_move_focus_to_ZipCode_field()
			{
				_wrapper
					.SetServiceAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 Jeffrey Way").Blur(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).ShouldHaveFocus()
					);
			}

            [Test][Retry(2)]
            [Ignore("manual")]
            public void Given_tabbing_off_ServiceType__should_move_focus_to_the_Service_CareOf_field()
			{
				_wrapper
					.UiState(
						x => x.InputWithId("serviceType").SetTo(ServiceType.PersonalService.Description).Blur(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CareOf(x).ShouldHaveFocus()
					);
			}
		}
	}
}
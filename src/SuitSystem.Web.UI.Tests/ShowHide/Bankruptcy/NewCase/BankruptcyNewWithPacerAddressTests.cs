using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.ShowHide.Bankruptcy.NewCase
{
	[UsedImplicitly]
	public class BankruptcyNewWithPacerAddressTests
	{
		[TestFixture]
		public class When_creating_a_new_bankruptcy_case_with_PACER_data__attorney : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			private BankruptcyAttorneyNewPageWrapper _wrapper;

			protected override void BeforeEachTest()
			{
				_wrapper = Start
					.OnTheNewBankruptcyPage()
					.FillPacerData()
					.SaveWithPacerData()
					.ReturnToBankruptcyCaseDetails()
					.AddAttorney();
				_wrapper.UiState(
					x =>
					{
						x.WaitForSpinnerToHide();
						if (x.NavigationControlWithId("clear").IsVisible().IsTrue)
						{
							x.NavigationControlWithId("clear").ClickAndWaitForAngular();
							x.WaitUntil(y => ((string)AddressWrapper.Controls.Generic.ZipCode(y).Text()).Length == 0, errorMessage: "Wait for zip to change");
						}
					}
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
						x => x.WaitUntil(y => !AddressWrapper.Controls.Generic.ZipCode(y).HasTextValue("78665"), errorMessage:"wait for zip code to change")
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
			public void Given_street_and_zipcode_are_entered_and_focus_leaves_the_Zip_field__Should_AccuMail_the_address_and_populate_the_fields()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.Address2Prefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage:"wait for addressStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Address2Prefix.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).ShouldBeEqualTo("78665"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_street_city_and_state_are_entered_and_focus_leaves_the_State_field__Should_AccuMail_the_address_and_populate_the_fields()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.City(x).SetTo("round rock"),
						x => AddressWrapper.Controls.Generic.State(x).SetTo("Texas"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.Address2Prefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage:"wait for addressStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Address2Prefix.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.AccumailedCity(x).ShouldBeEqualTo("Round Rock"),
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
			public void Given_street_is_entered_and_no_value_in_Zip_field_and_focus_leaves_the_Zip_field__Should_move_focus_to_City_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => x.WaitUntil(y => !AddressWrapper.Controls.Generic.Street(x).HasFocus().IsTrue, errorMessage:"wait for street to lose focus"),
						x => AddressWrapper.Controls.Generic.City(x).ShouldHaveFocus()
					);
			}
		}

		[TestFixture]
		public class When_creating_a_new_bankruptcy_case_with_PACER_data__other_participant : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			private BankruptcyParticipantNewPageWrapper _wrapper;

			protected override void BeforeFirstTest()
			{
				base.BeforeFirstTest();
				_wrapper = Start
					.OnTheNewBankruptcyPage()
					.FillPacerData()
					.SaveWithPacerData()
					.ReturnToBankruptcyCaseDetails()
					.AddOtherParticipant();
			}

			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				_wrapper.UiState(
					x =>
					{
						if (x.NavigationControlWithId("clear").IsVisible().IsTrue)
						{
							x.NavigationControlWithId("clear").ClickAndWaitForAngular();
						}
					},
					x => x.WaitUntil(y => ((string)AddressWrapper.Controls.Generic.ZipCode(y).Text()).Length == 0, errorMessage:"wait for zip to change")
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
						x => x.WaitUntil(y => !AddressWrapper.Controls.Generic.ZipCode(y).HasTextValue("78665"), errorMessage:"wait for zip to change")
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
						x => x.WaitUntil(y => AddressWrapper.Controls.Address2Prefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage:"wait for addressStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Address2Prefix.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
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
						x => x.WaitUntil(y => AddressWrapper.Controls.Address2Prefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage:"wait for addressStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Address2Prefix.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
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
			public void Given_street_is_entered_and_no_value_in_State_field_and_focus_leaves_the_populated_City_field__Should_move_focus_to_ZipCode()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.City(x).SetTo("Round Rock").Tab(2),
						x => AddressWrapper.Controls.Generic.ZipCode(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_street_is_entered_and_no_value_in_Zip_field_and_focus_leaves_the_Zip_field__Should_move_focus_to_City_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => x.WaitUntil(y => !AddressWrapper.Controls.Generic.Street(x).HasFocus().IsTrue, errorMessage:"wait for street to lose focus"),
						x => AddressWrapper.Controls.Generic.City(x).ShouldHaveFocus()
					);
			}
		}

		[TestFixture]
		public class When_creating_a_new_bankruptcy_case_with_PACER_data__trustee : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			private BankruptcyParticipantNewPageWrapper _wrapper;

			protected override void BeforeFirstTest()
			{
				base.BeforeFirstTest();
				_wrapper = Start
					.OnTheNewBankruptcyPage()
					.FillPacerData()
					.SaveWithPacerData()
					.ReturnToBankruptcyCaseDetails()
					.AddTrustee();
			}

			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				_wrapper.UiState(
					x =>
					{
						if (x.NavigationControlWithId("clear").IsVisible().IsTrue)
						{
							x.NavigationControlWithId("clear").ClickAndWaitForAngular();
						}
					},
					x => x.WaitUntil(y => ((string)AddressWrapper.Controls.Generic.ZipCode(y).Text()).Length == 0, errorMessage:"wait for zip to change")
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
			public void Given_Clear_is_clicked__Should_clear_the_address_fields_and_move_focus_to_the_street_field()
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
						x => x.WaitUntil(y => !AddressWrapper.Controls.Generic.ZipCode(y).HasTextValue("78665"), errorMessage:"wait for zip to change")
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
						x => x.WaitUntil(y => AddressWrapper.Controls.Address2Prefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage:"wait for addressStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Address2Prefix.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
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
						x => x.WaitUntil(y => AddressWrapper.Controls.Address2Prefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage:"wait for addressStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Address2Prefix.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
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
			public void Given_street_is_entered_and_no_value_in_State_field_and_focus_leaves_the_populated_City_field__Should_move_focus_to_ZipCode()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.City(x).SetTo("Round Rock").Tab(2),
						x => AddressWrapper.Controls.Generic.ZipCode(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_street_is_entered_and_no_value_in_Zip_field_and_focus_leaves_the_Zip_field__Should_move_focus_to_City_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => x.WaitUntil(y => !AddressWrapper.Controls.Generic.Street(x).HasFocus().IsTrue, errorMessage:"wait for zip to lose focus"),
						x => AddressWrapper.Controls.Generic.City(x).ShouldHaveFocus()
					);
			}
		}

		[TestFixture]
		public class When_creating_a_new_bankruptcy_case_with_PACER_data__us_trustee : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			private BankruptcyParticipantNewPageWrapper _wrapper;

			protected override void BeforeFirstTest()
			{
				base.BeforeFirstTest();
				_wrapper = Start
					.OnTheNewBankruptcyPage()
					.FillPacerData()
					.SaveWithPacerData()
					.ReturnToBankruptcyCaseDetails()
					.AddUSTrustee();
			}

			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				_wrapper.UiState(
					x =>
					{
						if (x.NavigationControlWithId("clear").IsVisible().IsTrue)
						{
							x.NavigationControlWithId("clear").ClickAndWaitForAngular();
						}
					},
					x => x.WaitUntil(y => ((string)AddressWrapper.Controls.Generic.ZipCode(y).Text()).Length == 0, errorMessage:"wait for zip to change")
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
						x => x.WaitUntil(y => !AddressWrapper.Controls.Generic.ZipCode(y).HasTextValue("78665"), errorMessage:"Wait for zip to change")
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
						x => x.WaitUntil(y => AddressWrapper.Controls.Address2Prefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage:"wait for addressStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Address2Prefix.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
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
						x => x.WaitUntil(y => AddressWrapper.Controls.Address2Prefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage:"wait for addressStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Address2Prefix.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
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
			public void Given_street_is_entered_and_no_value_in_State_field_and_focus_leaves_the_populated_City_field__Should_move_focus_to_ZipCode()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.City(x).SetTo("Round Rock").Tab(2),
						x => AddressWrapper.Controls.Generic.ZipCode(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_street_is_entered_and_no_value_in_Zip_field_and_focus_leaves_the_Zip_field__Should_move_focus_to_City_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => x.WaitUntil(y => !AddressWrapper.Controls.Generic.Street(x).HasFocus().IsTrue, errorMessage:"Wait for zip to lose focus"),
						x => AddressWrapper.Controls.Generic.City(x).ShouldHaveFocus()
					);
			}
		}
	}
}
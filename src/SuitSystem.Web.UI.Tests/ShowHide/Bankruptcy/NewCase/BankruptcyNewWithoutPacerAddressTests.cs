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
	public class BankruptcyNewWithoutPacerAddressTests
	{
		[TestFixture]
		public class When_creating_a_new_bankruptcy_case_without_PACER_data__attorney_data : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			[Test][Retry(2)]
			public void Given_attorney_address_Clear_is_clicked__Should_clear_the_address_fields_and_move_focus_to_the_street_field()
			{
				Start
					.OnTheNewBankruptcyPage()
					.FillMinimalFields()
					.SaveWithoutPacerData()
					.ReturnToBankruptcyCaseDetails()
					.AddAttorney()
					.PopulateAttorneyAddressVerifyAccumail()
					.UiState("clear attorney address",
						x => x.WaitUntil(y =>
						{
							y.NavigationControlWithId("clear").ClickAndWaitForAngular();
							return !AddressWrapper.Controls.Generic.ZipCode(y).HasTextValue("78665");
						}, errorMessage:"wait for attorney zip plus to change")
					)
					.UiState("verify attorney address changed",
						x => AddressWrapper.Controls.Generic.Street(x).ShouldHaveFocus(),
						x => AddressWrapper.Controls.Generic.Street(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.Generic.City(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Select"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("")
					);
			}

			[Test][Retry(2)]
			public void Given_attorney_street_and_zipcode_are_entered_and_focus_leaves_the_Zip_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				Start
					.OnTheNewBankruptcyPage()
					.FillMinimalFields()
					.SaveWithoutPacerData()
					.ReturnToBankruptcyCaseDetails()
					.AddAttorney()
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => y.InputWithId("accumailed_street").IsVisible().IsTrue, errorMessage:"wait for attorneyStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => x.InputWithId("accumailed_street").ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_attorney_street_city_and_state_are_entered_and_focus_leaves_the_State_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				Start
					.OnTheNewBankruptcyPage()
					.FillMinimalFields()
					.SaveWithoutPacerData()
					.ReturnToBankruptcyCaseDetails()
					.AddAttorney()
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.City(x).SetTo("round rock"),
						x => AddressWrapper.Controls.Generic.State(x).SetTo("Texas"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => y.InputWithId("accumailed_street").IsVisible().IsTrue, errorMessage:"wait for attorneyStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => x.InputWithId("accumailed_street").ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.AccumailedCity(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).ShouldBeEqualTo("78665"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_attorney_street_is_entered_and_focus_leaves_the_Street_field__Should_move_focus_to_ZipCode_field()
			{
				Start
					.OnTheNewBankruptcyPage()
					.FillMinimalFields()
					.SaveWithoutPacerData()
					.ReturnToBankruptcyCaseDetails()
					.AddAttorney()
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Blur(),
						x => AddressWrapper.Controls.Generic.ZipCode(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_attorney_street_is_entered_and_no_value_in_ZipCode_field_and_focus_leaves_the_ZipCode_field__Should_move_focus_to_City()
			{
				Start
					.OnTheNewBankruptcyPage()
					.FillMinimalFields()
					.SaveWithoutPacerData()
					.ReturnToBankruptcyCaseDetails()
					.AddAttorney()
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => AddressWrapper.Controls.Generic.City(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_attorney_street_is_entered_and_no_value_in_Zip_field_and_focus_leaves_the_Zip_field__Should_move_focus_to_City_field()
			{
				Start
					.OnTheNewBankruptcyPage()
					.FillMinimalFields()
					.SaveWithoutPacerData()
					.ReturnToBankruptcyCaseDetails()
					.AddAttorney()
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => x.WaitUntil(y => !AddressWrapper.Controls.Generic.Street(x).HasFocus().IsTrue, errorMessage:"wait for attorney street to lose focus"),
						x => AddressWrapper.Controls.Generic.City(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_focus_leaves_the_attorney_City_field_and_a_value_in_City_field__Should_move_focus_to_State_field()
			{
				Start
					.OnTheNewBankruptcyPage()
					.FillMinimalFields()
					.SaveWithoutPacerData()
					.ReturnToBankruptcyCaseDetails()
					.AddAttorney()
					.UiState(
						x => AddressWrapper.Controls.Generic.City(x).SetTo("Austin").Blur(),
						x => AddressWrapper.Controls.Generic.State(x).ShouldHaveFocus()
					);
			}
		}

		[TestFixture]
		public class When_creating_a_new_bankruptcy_case_without_PACER_data__debtor_1_data : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			private BankruptcyAttorneyNewPageWrapper _wrapper;

			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				_wrapper = Start
					.OnTheNewBankruptcyPage()
					.FillMinimalFields()
					.SaveWithoutPacerData()
					.ReturnToBankruptcyCaseDetails()
					.AddAttorney();
			}

			[Test][Retry(2)]
			public void Given_a_value_in_debtor_1_City_field_and_focus_leaves_the_debtor_1_City_field__Should_move_focus_to_State_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.City(x).SetTo("Austin").Blur(),
						x => AddressWrapper.Controls.Generic.State(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_debtor_1_address_Clear_is_clicked__Should_clear_the_address_fields_and_move_focus_to_the_street_field()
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
						x => x.WaitUntil(y => !AddressWrapper.Controls.Generic.ZipPlus(y).HasTextValue("78665"), errorMessage:"wait for debtor1 zip plus to change")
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
			public void Given_debtor_1_street_and_zipcode_are_entered_and_focus_leaves_the_Zip_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				_wrapper
					.UiState(x =>
								AddressWrapper.Controls.Generic.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.Generic.AccumailedStreet(y).IsVisible().IsTrue, errorMessage: "wait for debtor1AddressStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_debtor_1_street_city_and_state_are_entered_and_focus_leaves_the_State_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				_wrapper
					.UiState(x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.City(x).SetTo("round rock"),
						x => AddressWrapper.Controls.Generic.State(x).SetTo("Texas"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.Generic.AccumailedStreet(y).IsVisible().IsTrue, errorMessage: "wait for debtor2AddressStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.AccumailedCity(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).ShouldBeEqualTo("78665"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_debtor_1_street_is_entered_and_focus_leaves_the_Street_field__Should_move_focus_to_ZipCode_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Blur(),
						x => AddressWrapper.Controls.Generic.ZipCode(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_debtor_1_street_is_entered_and_no_value_in_ZipCode_field_and_focus_leaves_the_ZipCode_field__Should_move_focus_to_City()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => AddressWrapper.Controls.Generic.City(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_debtor_1_street_is_entered_and_no_value_in_Zip_field_and_focus_leaves_the_Zip_field__Should_move_focus_to_City_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => x.WaitUntil(y => !AddressWrapper.Controls.Generic.Street(x).HasFocus().IsTrue, errorMessage:"wait for debtor1 street to lose focus"),
						x => AddressWrapper.Controls.Generic.City(x).ShouldHaveFocus()
					);
			}
		}

		[TestFixture]
		public class When_creating_a_new_bankruptcy_case_without_PACER_data__debtor_2_data : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			private BankruptcyAttorneyNewPageWrapper _wrapper;

			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				_wrapper = Start
					.OnTheNewBankruptcyPage()
					.FillMinimalFields()
					.SaveWithoutPacerData()
					.ReturnToBankruptcyCaseDetails().AddAttorney();
			}

			[Test][Retry(2)]
			public void Given_a_value_in_debtor_2_City_field_and_focus_leaves_the_debtor_2_City_field__Should_move_focus_to_State_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.City(x).SetTo("Austin").Blur(),
						x => AddressWrapper.Controls.Generic.State(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_debtor_2_address_Clear_is_Clicked__Should_clear_the_address_fields_and_move_focus_to_the_street_field()
			{
				_wrapper
					.UiState("populate 2nd debtor's address",
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					)
					.UiState("clear 2nd debtor's address",
						x => x.NavigationControlWithId("clear").ClickAndWaitForAngular(),
						x => x.WaitUntil(y => !AddressWrapper.Controls.Generic.ZipPlus(y).HasTextValue("78665"), errorMessage:"wait for debtor2 zip plus to change")
					)
					.UiState("make sure it is clear",
						x => AddressWrapper.Controls.Generic.Street(x).ShouldHaveFocus(),
						x => AddressWrapper.Controls.Generic.Street(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.Generic.City(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Select"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("")
					);
			}

			[Test][Retry(2)]
			public void Given_debtor_2_street_and_zipcode_are_entered_and_focus_leaves_the_Zip_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.Generic.AccumailedStreet(y).IsVisible().IsTrue, errorMessage: "wait for debtor2AddressStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_debtor_2_street_city_and_state_are_entered_and_focus_leaves_the_State_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.City(x).SetTo("round rock"),
						x => AddressWrapper.Controls.Generic.State(x).SetTo("Texas"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.Generic.AccumailedStreet(y).IsVisible().IsTrue, errorMessage: "wait for debtor2AddressStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.AccumailedCity(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).ShouldBeEqualTo("78665"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_debtor_2_street_is_entered_and_focus_leaves_the_Street_field__Should_move_focus_to_ZipCode_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Blur(),
						x => AddressWrapper.Controls.Generic.ZipCode(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_debtor_2_street_is_entered_and_no_value_in_ZipCode_field_and_focus_leaves_the_ZipCode_field__Should_move_focus_to_City()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => AddressWrapper.Controls.Generic.City(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_debtor_2_street_is_entered_and_no_value_in_Zip_field_and_focus_leaves_the_Zip_field__Should_move_focus_to_City_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => AddressWrapper.Controls.Generic.City(x).ShouldHaveFocus()
					);
			}
		}

		[TestFixture]
		public class When_creating_a_new_bankruptcy_case_without_PACER_data__trustee_data : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			private BankruptcyAttorneyNewPageWrapper _wrapper;

			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				_wrapper = Start
					.OnTheNewBankruptcyPage()
					.FillMinimalFields()
					.SaveWithoutPacerData()
					.ReturnToBankruptcyCaseDetails()
					.AddAttorney();
			}

			[Test][Retry(2)]
			public void Given_a_value_in_trustee_City_field_and_focus_leaves_the_trustee_City_field__Should_move_focus_to_State_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.City(x).SetTo("Austin").Blur(),
						x => AddressWrapper.Controls.Generic.State(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_trustee_address_Clear_is_clicked__Should_clear_the_address_fields_and_move_focus_to_the_street_field()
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
						x => x.Page().ScrollToBottom(),
						x => x.NavigationControlWithId("clear").ClickAndWaitForAngular(),
						x => x.WaitUntil(y => !AddressWrapper.Controls.Generic.ZipPlus(y).HasTextValue("78665"), errorMessage:"wait for trustee zip plus to change")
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
			public void Given_trustee_street_and_zipcode_are_entered_and_focus_leaves_the_Zip_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => y.InputWithId("accumailed_street").IsVisible().IsTrue, errorMessage: "wait for trusteeStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_trustee_street_city_and_state_are_entered_and_focus_leaves_the_State_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.City(x).SetTo("round rock"),
						x => AddressWrapper.Controls.Generic.State(x).SetTo("Texas"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => y.InputWithId("accumailed_street").IsVisible().IsTrue, errorMessage: "wait for trusteeStreetAccumail to become visible"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.Generic.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.Generic.AccumailedCity(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_trustee_street_is_entered_and_focus_leaves_the_Street_field__Should_move_focus_to_ZipCode_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Blur(),
						x => AddressWrapper.Controls.Generic.ZipCode(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_trustee_street_is_entered_and_no_value_in_ZipCode_field_and_focus_leaves_the_ZipCode_field__Should_move_focus_to_City()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => AddressWrapper.Controls.Generic.City(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_trustee_street_is_entered_and_no_value_in_Zip_field_and_focus_leaves_the_Zip_field__Should_move_focus_to_City_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => AddressWrapper.Controls.Generic.City(x).ShouldHaveFocus()
					);
			}
		}
	}
}
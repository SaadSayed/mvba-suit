using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.ShowHide.Suits.Tract
{
	[UsedImplicitly]
	public class SuitTractNewAddressTests
	{
		[TestFixture]
		public class When_editing_the_address_for_a_new_suit_tract : BrowserTestBase
		{
			private SuitTractNewPageWrapper _wrapper;

			protected override void BeforeFirstTest()
			{
				_wrapper = Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewTract();
				base.BeforeFirstTest();
			}

			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				_wrapper.UiState(
					x => 
					{
						if (x.NavigationControlWithId("situsAddress_clear").IsVisible().IsTrue)
						{
							x.NavigationControlWithId("situsAddress_clear").ClickAndWaitForAngular();
							x.WaitUntil(y => ((string)AddressWrapper.Controls.SitusAddressPrefix.ZipCode(y).Text()).Length == 0, errorMessage: "Wait for zip to change");
						}
					}
				);
			}

			[Test][Retry(2)]
			public void Given_a_value_in_City_field_and_focus_leaves_the_City_field__Should_move_focus_to_State_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.SitusAddressPrefix.City(x).SetTo("Austin").Blur(),
						x => AddressWrapper.Controls.SitusAddressPrefix.State(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_clear_is_clicked__Should_clear_the_address_fields_and_move_focus_to_the_street_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.SitusAddressPrefix.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.SitusAddressPrefix.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.SitusAddressPrefix.CareOf(x).Focus(),
						x => x.WaitForSpinnerToHide(),
						x => AddressWrapper.Controls.SitusAddressPrefix.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.SitusAddressPrefix.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.SitusAddressPrefix.ZipPlus(x).ShouldBeEqualTo("2413")
					)
					.UiState(
						x => x.NavigationControlWithId("situsAddress_clear").ClickAndWaitForAngular(),
						x => x.WaitUntil(y => !AddressWrapper.Controls.SitusAddressPrefix.ZipCode(y).HasTextValue("78665"), errorMessage:"Wait for zip to change")
					)
					.UiState(
						x => AddressWrapper.Controls.SitusAddressPrefix.Street(x).ShouldHaveFocus(),
						x => AddressWrapper.Controls.SitusAddressPrefix.Street(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.SitusAddressPrefix.City(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.SitusAddressPrefix.State(x).SelectedOptionShouldBeEqualTo("Select"),
						x => AddressWrapper.Controls.SitusAddressPrefix.ZipCode(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.SitusAddressPrefix.ZipPlus(x).ShouldBeEqualTo("")
					);
			}

			[Test][Retry(2)]
			public void Given_street_and_zipcode_are_entered_and_focus_leaves_the_Zip_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.SitusAddressPrefix.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.SitusAddressPrefix.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.SitusAddressPrefix.CareOf(x).Focus(),
						x => x.WaitForSpinnerToHide(),
						x => x.WaitUntil(y => AddressWrapper.Controls.SitusAddressPrefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage: "wait for situsAddress_accumailed_street to become visible"),
						x => AddressWrapper.Controls.SitusAddressPrefix.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.SitusAddressPrefix.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.SitusAddressPrefix.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.SitusAddressPrefix.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.SitusAddressPrefix.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_street_city_and_state_are_entered_and_focus_leaves_the_State_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.SitusAddressPrefix.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.SitusAddressPrefix.City(x).SetTo("round rock"),
						x => AddressWrapper.Controls.SitusAddressPrefix.State(x).SetTo("Texas"),
						x => AddressWrapper.Controls.SitusAddressPrefix.CareOf(x).Focus(),
						x => x.WaitForSpinnerToHide(),
						x => x.WaitUntil(y => AddressWrapper.Controls.SitusAddressPrefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage: "wait for situsAddress_accumailed_street to become visible"),
						x => AddressWrapper.Controls.SitusAddressPrefix.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.SitusAddressPrefix.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.SitusAddressPrefix.City(x).ShouldBeEqualTo("round rock"),
						x => AddressWrapper.Controls.SitusAddressPrefix.AccumailedCity(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.SitusAddressPrefix.AccumailedCity(x).Element.Click(),
						x => AddressWrapper.Controls.SitusAddressPrefix.AccumailedCity(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.SitusAddressPrefix.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.SitusAddressPrefix.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.SitusAddressPrefix.ZipCode(x).ShouldBeEqualTo("78665"),
						x => AddressWrapper.Controls.SitusAddressPrefix.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_street_is_entered_and_focus_leaves_the_Street_field__Should_move_focus_to_ZipCode_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.SitusAddressPrefix.Street(x).SetTo("700 Jeffrey Way").Blur(),
						x => AddressWrapper.Controls.SitusAddressPrefix.ZipCode(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_street_is_entered_and_no_value_in_Zip_field_and_focus_leaves_the_Zip_field__Should_move_focus_to_City_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.SitusAddressPrefix.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => x.WaitUntil(y => !AddressWrapper.Controls.SitusAddressPrefix.Street(x).HasFocus().IsTrue, errorMessage:"wait for street to lose focus"),
						x => AddressWrapper.Controls.SitusAddressPrefix.City(x).ShouldHaveFocus()
					);
			}
		}

		[TestFixture]
		public class When_editing_the_address_for_a_new_suit_tract__special : BrowserTestBase
		{
			private SuitTractNewPageWrapper _wrapper;

			protected override void BeforeFirstTest()
			{
				base.BeforeFirstTest();
				_wrapper = Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewTract();
			}

			/// <summary>
			///     for some reason the tab at the end of the string in this test causes the "search enterprise"
			///     popup to trigger, so moved this test to its own fixture.
			/// </summary>
			[Test][Retry(2)]
			public void Given_street_is_entered_and_focus_leaves_the_Street_field__Should_move_focus_to_ZipCode_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.SitusAddressPrefix.Street(x).SetTo("700 Jeffrey Way\t"),
						x => AddressWrapper.Controls.SitusAddressPrefix.ZipCode(x).ShouldHaveFocus()
					);
			}
		}
	}
}
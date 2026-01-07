using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.ShowHide.Suits.Plaintiff
{
	[UsedImplicitly]
	public class PlaintiffAddressTests
	{
		[TestFixture]
		public class When_adding_a_new_plaintiff_to_a_suit : BrowserTestBase
		{
			private SuitPlaintiffNewPageWrapper _wrapper;

			protected override void BeforeFirstTest()
			{
				base.BeforeFirstTest();
				_wrapper = Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewPlaintiff();
			}

			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				_wrapper.UiState(
					x =>
					{
						if (x.NavigationControlWithId("attorney_clear").IsVisible().IsTrue)
						{
							x.NavigationControlWithId("attorney_clear").ClickAndWaitForAngular();
							x.WaitUntil(y => ((string)AddressWrapper.Controls.AttorneyPrefix.ZipCode(y).Text()).Length == 0, errorMessage: "Wait for zip to change");
						}
					}
				);
			}

			[Test][Retry(2)]
			public void Given_a_value_in_City_field_and_focus_leaves_the_City_field__Should_move_focus_to_State_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.AttorneyPrefix.City(x).SetTo("Austin").Blur(),
						x => AddressWrapper.Controls.AttorneyPrefix.State(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_clear_is_clicked__Should_clear_the_address_fields_and_move_focus_to_the_street_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.AttorneyPrefix.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.AttorneyPrefix.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.AttorneyPrefix.CareOf(x).Focus(),
						x => AddressWrapper.Controls.AttorneyPrefix.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.AttorneyPrefix.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.AttorneyPrefix.ZipPlus(x).ShouldBeEqualTo("2413")
					)
					.UiState(
						x => x.NavigationControlWithId("attorney_clear").ClickAndWaitForAngular(),
						x => x.WaitUntil(y => !AddressWrapper.Controls.AttorneyPrefix.ZipCode(y).HasTextValue("78665"), errorMessage: "Wait for zip to change")
					)
					.UiState(
						x => AddressWrapper.Controls.AttorneyPrefix.Street(x).ShouldHaveFocus(),
						x => AddressWrapper.Controls.AttorneyPrefix.Street(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.AttorneyPrefix.City(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.AttorneyPrefix.State(x).SelectedOptionShouldBeEqualTo("Select"),
						x => AddressWrapper.Controls.AttorneyPrefix.ZipCode(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.AttorneyPrefix.ZipPlus(x).ShouldBeEqualTo("")
					);
			}

			[Test][Retry(2)]
			public void Given_street_and_zipcode_are_entered_and_focus_leaves_the_Zip_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.AttorneyPrefix.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.AttorneyPrefix.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.AttorneyPrefix.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.AttorneyPrefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage: "wait for externalAttorneyStreetAccumail to become visible"),
						x => AddressWrapper.Controls.AttorneyPrefix.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.AttorneyPrefix.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.AttorneyPrefix.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.AttorneyPrefix.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.AttorneyPrefix.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_street_city_and_state_are_entered_and_focus_leaves_the_State_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.AttorneyPrefix.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.AttorneyPrefix.City(x).SetTo("round rock"),
						x => AddressWrapper.Controls.AttorneyPrefix.State(x).SetTo("Texas"),
						x => AddressWrapper.Controls.AttorneyPrefix.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.AttorneyPrefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage: "wait for externalAttorneyStreetAccumail to become visible"),
						x => AddressWrapper.Controls.AttorneyPrefix.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.AttorneyPrefix.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.AttorneyPrefix.City(x).ShouldBeEqualTo("round rock"),
						x => AddressWrapper.Controls.AttorneyPrefix.AccumailedCity(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.AttorneyPrefix.AccumailedCity(x).Element.Click(),
						x => AddressWrapper.Controls.AttorneyPrefix.AccumailedCity(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.AttorneyPrefix.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.AttorneyPrefix.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.AttorneyPrefix.ZipCode(x).ShouldBeEqualTo("78665"),
						x => AddressWrapper.Controls.AttorneyPrefix.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_street_is_entered_and_focus_leaves_the_Street_field__Should_move_focus_to_ZipCode_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.AttorneyPrefix.Street(x).SetTo("700 Jeffrey Way").Blur(),
						x => AddressWrapper.Controls.AttorneyPrefix.ZipCode(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_street_is_entered_and_no_value_in_State_field_and_focus_leaves_the_populated_City_field__Should_move_focus_to_ZipCode()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.AttorneyPrefix.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.AttorneyPrefix.City(x).SetTo("Austin").Tab(2),
						x => AddressWrapper.Controls.AttorneyPrefix.ZipCode(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_street_is_entered_and_no_value_in_Zip_field_and_focus_leaves_the_Zip_field__Should_move_focus_to_City_field()
			{
				_wrapper
					.UiState(
						x => AddressWrapper.Controls.AttorneyPrefix.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => x.WaitUntil(y => !AddressWrapper.Controls.AttorneyPrefix.Street(y).HasFocus().IsTrue, errorMessage: "wait for street to lose focus"),
						x => AddressWrapper.Controls.AttorneyPrefix.City(x).ShouldHaveFocus()
					);
			}
		}
	}
}
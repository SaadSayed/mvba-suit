using System.Linq;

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

namespace SuitSystem.Web.UI.Tests.Pages.Reference.Suit
{
	[UsedImplicitly]
	public class CommonServicePartyPageTests
	{
		[TestFixture]
		public class CommonServicePartyPageTestsWithoutPermissionToChangeLookUpData : BaseBrowserTestWithoutCanChangeLookupDataPermission
		{
			[Test][Retry(2)]
			public void When_asked_for_the_list_of_common_service_parties_without_permission_to_view_them__should_get_error_message()
			{
				Start.OnHomePage().Menu().Reference()
					.UiState(
						x => MenuReferenceWrapper.Controls.CommonServiceParties(x).IsVisible().ShouldBeFalse()
					)
					.UiState(
						x => x.NavigateTo(Core.Constants.Routes.CommonServiceParties()),
						x => x.WaitForSpinnerToHide(),
						x => x.WaitForPendingRequests(),
						x => x.Should_have_Error_message("You do not have permission to list common service parties.")
							);
			}
		}

		[TestFixture]
		public class CommonServicePartyPageTestsWithPermissionToChangeLookupData : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			[Test][Retry(2)]
			public void Given_tabbing_off_ServiceParty_on_Edit_page__should_move_focus_to_the_Service_CareOf_field()
			{
				Start.OnHomePage().Menu().Reference().CommonServiceParties()
					.AddNew()
					.UiState(
						x => x.InputWithLabel("Description:").SetTo(Description),
						x => x.WaitUntil(y => y.InputWithLabel("Description:").HasTextValue(Description)),
						x => x.InputWithLabel("Service Party:").SetTo("Service Party"),
						x => x.DropDownListWithLabel("Service Party Type:").SetTo(ServicePartyType.RegisteredAgent.Description)
					).Save()
					.UiState(
						x => x.InputWithId("serviceParty").SetTo("").Blur(),
						x => AddressWrapper.Controls.Generic.CareOf(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Should_be_able_to_create_a_new_Common_Service_Party()
			{
				Start.OnHomePage().Menu().Reference().CommonServiceParties()
					.AddNew()
					.UiState(
						x => x.InputWithLabel("Description:").SetTo(Description),
						x => x.WaitUntil(y => y.InputWithLabel("Description:").HasTextValue(Description)),
						x => x.InputWithLabel("Service Party:").SetTo("Service Party"),
						x => x.DropDownListWithLabel("Service Party Type:").SetTo(ServicePartyType.Director.Description))
					.SetAddressCountry(Country.UnitedStates, AddressWrapper.Controls.Generic.CountryType, AddressWrapper.Controls.Generic.State)
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Blur(),
						x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					)
					.Save()
					.UiState(
						x => x.InputWithLabel("Description:").ShouldBeEqualTo(Description)
					)
					.ReturnToCommonServicePartyList()
					.UiState(
						x => x.ButtonWithText("Download Labels").ShouldNotBeVisible(),
						x => x.ButtonWithText("Delete Checked").ShouldNotBeVisible(),
						x => x.WaitUntil(y => y.CheckBoxesWithName("commonServicePartyIds").Any()),
						x =>
						{
							var checkBox = x.CheckBoxesWithName("commonServicePartyIds").FirstOrDefault();
							checkBox?.ClickAndWaitForAngular();
						},
						x => x.ButtonWithText("Download Labels").ShouldBeVisible(),
						x => x.ButtonWithText("Delete Checked").ShouldBeVisible()
					)
					.DeleteChecked();
			}

			[Test][Retry(2)]
			public void Should_be_able_to_delete_a_Common_Service_Party_that_was_just_added()
			{
				Start.OnHomePage().Menu().Reference().CommonServiceParties()
					.AddNew()
					.UiState(
						x => x.InputWithLabel("Description:").SetTo(Description),
						x => x.WaitUntil(y => y.InputWithLabel("Description:").HasTextValue(Description)),
						x => x.InputWithLabel("Service Party:").SetTo("Service Party"),
						x => x.DropDownListWithLabel("Service Party Type:").SetTo(ServicePartyType.RegisteredAgent.Description))
					.SetAddressCountry(Country.UnitedStates, AddressWrapper.Controls.Generic.CountryType, AddressWrapper.Controls.Generic.State)
					.UiState(
						x => AddressWrapper.Controls.Generic.Street(x).SetTo("700 Jeffrey Way").Blur(),
						x => AddressWrapper.Controls.Generic.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.Generic.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeEqualTo("2413")
					)
					.Save()
					.UiState(
						x => x.InputWithLabel("Description:").ShouldBeEqualTo(Description)
					)
					.UiState(
						x => x.InputWithLabel("Description:").SetTo(Description2)
					)
					.Save()
					.UiState(
						x => x.InputWithLabel("Description:").ShouldBeEqualTo(Description2)
					)
					.UiState(x => x.ButtonWithText("Download Label").Exists().ShouldBeTrue())
					.Delete();
			}

			protected override void BeforeEachTest()
            {
                base.BeforeEachTest();
                ExecuteRawSql("delete from [commonserviceparty] where description = '" + Description + "' or description = '" + Description2 + "'");
			}
		}

		public const string Description = "AAAAServiceParty";
		public const string Description2 = "AServiceParty2";

		[TestFixture]
		public class Service_address_Country_tests : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			[Test][Retry(2)]
			public void Country_drop_down_should_not_contain__Other__option()
			{
				Start.OnHomePage().Menu().Reference().CommonServiceParties()
					.AddNew()
					.UiState(
						x => x.WaitUntil(y => AddressWrapper.Controls.Generic.CountryType(y).Exists().IsTrue, errorMessage:"wait for country ddl to render"),
						x => x.DropDownListWithId("countryType").ShouldNotHaveOption(Country.Other.Description)
					);
			}

			[Test][Retry(2)]
			public void Given_CountryType_Australia_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_County_and_Country_Name_fields_and_show_the_Postal_Code_field_and_filter_the_States_to_Australian_only()
			{
				Start.OnHomePage().Menu().Reference().CommonServiceParties()
					.AddNew()
					.SetAddressCountry(Country.Australia, AddressWrapper.Controls.Generic.CountryType, AddressWrapper.Controls.Generic.State)
					.UiState(
						x => x.WaitUntil(y => AddressWrapper.Controls.Generic.PostalCode(y).IsVisible().IsTrue, errorMessage:"wait for postal code to display"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.Generic.CountyName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.State(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.Generic.ZipCode(x).Label().ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.CountryName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.PostalCode(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Foreign.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Unknown.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Texas.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Sinaloa.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.BritishColumbia.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Queensland.Description).ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Given_CountryType_Canada_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_County_and_Country_Name_fields_and_show_the_Postal_Code_field_and_filter_the_States_to_Canadian_only()
			{
				Start.OnHomePage().Menu().Reference().CommonServiceParties()
					.AddNew()
					.SetAddressCountry(Country.Canada, AddressWrapper.Controls.Generic.CountryType, AddressWrapper.Controls.Generic.State)
					.UiState(
						x => x.WaitUntil(y => AddressWrapper.Controls.Generic.PostalCode(y).IsVisible().IsTrue, errorMessage:"wait for postal code to display"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.Generic.CountyName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.State(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.Generic.ZipCode(x).Label().ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.CountryName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.PostalCode(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Foreign.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Unknown.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Texas.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Sinaloa.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Queensland.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.BritishColumbia.Description).ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Given_CountryType_Mexico_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_County_and_Country_Name_fields_and_show_the_Postal_Code_field_and_filter_the_States_to_Mexican_only()
			{
				Start.OnHomePage().Menu().Reference().CommonServiceParties()
					.AddNew()
					.SetAddressCountry(Country.Mexico, AddressWrapper.Controls.Generic.CountryType, AddressWrapper.Controls.Generic.State)
					.UiState(
						x => x.WaitUntil(y => AddressWrapper.Controls.Generic.PostalCode(y).IsVisible().IsTrue, errorMessage:"wait for postal code to display"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.Generic.CountyName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.State(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.Generic.ZipCode(x).Label().ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.CountryName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.PostalCode(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Foreign.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Unknown.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Texas.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Queensland.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.BritishColumbia.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Sinaloa.Description).ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Given_CountryType_US_is_selected__Should_hide_the_Postal_Code_and_Country_Name_fields_and_show_the_Zip_Code_and_Zip_Plus_fields_and_filter_the_States_to_US_only()
			{
				Start.OnHomePage().Menu().Reference().CommonServiceParties()
					.AddNew()
					.SetAddressCountry(Country.UnitedStates, AddressWrapper.Controls.Generic.CountryType, AddressWrapper.Controls.Generic.State)
					.UiState(
						x => x.WaitUntil(y => AddressWrapper.Controls.Generic.ZipCode(y).IsVisible().IsTrue, errorMessage:"wait for zip code to display"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeVisible("street"),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeVisible("city"),
						x => AddressWrapper.Controls.Generic.CountyName(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.Generic.State(x).ShouldBeVisible("state"),
						x => AddressWrapper.Controls.Generic.ZipCode(x).ShouldBeVisible("zip code"),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldBeVisible("zip plus"),
						x => AddressWrapper.Controls.Generic.CountryName(x).ShouldNotBeVisible("country"),
						x => AddressWrapper.Controls.Generic.PostalCode(x).ShouldNotBeVisible("postal code"),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Foreign.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Unknown.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.BritishColumbia.Description).ShouldBeFalse("canada"),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Sinaloa.Description).ShouldBeFalse("mexico"),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Queensland.Description).ShouldBeFalse("australia"),
						x => AddressWrapper.Controls.Generic.State(x).HasOption(State.Texas.Description).ShouldBeTrue("tx")
					);
			}

			[Test][Retry(2)]
			public void Given_CountryType_Unknown_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_State_and_Country_Name_and_Postal_Code_and_County_fields()
			{
				Start.OnHomePage().Menu().Reference().CommonServiceParties()
					.AddNew()
					.UiState(
						x => x.WaitUntil(y => AddressWrapper.Controls.Generic.CountryType(y).Exists().IsTrue, errorMessage:"wait for Country ddl to render"),
						x => x.DropDownListWithId("countryType").SetTo(""),
						x => x.WaitUntil(y => !AddressWrapper.Controls.Generic.PostalCode(y).IsVisible().IsTrue, errorMessage:"wait for postal code to display"),
						x => AddressWrapper.Controls.Generic.Street(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.Generic.City(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.Generic.CountyName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.State(x).Label().ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.ZipCode(x).Label().ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.ZipPlus(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.CountryName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.Generic.PostalCode(x).ShouldNotBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Given_tabbing_off_ServicePartyType_on_New_page__should_move_focus_to_the_Service_CareOf_field()
			{
				Start.OnHomePage().Menu().Reference().CommonServiceParties()
					.AddNew()
					.UiState(
						x => x.DropDownListWithId("servicePartyType").SetTo("None").Blur(),
						x => AddressWrapper.Controls.Generic.CareOf(x).ShouldHaveFocus()
					);
			}
		}
	}
}
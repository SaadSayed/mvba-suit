using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Tests.Core.Extensions;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Reference.Suit
{
	[UsedImplicitly]
	public class CommonDefendantPageTests
	{
		[TestFixture]
		public class CommonDefendantPageTestsWithoutPermissionToChangeLookUpData : BaseBrowserTestWithoutCanChangeLookupDataPermission
		{
			[Test][Retry(2)]
			public void CommonDefendantListTest()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				var id = mediator.GetAllCommonDefendants().Shuffle().First().Id.ToString();

				Start
					.OnHomePage().Menu().Reference().CommonDefendants()
					.UiState(
						x => CommonDefendantListPageWrapper.Controls.DownloadLabels(x).ShouldNotBeVisible(),
						x => CommonDefendantListPageWrapper.Controls.New(x).ShouldNotBeVisible(),
						x => CommonDefendantListPageWrapper.Controls.DeleteChecked(x).ShouldNotBeVisible(),
						x =>
						{
							var checkBox = x.CheckBoxWithNameAndDataAttribute("commonDefendantIds", "id", id);
							checkBox?.ClickAndWaitForAngular();
						},
						x => CommonDefendantListPageWrapper.Controls.DownloadLabels(x).ShouldBeVisible(),
						x => CommonDefendantListPageWrapper.Controls.New(x).ShouldNotBeVisible(),
						x => CommonDefendantListPageWrapper.Controls.DeleteChecked(x).ShouldNotBeVisible()
					);
			}
		}

		[TestFixture]
		public class CommonDefendantPageTestsWithPermissionToChangeLookupData : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			private string _id;
			private const string Name = "ADefendant";

			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
                ExecuteRawSql("delete from commondefendant where name like '" + Name + "%'");
			}

			[Test][Retry(2)]
			public void CommonDefendantListTest()
			{
				const string description = "ADescription";
				Start
					.OnHomePage().Menu().Reference().CommonDefendants()
					.AddNew()
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.WaitForPendingRequests(100),
						x => x.InputWithLabel("Description:").SetTo(description),
						x => x.WaitUntil(y => y.InputWithLabel("Description:").HasTextValue(description)),
						x => x.InputWithLabel("Name:").SetTo(Name),
						x => x.WaitUntil(y => y.InputWithLabel("Name:").HasTextValue(Name)),
						x => x.DropDownListWithLabel("Common Service Party:").SelectAnyOptionExcept("(Select)")
					)
					.Save()
					.UiState(
						x => x.WaitUntil(y => !string.IsNullOrEmpty(y.GetHiddenDataValueWithId("id"))),
						x => _id = x.GetHiddenDataValueWithId("id"),
						x => x.InputWithLabel("Name:").ShouldBeEqualTo(Name)
					)
					.ReturnToCommonDefendantsList()
					.UiState(
						x => x.ButtonWithText("Download Labels").ShouldNotBeVisible(),
						x => x.ButtonWithText("Delete Checked").ShouldNotBeVisible(),
						x =>
						{
							var checkBox = x.CheckBoxWithNameAndDataAttribute("commonDefendantIds", "id", _id);
							checkBox?.ClickAndWaitForAngular();
						},
						x => x.ButtonWithText("Download Labels").ShouldBeVisible()
					)
					.DeleteChecked();
			}

			[Test][Retry(2)]
			public void CommonDefendantSmokeTest()
			{
				const string name2 = "ADefendant2";
				const string description = "ADescription";

				Start
					.OnHomePage().Menu().Reference().CommonDefendants()
					.AddNew()
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.InputWithLabel("Description:").SetTo(description),
						x => x.WaitUntil(y => y.InputWithLabel("Description:").HasTextValue(description)),
						x => x.InputWithLabel("Name:").SetTo(Name),
						x => x.WaitUntil(y => y.InputWithLabel("Name:").HasTextValue(Name)),
						x => x.DropDownListWithLabel("Common Service Party:").SelectAnyOptionExcept("Select")
					)
					.Save()
					.UiState(
						x => x.InputWithLabel("Name:").ShouldBeEqualTo(Name)
					)
					.UiState(
						x => x.InputWithLabel("Name:").SetTo(name2)
					)
					.Save()
					.UiState(
						x => x.InputWithLabel("Name:").ShouldBeEqualTo(name2)
					)
					.UiState(x => x.ButtonWithText("Download Label").Exists().ShouldBeTrue())

					.UiState(x => x.InputWithId("specialInstructions").ScrollToIt(200))
					.Delete();
			}
		}

		[TestFixture]
		public class Mailing_address_Country_tests : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			[Test][Retry(2)]
			public void Given_CountryType_Australia_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_County_and_Country_Name_fields_and_show_the_Postal_Code_field_and_filter_the_States_to_Australian_only()
			{
				Start
					.OnHomePage().Menu().Reference().CommonDefendants()
					.AddNew()
					.EnableMailingAddress()
					.SetMailingAddressCountry(Country.Australia)
					.UiState(
						x => x.WaitUntil(y => AddressWrapper.Controls.MailingAddressPrefix.PostalCode(y).IsVisible().IsTrue, errorMessage:"wait for postal code to display"),
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.CountryName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.PostalCode(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Foreign.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Unknown.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Texas.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Sinaloa.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.BritishColumbia.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Queensland.Description).ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Given_CountryType_Canada_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_County_and_Country_Name_fields_and_show_the_Postal_Code_field_and_filter_the_States_to_Canadian_only()
			{
				Start
					.OnHomePage().Menu().Reference().CommonDefendants()
					.AddNew()
					.EnableMailingAddress()
					.SetMailingAddressCountry(Country.Canada)
					.UiState(
						x => x.WaitUntil(y => AddressWrapper.Controls.MailingAddressPrefix.PostalCode(y).IsVisible().IsTrue, errorMessage:"wait for postal code to display"),
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.CountryName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.PostalCode(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Unknown.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Foreign.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Texas.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Sinaloa.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Queensland.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.BritishColumbia.Description).ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Given_CountryType_Mexico_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_County_and_Country_Name_fields_and_show_the_Postal_Code_field_and_filter_the_States_to_Mexican_only()
			{
				Start
					.OnHomePage().Menu().Reference().CommonDefendants()
					.AddNew()
					.EnableMailingAddress()
					.SetMailingAddressCountry(Country.Mexico)
					.UiState(
						x => x.WaitUntil(y => AddressWrapper.Controls.MailingAddressPrefix.PostalCode(y).IsVisible().IsTrue, errorMessage:"wait for postal code to display"),
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.CountryName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.PostalCode(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Unknown.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Foreign.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Texas.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Queensland.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.BritishColumbia.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Sinaloa.Description).ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Given_CountryType_Other_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_State_and_County_fields_and_show_the_Postal_Code_and_Country_Name_fields()
			{
				Start
					.OnHomePage().Menu().Reference().CommonDefendants()
					.AddNew()
					.EnableMailingAddress()
					.SetMailingAddressCountry(Country.Other)
					.UiState(
						x => x.WaitUntil(y => AddressWrapper.Controls.MailingAddressPrefix.PostalCode(y).IsVisible().IsTrue, errorMessage:"wait for postal code to display"),
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.CountryName(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.PostalCode(x).ShouldBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Given_CountryType_Unknown_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_State_and_Country_Name_and_Postal_Code_and_County_fields()
			{
				Start
					.OnHomePage().Menu().Reference().CommonDefendants()
					.AddNew()
					.EnableMailingAddress()
					.SetMailingAddressCountry(Country.Unknown)
					.UiState(
						x => x.WaitUntil(y => !AddressWrapper.Controls.MailingAddressPrefix.PostalCode(y).IsVisible().IsTrue, errorMessage:"wait for postal code to display"),
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.CountryName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.MailingAddressPrefix.PostalCode(x).ShouldNotBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Given_CountryType_US_is_selected__Should_hide_the_Postal_Code_and_Country_Name_fields_and_show_the_Zip_Code_and_Zip_Plus_fields_and_filter_the_States_to_US_only()
			{
				Start
					.OnHomePage().Menu().Reference().CommonDefendants()
					.AddNew()
					.EnableMailingAddress()
					.SetMailingAddressCountry(Country.UnitedStates)
					.UiState(
						x => x.WaitUntil(y => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(y).IsVisible().IsTrue, errorMessage:"wait for zip code to display"),
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).ShouldBeVisible("street"),
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).ShouldBeVisible("city"),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).ShouldBeVisible("state"),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).ShouldBeVisible("zip code"),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(x).ShouldBeVisible("zip plus"),
						x => AddressWrapper.Controls.MailingAddressPrefix.CountryName(x).ShouldNotBeVisible("country"),
						x => AddressWrapper.Controls.MailingAddressPrefix.PostalCode(x).ShouldNotBeVisible("postal code"),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Unknown.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Foreign.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.BritishColumbia.Description).ShouldBeFalse("canada"),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Queensland.Description).ShouldBeFalse("australia"),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Sinaloa.Description).ShouldBeFalse("mexico"),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Texas.Description).ShouldBeTrue("tx")
					);
			}
		}

		[TestFixture]
		public class Service_address_Country_tests : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			[Test][Retry(2)]
			public void Given_CountryType_Australia_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_County_and_Country_Name_fields_and_show_the_Postal_Code_field_and_filter_the_States_to_Australian_only()
			{
				Start
					.OnHomePage().Menu().Reference().CommonDefendants()
					.AddNew()
					.SetServiceAddressCountry(Country.Australia)
					.UiState(
						x => x.WaitUntil(y => AddressWrapper.Controls.ServiceAddressPrefix.PostalCode(y).IsVisible().IsTrue, errorMessage:"wait for postal code to display"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountryName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.PostalCode(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Foreign.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Unknown.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Texas.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Sinaloa.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.BritishColumbia.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Queensland.Description).ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Given_CountryType_Canada_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_County_and_Country_Name_fields_and_show_the_Postal_Code_field_and_filter_the_States_to_Canadian_only()
			{
				Start
					.OnHomePage().Menu().Reference().CommonDefendants()
					.AddNew()
					.SetServiceAddressCountry(Country.Canada)
					.UiState(
						x => x.WaitUntil(y => AddressWrapper.Controls.ServiceAddressPrefix.PostalCode(y).IsVisible().IsTrue, errorMessage:"wait for postal code to display"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountryName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.PostalCode(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Foreign.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Unknown.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Texas.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Sinaloa.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Queensland.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.BritishColumbia.Description).ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Given_CountryType_Mexico_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_County_and_Country_Name_fields_and_show_the_Postal_Code_field_and_filter_the_States_to_Mexican_only()
			{
				Start
					.OnHomePage().Menu().Reference().CommonDefendants()
					.AddNew()
					.SetServiceAddressCountry(Country.Mexico)
					.UiState(
						x => x.WaitUntil(y => AddressWrapper.Controls.ServiceAddressPrefix.PostalCode(y).IsVisible().IsTrue, errorMessage:"wait for postal code to display"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountryName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.PostalCode(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Foreign.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Unknown.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Texas.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Queensland.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.BritishColumbia.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Sinaloa.Description).ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Given_CountryType_Other_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_State_and_County_fields_and_show_the_Postal_Code_and_Country_Name_fields()
			{
				Start
					.OnHomePage().Menu().Reference().CommonDefendants()
					.AddNew()
					.SetServiceAddressCountry(Country.Other)
					.UiState(
						x => x.WaitUntil(y => AddressWrapper.Controls.ServiceAddressPrefix.PostalCode(y).IsVisible().IsTrue, errorMessage:"wait for postal code to display"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountryName(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.PostalCode(x).ShouldBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Given_CountryType_Unknown_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_State_and_Country_Name_and_Postal_Code_and_County_fields()
			{
				Start
					.OnHomePage().Menu().Reference().CommonDefendants()
					.AddNew()
					.SetServiceAddressCountry(Country.Unknown)
					.UiState(
						x => x.WaitUntil(y => !AddressWrapper.Controls.ServiceAddressPrefix.PostalCode(y).IsVisible().IsTrue, errorMessage:"wait for postal code to display"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountryName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.PostalCode(x).ShouldNotBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Given_CountryType_US_is_selected__Should_hide_the_Postal_Code_and_Country_Name_fields_and_show_the_Zip_Code_and_Zip_Plus_fields_and_filter_the_States_to_US_only()
			{
				Start
					.OnHomePage().Menu().Reference().CommonDefendants()
					.AddNew()
					.SetServiceAddressCountry(Country.UnitedStates)
					.UiState(
						x => x.WaitUntil(y => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(y).IsVisible().IsTrue, errorMessage:"wait for zip code to display"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).ShouldBeVisible("street"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).ShouldBeVisible("city"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).ShouldBeVisible("state"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).ShouldBeVisible("zip code"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldBeVisible("zip plus"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountryName(x).ShouldNotBeVisible("country"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.PostalCode(x).ShouldNotBeVisible("postal code"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Foreign.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Unknown.Description).ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.BritishColumbia.Description).ShouldBeFalse("canada"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Sinaloa.Description).ShouldBeFalse("mexico"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Queensland.Description).ShouldBeFalse("australia"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).HasOption(State.Texas.Description).ShouldBeTrue("tx")
					);
			}
		}
	}
}
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using OpenQA.Selenium.Interactions;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Defendant
{
	[UsedImplicitly]
	public class DefendantPageTests
	{
		[TestFixture]
		public class When_the_Defendant_has_a_Citation : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_be_able_to_delete_the_Citation()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFields().Save()
					.ReturnToCaseDetail()
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save()
					.ReturnToCase()
					.NewDefendant().FillMinimalFields()
					.UiState(
						x => x.InputWithLabel("Service Type:").SetTo(ServiceType.PersonalService.Description))
					.SetServiceAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => !AddressWrapper.Controls.ServiceAddressPrefix.City(x).HasTextValue(""), errorMessage: "focus on care-of, wait for service city to populate")
					)
					.Save()
					.BackToCase()
					.NewPlaintiff().AsMvbaClient().Save().Save()
					.ReturnToCase()
					.SelectDocuments()
					.NewCase()
					.Select(DocumentType.Petition)
					.Continue()
					.Generate()
					.SelectDocuments()
					.NewCase()
					.Select(DocumentType.Citation)
					.Continue()
					.UiState(
						x => x.Set("Signing Attorney: ").SelectAnyOptionExcept("Select"),
						x => x.CheckBoxesWithName("citationsFor").Count().ShouldBeGreaterThan(0)
					)
					.Generate()
					.ReturnToCase()
					.EditARandomDefendant()
					.EditFirstCitation()
					.Delete();
			}

			[Test][Retry(2)]
			public void Should_display__Served__first_in_the_Citation_outcome_options_list()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFields().Save()
					.ReturnToCaseDetail()
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save()
					.ReturnToCase()
					.NewDefendant().FillMinimalFields()
					.UiState(
						x => x.InputWithLabel("Service Type:").SetTo(ServiceType.PersonalService.Description))
					.SetServiceAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => !AddressWrapper.Controls.ServiceAddressPrefix.City(x).HasTextValue(""), errorMessage: "focus on care-of, wait for service city to populate")
					)
					.Save()
					.BackToCase()
					.NewPlaintiff().AsMvbaClient().Save().Save()
					.ReturnToCase()
					.SelectDocuments()
					.NewCase()
					.Select(DocumentType.Petition)
					.Continue()
					.Generate()
					.SelectDocuments()
					.NewCase()
					.Select(DocumentType.Citation)
					.Continue()
					.UiState(
						x => x.Set("Signing Attorney: ").SelectAnyOptionExcept("Select"),
						x => x.CheckBoxesWithName("citationsFor").Count().ShouldBeGreaterThan(0)
					)
					.Generate()
					.ReturnToCase()
					.EditARandomDefendant()
					.EditFirstCitation()
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.DropDownListWithId("outcome").Options.First().Text.ShouldBeEqualTo("Select"),
						x => x.DropDownListWithId("outcome").Options.Skip(1).First().Text.ShouldBeEqualTo(ServiceOutcomeType.Served.Description)
					);
			}

			[Test][Retry(2)]
			public void Should_display_defendant_name_on_the_citation_page()
			{
				const string defendantName = "Bobby";

				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFields().Save()
					.ReturnToCaseDetail()
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save()
					.ReturnToCase()
					.NewDefendant().FillMinimalFields(defendantName)
					.UiState(
						x => x.InputWithLabel("Service Type:").SetTo(ServiceType.PersonalService.Description))
					.SetServiceAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => !AddressWrapper.Controls.ServiceAddressPrefix.City(x).HasTextValue(""), errorMessage: "focus on care-of, wait for service city to populate")
					)
					.Save()
					.BackToCase()
					.NewPlaintiff().AsMvbaClient().Save().Save()
					.ReturnToCase()
					.SelectDocuments()
					.NewCase()
					.Select(DocumentType.Petition)
					.Continue()
					.Generate()
					.SelectDocuments()
					.NewCase()
					.Select(DocumentType.Citation)
					.Continue()
					.UiState(
						x => x.Set("Signing Attorney: ").SelectAnyOptionExcept("Select"),
						x => x.CheckBoxesWithName("citationsFor").Count().ShouldBeGreaterThan(0)
					)
					.Generate()
					.ReturnToCase()
					.EditARandomDefendant()
					.EditFirstCitation()
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => CitationEditPageWrapper.Controls.DefendantName(x).ShouldContainText(defendantName)
					);
			}

		}

		[TestFixture]
		public class Mailing_address_Country_tests : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_CountryType_Australia_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_County_and_Country_Name_fields_and_show_the_Postal_Code_field_and_filter_the_States_to_Australian_only()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant().FillMinimalFields()
					.EnableMailingAddress()
					.SetMailingAddressCountry(Country.Australia)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).SetTo("33 Wallaby Way")
					)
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
					)
					.Save()
					.UiState(
						x =>
						{
							if (AddressWrapper.Controls.MailingAddressPrefix.CountryType(x).IsNotVisible())
							{
								AddressWrapper.AddMailingAddress(x).UncheckIt();
								AddressWrapper.AddMailingAddress(x).CheckIt();
							}
						},
						x => AddressWrapper.Controls.MailingAddressPrefix.CountryType(x).HasTextValue(Country.Australia.Description),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Foreign.Description).ShouldBeFalse("foreign after save"),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Unknown.Description).ShouldBeFalse("unknown after save"),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Texas.Description).ShouldBeFalse("u.s. states after save"),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Sinaloa.Description).ShouldBeFalse("mexican states after save"),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.BritishColumbia.Description).ShouldBeFalse("canadian provinces after save"),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).HasOption(State.Queensland.Description).ShouldBeTrue("australian states after save")
					);
			}

			[Test][Retry(2)]
			public void Given_CountryType_Canada_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_County_and_Country_Name_fields_and_show_the_Postal_Code_field_and_filter_the_States_to_Canadian_only()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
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
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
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
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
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
			public void Given_CountryType_US_is_selected__Should_hide_the_Postal_Code_and_Country_Name_fields_and_show_the_Zip_Code_and_Zip_Plus_fields_and_filter_the_States_to_US_only()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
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

			[Test][Retry(2)]
			public void Given_CountryType_Unknown_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_State_and_Country_Name_and_Postal_Code_and_County_fields()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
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
		}

		[TestFixture]
		public class Service_address_Country_tests : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_CountryType_Australia_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_County_and_Country_Name_fields_and_show_the_Postal_Code_field_and_filter_the_States_to_Australian_only()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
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
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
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
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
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
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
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
			public void Given_CountryType_US_is_selected__Should_hide_the_Postal_Code_and_Country_Name_fields_and_show_the_Zip_Code_and_Zip_Plus_fields_and_filter_the_States_to_US_only()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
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

			[Test][Retry(2)]
			public void Given_CountryType_Unknown_is_selected__Should_hide_the_Zip_Code_and_Zip_Plus_and_State_and_Country_Name_and_Postal_Code_and_County_fields()
			{
				Start
					.WithANewSuit_click_Create_Case()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewDefendant()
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
		}

		[TestFixture]
		public class When_editing_first_defendant_of_a_case_that_has_multiple_defendants : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_not_have__Go_to__link()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty("Bosque").Save()
					.ReturnToCaseDetail()
					.NewDefendant().FillMinimalFields().Save().BackToCase()
					.NewDefendant().FillMinimalFields()
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual"),
						x => x.InputWithLabel("Name:").SetTo("John H Smith, Jr").Blur(),
						x => x.WaitUntil(y => y.InputWithLabel("Middle:").HasTextValue("H"))
					)
					.Save()
					.Previous()
					.UiState(
						x => x.NavigationControlWithId("lnkPrevious").ShouldNotBeVisible(),
						x => x.NavigationControlWithId("lnkNext").ShouldBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Should_have__Next__link()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty("Bosque").Save()
					.ReturnToCaseDetail()
					.NewDefendant().FillMinimalFields().Save().BackToCase()
					.NewDefendant().FillMinimalFields()
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual"),
						x => x.InputWithLabel("Name:").SetTo("John H Smith, Jr").Blur(),
						x => x.WaitUntil(y => y.InputWithLabel("Middle:").HasTextValue("H"))
					)
					.Save()
					.Previous()
					.UiState(
						x => x.NavigationControlWithId("lnkNext").ShouldBeVisible()
					);
			}
		}

		[TestFixture]
		public class When_editing_last_defendant_of_a_case_that_has_multiple_defendants : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_have__Previous__link_and_have__no__Next__link()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty("Bosque").Save()
					.ReturnToCaseDetail()
					.NewDefendant().FillMinimalFields().Save().BackToCase()
					.NewDefendant().FillMinimalFields()
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual"),
						x => x.InputWithLabel("Name:").SetTo("John H Smith, Jr").Blur(),
						x => x.WaitUntil(y => y.InputWithLabel("Middle:").HasTextValue("H"))
					)
					.Save()
					.UiState(
						x => x.NavigationControlWithId("lnkPrevious").ShouldBeVisible(),
						x => x.NavigationControlWithId("lnkNext").ShouldNotBeVisible()
					);
			}
		}

		[TestFixture]
		public class When_editing_non_first_non_last_defendant_of_a_case_that_has_multiple_defendants : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_have__Next__link()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty("Bosque").Save()
					.ReturnToCaseDetail()
					.NewDefendant().FillMinimalFields().Save().BackToCase()
					.NewDefendant().FillMinimalFields().UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual"),
						x => x.InputWithLabel("Name:").SetTo("John M Smith, Jr").Blur(),
						x => x.WaitUntil(y => y.InputWithLabel("Middle:").HasTextValue("M"))
					)
					.Save().BackToCase()
					.NewDefendant().FillMinimalFields()
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual"),
						x => x.InputWithLabel("Name:").SetTo("John L Smith, Jr").Blur(),
						x => x.WaitUntil(y => y.InputWithLabel("Middle:").HasTextValue("L"))
					)
					.Save()
					.Previous()
					.UiState(
						x => x.NavigationControlWithId("lnkNext").ShouldBeVisible()
					);
			}

			[Test][Retry(2)]
			public void Should_have__Previous__link()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty("Bosque").Save()
					.ReturnToCaseDetail()
					.NewDefendant().FillMinimalFields().Save().BackToCase()
					.NewDefendant().FillMinimalFields().UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual"),
						x => x.InputWithLabel("Name:").SetTo("John M Smith, Jr").Blur(),
						x => x.WaitUntil(y => y.InputWithLabel("Middle:").HasTextValue("M"))
					)
					.Save().BackToCase()
					.NewDefendant().FillMinimalFields()
					.UiState(
						x => x.InputWithLabel("Defendant Type:").SetTo("Individual"),
						x => x.InputWithLabel("Name:").SetTo("John L Smith, Jr").Blur(),
						x => x.WaitUntil(y => y.InputWithLabel("Middle:").HasTextValue("L"))
					)
					.Save()
					.Previous()
					.UiState(
						x => x.NavigationControlWithId("lnkNext").ShouldBeVisible()
					);
			}
		}

		[TestFixture]
		public class When_multiple_tracts_are_added_from_enterprise_search : BrowserTestBase
		{
            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
				EnterprisePropertyAccountData.Populate("BosqueDataload.data");
			}

			[Test][Retry(2)]
			public void Defendants_should_be_automatically_linked_to_the_tracts()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty("Bosque").Save()
					.ReturnToCaseDetail()
					.NewDefendant().FillMinimalFields().Save().BackToCase()
					.NewTract()
					.CreateFromEnterpriseSearch(ownerName:"Co*")
					.EditARandomDefendant()
					.UiState(
						x => x.WaitUntil(y => y.CheckBoxWithId("tractIds_0").Exists().IsTrue),
						x => x.CheckBoxWithId("tractIds_0").ShouldBeChecked()
					);
			}

			[Test][Retry(2)]
			public void Defendants_that_are_linked_to_tracts_should_remain_linked_after_Save()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty("Bosque").Save()
					.ReturnToCaseDetail()
					.NewDefendant().FillMinimalFields().Save().BackToCase()
					.NewTract()
					.CreateFromEnterpriseSearch(accountNumber: "R0*", ownerName:"")
					.EditARandomDefendant()
					.UiState(
						x => x.WaitUntil(y => y.CheckBoxWithId("tractIds_0").Exists().IsTrue),
						x => x.CheckBoxWithId("tractIds_0").ShouldBeChecked()
					)
					.Save()
					.UiState(
						x => x.WaitUntil(y => y.CheckBoxWithId("tractIds_0").Exists().IsTrue),
						x => x.CheckBoxWithId("tractIds_0").ShouldBeChecked()
					);
			}

			[Test][Retry(2)]
			public void Defendants_that_are_relinked_to_tracts_after_unlinking_should_remain_linked_after_Save()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty("Bosque").Save()
					.ReturnToCaseDetail()
					.NewDefendant().FillMinimalFields().Save().BackToCase()
					.NewTract()
					.CreateFromEnterpriseSearch(accountNumber: "R0*", ownerName:"")
					.EditARandomDefendant()
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => new Actions(x.Browser).MoveToElement(x.ListWithId("lstTracts").Element.RemoteWebElement).Perform()
					)
					.UiState(
						x => x.WaitUntil(y => y.CheckBoxWithId("tractIds_0").Exists().IsTrue),
						x => x.CheckBoxWithId("tractIds_0").ShouldBeChecked(),
						x => x.CheckBoxWithId("tractIds_0").UncheckIt()
					)
					.Save()
					.UiState(
						x=>x.WaitUntil(y=>y.CheckBoxWithId("tractIds_0").Exists().IsTrue),
						x => x.CheckBoxWithId("tractIds_0").ShouldNotBeChecked(),
						x => x.CheckBoxWithId("tractIds_0").CheckIt()
					)
					.Save()
					.UiState(
						x => x.WaitUntil(y => y.CheckBoxWithId("tractIds_0").Exists().IsTrue),
						x => x.CheckBoxWithId("tractIds_0").ShouldBeChecked()
					);
			}

			[Test][Retry(2)]
			public void Defendants_that_are_unlinked_from_tracts_should_remain_unlinked_after_Save()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty("Bosque").Save()
					.ReturnToCaseDetail()
					.NewDefendant().FillMinimalFields().Save().BackToCase()
					.NewTract()
					.CreateFromEnterpriseSearch(accountNumber: "R0*", ownerName:"")
					.EditARandomDefendant()
					.UiState(
						x => x.WaitUntil(y => y.CheckBoxWithId("tractIds_0").Exists().IsTrue),
						x => x.CheckBoxWithId("tractIds_0").ScrollToIt(),
						x => x.CheckBoxWithId("tractIds_0").ShouldBeChecked(),
						x => x.CheckBoxWithId("tractIds_0").UncheckIt()
					)
					.Save()
					.UiState(
						x => x.WaitUntil(y => y.CheckBoxWithId("tractIds_0").Exists().IsTrue),
						x => x.CheckBoxWithId("tractIds_0").ShouldNotBeChecked()
					);
			}

			[Test][Retry(2)]
			public void Unlink_a_linked_tract_AND_link_an_unlinked_tract__Should_retain_both_changes_after_Save()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty("Bosque").Save()
					.ReturnToCaseDetail()
					.NewDefendant().FillMinimalFields().Save().BackToCase()
					.NewTract()
					.CreateFromEnterpriseSearch(accountNumber: "R0*", ownerName:"")
					.EditARandomDefendant()
					.UiState( "uncheck first tract",
						x => x.WaitUntil(y => y.CheckBoxWithId("tractIds_0").Exists().IsTrue),
						x => x.CheckBoxWithId("tractIds_0").ScrollToIt(),
						x => x.CheckBoxWithId("tractIds_0").ShouldBeChecked(),
						x => x.CheckBoxWithId("tractIds_0").UncheckIt()
					)
					.Save()
					.UiState( "change both checks at the same time",
						x => x.WaitUntil(y => y.CheckBoxWithId("tractIds_0").Exists().IsTrue),
						x => x.CheckBoxWithId("tractIds_0").ScrollToIt(),
						x => x.CheckBoxWithId("tractIds_0").ShouldNotBeChecked(),
						x => x.CheckBoxWithId("tractIds_0").CheckIt(),
						x => x.CheckBoxWithId("tractIds_1").ScrollToIt(),
						x => x.CheckBoxWithId("tractIds_1").ShouldBeChecked(),
						x => x.CheckBoxWithId("tractIds_1").UncheckIt()
					)
					.Save()
					.UiState( "verify that both changes were saved",
						x => x.WaitUntil(y => y.CheckBoxWithId("tractIds_0").Exists().IsTrue),
						x => x.CheckBoxWithId("tractIds_0").ShouldBeChecked(),
						x => x.CheckBoxWithId("tractIds_1").ShouldNotBeChecked()
					);
			}
		}
	}
}
using System;
using System.Threading;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using MvbaCore.ApplicationConfiguration;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.MaybeFlaky.ShowHide.Reference.Suit
{
	[UsedImplicitly]
	public class CommonDefendantAddressTests
	{
		[TestFixture]
		public class When_adding_a_common_defendant__mailing_address : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			private CommonDefendantNewPageWrapper _pageWrapper;

			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				_pageWrapper = Start
					.OnHomePage().Menu().Reference().CommonDefendants()
					.AddNew()
					.EnableMailingAddress()
					.UiState(
						x =>
						{
							if (AddressWrapper.Controls.MailingAddressPrefix.ClearButton(x).IsVisible().IsTrue)
							{
								AddressWrapper.Controls.MailingAddressPrefix.ClearButton(x).ClickAndWaitForAngular();
							}
						},
						x => x.WaitUntil(y => ((string)AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(y).Text()).Length == 0, errorMessage:"wait for zip to change")
				);
			}
			
			[Test][Retry(2)]
			public void Given_mailing_address_Clear_is_clicked__Should_clear_the_address_fields_and_move_focus_to_the_street_field()
			{
				_pageWrapper
					.SetMailingAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.MailingAddressPrefix.ClearButton(x).ClickAndWaitForAngular()
					)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.ClearButton(x).ClickAndWaitForAngular(),
						x => x.WaitUntil(y => AddressWrapper.Controls.MailingAddressPrefix.Street(y).HasFocus().IsTrue, errorMessage:"wait for street to have focus")
					)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).ShouldHaveFocus(),
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).SelectedOptionShouldBeEqualTo("Select"),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipPlus(x).ShouldBeEqualTo("")
					);
			}

			[Test][Retry(2)]
			public void Given_mailing_street_and_zipcode_are_entered_and_focus_leaves_the_Zip_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				var accumailEnabled = IoCUtility.GetInstance<IApplicationConfigurationSettingProvider>().GetSettingAsBool(Accumail.Common.Constants.ApplicationConfigurationKeys.AccuMail.AccumailEnabled);
				if (!accumailEnabled)
				{
					return;
				}
				_pageWrapper
					.SetMailingAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.MailingAddressPrefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage:"wait for mailingAddress_accumailed_street to become visible"),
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
				var accumailEnabled = IoCUtility.GetInstance<IApplicationConfigurationSettingProvider>().GetSettingAsBool(Accumail.Common.Constants.ApplicationConfigurationKeys.AccuMail.AccumailEnabled);
				if (!accumailEnabled)
				{
					return;
				}
				_pageWrapper
					.SetMailingAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).SetTo("round rock"),
						x => AddressWrapper.Controls.MailingAddressPrefix.State(x).SetTo("Texas"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.MailingAddressPrefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage:"wait for mailingAddress_accumailed_street to become visible"),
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
				_pageWrapper
					.SetMailingAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).SetTo("700 Jeffrey Way").Blur(),
						x => AddressWrapper.Controls.MailingAddressPrefix.ZipCode(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_mailing_street_is_entered_and_no_value_in_Zip_field_and_focus_leaves_the_Zip_field__Should_move_focus_to_City_field()
			{
				_pageWrapper
					.SetMailingAddressCountry(Country.UnitedStates)
					.UiState(
						x => AddressWrapper.Controls.MailingAddressPrefix.Street(x).SetTo("700 Jeffrey Way").Tab(2),
						x => x.WaitUntil(y => !AddressWrapper.Controls.MailingAddressPrefix.Street(x).HasFocus().IsTrue, errorMessage:"Wait for mailing address street to lose focus"),
						x => AddressWrapper.Controls.MailingAddressPrefix.City(x).ShouldHaveFocus()
					);
			}
		}

		[TestFixture]
		public class When_adding_a_common_defendant__service_address : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			private CommonDefendantNewPageWrapper _pageWrapper;

			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				_pageWrapper = Start
					.OnHomePage().Menu().Reference().CommonDefendants()
					.AddNew()
					.UiState(
						x =>
						{
							if (AddressWrapper.Controls.ServiceAddressPrefix.ClearButton(x).IsVisible().IsTrue)
							{
								AddressWrapper.Controls.ServiceAddressPrefix.ClearButton(x).ClickAndWaitForAngular();
							}
						},
						x => x.WaitUntil(y => ((string)AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(y).Text()).Length == 0, errorMessage:"wait for zip to change")
					);
			}

			[Test][Retry(2)]
			public void Given_a_value_in_City_field_and_focus_leaves_the_service_City_field__Should_move_focus_to_County_field()
			{
				_pageWrapper
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).SetTo("Austin").Blur(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_no_value_in_City_field__Should_move_focus_to_County_field()
			{
				_pageWrapper
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).SetTo("\t"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_service_address_Clear_is_clicked__Should_clear_the_address_fields_and_move_focus_to_the_street_field()
			{
				_pageWrapper
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).SetTo("w"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ClearButton(x).ClickAndWaitForAngular()
					)
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.ClearButton(x).ClickAndWaitForAngular(),
						x => x.WaitUntil(y => AddressWrapper.Controls.ServiceAddressPrefix.Street(y).HasFocus().IsTrue, errorMessage:"Wait for street to have focus")
					)
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).ShouldHaveFocus(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldBeEqualTo(""),
						x => AddressWrapper.Controls.ServiceAddressPrefix.AccumailedCountyName(x).IsVisible().ShouldBeFalse(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).SelectedOptionShouldBeEqualTo("Select"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).HasTextValue("").ShouldBeTrue(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldBeEqualTo("")
					);
			}

			[Test][Retry(2)]
			public void Given_service_street_and_zipcode_are_entered_and_focus_leaves_the_Zip_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				var accumailEnabled = IoCUtility.GetInstance<IApplicationConfigurationSettingProvider>().GetSettingAsBool(Accumail.Common.Constants.ApplicationConfigurationKeys.AccuMail.AccumailEnabled);
				if (!accumailEnabled)
				{
					return;
				}

				_pageWrapper
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).SetTo("ww"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).SetTo("round rock"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).SetTo("78665"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.ServiceAddressPrefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage:"wait for serviceAddress_accumailed_street to become visible"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).ShouldBeEqualTo("700 jeffrey way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.AccumailedStreet(x).ShouldBeEqualTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.AccumailedCity(x).ShouldBeEqualTo("Round Rock"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.AccumailedCountyName(x).ShouldBeEqualTo("Williamson"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.AccumailedCountyName(x).Element.Click(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.AccumailedCountyName(x).ShouldNotBeVisible(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.CountyName(x).ShouldBeEqualTo("Williamson"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).SelectedOptionShouldBeEqualTo("Texas"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipPlus(x).ShouldBeEqualTo("2413")
					);
			}

			[Test][Retry(2)]
			public void Given_service_street_city_and_state_are_entered_and_focus_leaves_the_State_field__Should_Accumail_the_address_and_populate_the_fields()
			{
				var accumailEnabled = IoCUtility.GetInstance<IApplicationConfigurationSettingProvider>().GetSettingAsBool(Accumail.Common.Constants.ApplicationConfigurationKeys.AccuMail.AccumailEnabled);
				if (!accumailEnabled)
				{
					return;
				}

				_pageWrapper
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 jeffrey way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).SetTo("round rock"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).SetTo("Texas"),
						x => AddressWrapper.Controls.Generic.CareOf(x).Focus(),
						x => x.WaitUntil(y => AddressWrapper.Controls.ServiceAddressPrefix.AccumailedStreet(y).IsVisible().IsTrue, errorMessage:"wait for serviceAddress_accumailed_street to become visible"),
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
				_pageWrapper
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 Jeffrey Way").Blur(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_service_street_is_entered_and_no_value_in_State_field_and_focus_leaves_the_State_field__Should_move_focus_to_ZipCode()
			{
				_pageWrapper
					.UiState(
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).SetTo("Austin"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.State(x).SetTo("").Tab(),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ZipCode(x).ShouldHaveFocus()
					);
			}

			[Test][Retry(2)]
			public void Given_service_street_is_entered_and_no_value_in_Zip_field_and_focus_leaves_the_Zip_field__Should_move_focus_to_City_field()
			{
				_pageWrapper
					.UiState(
						x => new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(100)),
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 Jeffrey Way"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.ClearButton(x).ClickAndWaitForAngular(),
						x => x.WaitUntil(y => AddressWrapper.Controls.ServiceAddressPrefix.City(y).HasTextValue(""), errorMessage: "wait for service city to be empty"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.Street(x).SetTo("700 Jeffrey Way").Blur().Blur(),
						x => x.WaitUntil(y => !AddressWrapper.Controls.ServiceAddressPrefix.Street(y).HasFocus().IsTrue, errorMessage:"wait for service street to lose focus"),
						x => x.WaitUntil(y => AddressWrapper.Controls.ServiceAddressPrefix.City(y).HasFocus().IsTrue, errorMessage:"wait for service city to get focus"),
						x => AddressWrapper.Controls.ServiceAddressPrefix.City(x).ShouldHaveFocus()
					);
			}
		}
	}
}
using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Tests.Core.Xpertdoc.Extensions.Domain
{
	[UsedImplicitly]
	public class DefendantExtensionTests
	{
		public class DefendantExtensionTestsBase
		{
			protected const string AbcCompany = "ABC Company, Inc.";
			private const string CountyName = "Travis";
			protected Case Case;
			protected County County;
			protected Defendant Defendant;

			[SetUp]
			public void SetUp()
			{
				County = new County
				         {
					         Name = CountyName,
					         ServiceOfficer = ServiceOfficer.Sheriff
				         };
				var defendant = new Defendant
				                {
					                ServiceAddress = new AddressWithCountryAndCounty
					                                 {
						                                 County = CountyName,
						                                 State = State.Texas
					                                 },
					                Name = "Name",
					                Alias = null,
					                DefendantType = SuitDefendantType.Individual
				                };
				Defendant = defendant;

				Case = new Case
				       {
					       FilingCounty = new County
					                      {
						                      Name = "Brazos"
					                      }
				       };
			}
		}

		[TestFixture]
		public class When_asked_for_Defendant_WaiverOfServiceNameLanguage : DefendantExtensionTestsBase
		{
			[Test][Retry(2)]
			public void Should_append_Defendant_name_if_the_defendant_does_not_have_service_party()
			{
				Defendant.DefendantType = SuitDefendantType.Individual;
				Defendant.GetWaiverOfServiceNameWithLanguage().ShouldBeEqualTo($"{Defendant.Name}, am the");
			}

			[Test][Retry(2)]
			public void Should_append_service_party_name_if_the_defendant_has_registered_agent_as_service_party()
			{
				Defendant.DefendantType = SuitDefendantType.GenericBusiness;
				Defendant.ServiceParty = "John Doe";
				Defendant.ServicePartyType = ServicePartyType.RegisteredAgent;
				Defendant.GetWaiverOfServiceNameWithLanguage().ShouldBeEqualTo($"{Defendant.ServiceParty}, am the {ServicePartyType.RegisteredAgent.Description} for {Defendant.Name}, a");
			}

			[Test][Retry(2)]
			public void Should_append_service_party_name_if_the_defendant_has_none_service_party()
			{
				Defendant.DefendantType = SuitDefendantType.GenericBusiness;
				Defendant.ServiceParty = "John Doe";
				Defendant.ServicePartyType = ServicePartyType.None;
				Defendant.GetWaiverOfServiceNameWithLanguage().ShouldBeEqualTo($"{Defendant.ServiceParty}, am the ____________________ of {Defendant.Name}, a");
			}

			[Test][Retry(2)]
			public void Should_append_service_party_name_if_the_defendant_has_any_other_service_party()
			{
				Defendant.DefendantType = SuitDefendantType.GenericBusiness;
				Defendant.ServiceParty = "John Doe";
				Defendant.ServicePartyType = ServicePartyType.LegalCounsel;
				Defendant.GetWaiverOfServiceNameWithLanguage().ShouldBeEqualTo($"{Defendant.ServiceParty}, am the {ServicePartyType.LegalCounsel.Description} of {Defendant.Name}, a");
			}
		}

		[TestFixture]
		public class When_asked_for_Defendant_WaiverOfServiceName : DefendantExtensionTestsBase
		{
			[Test][Retry(2)]
			public void Should_append_Defendant_name_if_the_defendant_does_not_have_service_party()
			{
				Defendant.DefendantType = SuitDefendantType.Individual;
				Defendant.GetWaiverOfServiceName().ShouldBeEqualTo($"{Defendant.Name}");
			}

			[Test][Retry(2)]
			public void Should_append_service_party_name_if_the_defendant_has_service_party()
			{
				Defendant.DefendantType = SuitDefendantType.GenericBusiness;
				Defendant.ServiceParty = "John Doe";
				Defendant.ServicePartyType = ServicePartyType.RegisteredAgent;
				Defendant.GetWaiverOfServiceName().ShouldBeEqualTo($"{Defendant.ServiceParty}");
			}
		}

		[TestFixture]
		public class When_asked_for_Defendant_WaiverOfServicePartyDescription : DefendantExtensionTestsBase
		{
			[Test][Retry(2)]
			public void Should_append_Defendant_name_if_the_defendant_does_not_have_service_party()
			{
				Defendant.DefendantType = SuitDefendantType.Individual;
				Defendant.GetWaiverOfServicePartyDescription().ShouldBeEqualTo(null);
			}

			[Test][Retry(2)]
			public void Should_append_service_party_name_if_the_defendant_has_none_service_party_type()
			{
				Defendant.DefendantType = SuitDefendantType.GenericBusiness;
				Defendant.ServiceParty = "John Doe";
				Defendant.ServicePartyType = ServicePartyType.None;
				Defendant.GetWaiverOfServicePartyDescription().ShouldBeEqualTo($"_____________ of {Defendant.Name}");
			}

			[Test][Retry(2)]
			public void Should_append_service_party_name_if_the_defendant_has_registered_agent_service_party_type()
			{
				Defendant.DefendantType = SuitDefendantType.GenericBusiness;
				Defendant.ServiceParty = "John Doe";
				Defendant.ServicePartyType = ServicePartyType.RegisteredAgent;
				Defendant.GetWaiverOfServicePartyDescription().ShouldBeEqualTo($"{Defendant.ServicePartyType.TemplateText} for {Defendant.Name}");
			}

			[Test][Retry(2)]
			public void Should_append_service_party_name_if_the_defendant_has_any_other_service_party_type()
			{
				Defendant.DefendantType = SuitDefendantType.GenericBusiness;
				Defendant.ServiceParty = "John Doe";
				Defendant.ServicePartyType = ServicePartyType.LegalCounsel;
				Defendant.GetWaiverOfServicePartyDescription().ShouldBeEqualTo($"{Defendant.ServicePartyType.TemplateText} of {Defendant.Name}");
			}
		}

		[TestFixture]
		public class When_asked_for_Defendant_Description : DefendantExtensionTestsBase
		{
			private string _alias;
			private string _corpState;
			private string _defendantInformation;
			private DefendantExtensions.DefendantDescription _description;
			private Func<string> _expected;
			private string _name;

			[Test][Retry(2)]
			public void Given_Federal_Government_with_a_business_state()
			{
				_expected = () => "The United States of America, through its agency and instrumentality, the Name";
				Test.Verify(
					with_defendant_type__Federal_Government,
					with_capacity__No_Personal_Liability,
					with_service_type__Secretary_of_State,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_State_of_Texas_with_a_business_state()
			{
				_expected = () => "Name";
				Test.Verify(
					with_defendant_type__State_of_Texas,
					with_capacity__No_Personal_Liability,
					with_service_type__Secretary_of_State,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Bank_in_a_different_state()
			{
				_expected = () => "Danvers Savings Bank, a " + _corpState + " " + SuitDefendantType.Bank.TemplateText;
				Test.Verify(
					with_defendant_type__Bank,
					without_an_alias,
					with_name__Danvers_Savings_Bank,
					with_business_status__Active,
					with_capacity__Lienholder,
					with_service_type__Personal_Service,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Active()
			{
				_expected = () => _name + ", a " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Active_and_is_foreign()
			{
				_expected = () => _name + ", a foreign " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Foreign,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Active_and_its_incorporation_state_is_not_specified()
			{
				_expected = () => _name + ", a " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__not_specified,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Active_in_consonant_state()
			{
				_expected = () => _name + ", a " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Active_in_unknown_location()
			{
				_expected = () => _name + ", a " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Unknown,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Active_in_vowel_state()
			{
				_expected = () => _name + ", an " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Alaska,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Inactive()
			{
				_expected = () => _name + ", an " + BusinessStatus.InActive.TemplateText + " Delaware " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Inactive,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Inactive_and_incorporated_in_Texas()
			{
				_expected = () => _name + ", " + _defendantInformation + ", an " + BusinessStatus.InActive.TemplateText + " " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Inactive,
					with_business_state__Texas,
					with_capacity__Personal_Liability,
					with_non_null_defendant_information,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Inactive_and_incorporated_in_an_Unknown_state()
			{
				_expected = () => _name + ", an " + BusinessStatus.InActive.TemplateText + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Inactive,
					with_business_state__Unknown,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Inactive_in_consonant_state()
			{
				_expected = () => _name + ", an " + BusinessStatus.InActive.TemplateText + " " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Inactive,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Inactive_in_vowel_state()
			{
				_expected = () => _name + ", an " + BusinessStatus.InActive.TemplateText + " " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Inactive,
					with_business_state__Alaska,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_with_an_alias()
			{
				_expected = () => _name + " " + _alias + ", a " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_an_alias,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_with_an_alias_and_defendant_information_and_a_state()
			{
				_expected = () => _name + " " + _alias + ", " + _defendantInformation
					+ ", a " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_an_alias,
					with_non_null_defendant_information,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_with_an_alias_and_defendant_information_and_is_foreign()
			{
				_expected = () => _name + " " + _alias + ", " + _defendantInformation
					+ ", a foreign " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_an_alias,
					with_non_null_defendant_information,
					with_business_status__Active,
					with_business_state__Foreign,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_with_an_alias_and_defendant_information_and_unknown_location()
			{
				_expected = () => _name + " " + _alias + ", " + _defendantInformation
					+ ", a " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_an_alias,
					with_non_null_defendant_information,
					with_business_status__Active,
					with_business_state__Unknown,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_without_an_alias()
			{
				_expected = () => _name + ", a " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Foreign_Corporate_Fiduciary_that_is_Active_and_is_foreign()
			{
				_expected = () => _name + ", a " + SuitDefendantType.ForeignCorporateFiduciary.TemplateText;
				Test.Verify(
					with_defendant_type__Foreign_Corporate_Fiduciary,
					with_business_status__Active,
					with_business_state__Foreign,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with_a_business_state()
			{
				_expected = () => "Name Alias";
				Test.Verify(
					with_defendant_type__Individual,
					with_an_alias,
					with_capacity__No_Personal_Liability,
					with_service_type__Secretary_of_State,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with_an_alias()
			{
				_expected = () => "Name Alias";
				Test.Verify(
					with_defendant_type__Individual,
					with_an_alias,
					with_capacity__No_Personal_Liability,
					with_service_type__Secretary_of_State,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with_personal_liability_and_personal_service()
			{
				_expected = () => "Name";
				Test.Verify(
					with_defendant_type__Individual,
					with_capacity__Personal_Liability,
					with_service_type__Personal_Service,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_defendant_information_is_not_null()
			{
				_expected = () => "Name, " + _defendantInformation;
				Test.Verify(
					with_service_type__Secretary_of_State,
					with_non_null_defendant_information,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_defendant_information_is_null()
			{
				_expected = () => "Name";
				Test.Verify(
					with_service_type__Secretary_of_State,
					with_null_defendant_information,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_the_service_type_is_Secretary_of_State_and_the_defendant_does_not_have_Personal_Liability()
			{
				_expected = () => "Name";
				Test.Verify(
					with_service_type__Secretary_of_State,
					with_capacity__Lienholder,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_the_service_type_is_Secretary_of_State_and_the_defendant_has_Personal_Liability()
			{
				_expected = () => "Name";
				Test.Verify(
					with_service_type__Secretary_of_State,
					with_capacity__Personal_Liability,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_the_service_type_is_not_Secretary_of_State_and_the_defendant_does_not_have_Personal_Liability()
			{
				_expected = () => "Name";
				Test.Verify(
					with_service_type__Personal_Service,
					with_capacity__Lienholder,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_the_service_type_is_not_Secretary_of_State_and_the_defendant_has_Personal_Liability()
			{
				_expected = () => "Name";
				Test.Verify(
					with_service_type__Personal_Service,
					with_capacity__Personal_Liability,
					when_asked_to_get_the_defendant_description,
					should_get_the_expected_description
					);
			}

			private void should_get_the_expected_description()
			{
				_description.ToString().ShouldBeEqualTo(_expected());
			}

			private void when_asked_to_get_the_defendant_description()
			{
				_description = Defendant.GetDescription();
			}

			private void with_an_alias()
			{
				_alias = Defendant.DefendantType.IsBusiness ? "DBA ABC & Co." : "Alias";
				Defendant.Alias = _alias;
			}

			private void with_business_state__Alaska()
			{
				_corpState = State.Alaska.Description;
				Defendant.BusinessState = State.Alaska;
			}

			private void with_business_state__Delaware()
			{
				_corpState = State.Delaware.Description;
				Defendant.BusinessState = State.Delaware;
			}

			private void with_business_state__Foreign()
			{
				_corpState = State.Foreign.Description;
				Defendant.BusinessState = State.Foreign;
			}

			private void with_business_state__Texas()
			{
				_corpState = State.Texas.Description;
				Defendant.BusinessState = State.Texas;
			}

			private void with_business_state__Unknown()
			{
				_corpState = State.Unknown.Description;
				Defendant.BusinessState = State.Unknown;
			}

			private void with_business_state__not_specified()
			{
				_corpState = null;
				Defendant.BusinessState = null;
			}

			private void with_business_status__Active()
			{
				Defendant.BusinessStatus = BusinessStatus.Active;
			}

			private void with_business_status__Inactive()
			{
				Defendant.BusinessStatus = BusinessStatus.InActive;
			}

			private void with_capacity__Lienholder()
			{
				Defendant.Capacity = Capacity.Lienholder;
			}

			private void with_capacity__No_Personal_Liability()
			{
				Defendant.Capacity = Capacity.NoPersonalLiability;
			}

			private void with_capacity__Personal_Liability()
			{
				Defendant.Capacity = Capacity.PersonalLiability;
			}

			private void with_defendant_type__Bank()
			{
				Defendant.DefendantType = SuitDefendantType.Bank;
			}

			private void with_defendant_type__Corporation()
			{
				_name = AbcCompany;
				Defendant.DefendantType = SuitDefendantType.Corporation;
				Defendant.Name = _name;
			}

			private void with_defendant_type__Federal_Government()
			{
				Defendant.DefendantType = SuitDefendantType.FederalGovernment;
			}

			private void with_defendant_type__Foreign_Corporate_Fiduciary()
			{
				_name = AbcCompany;
				Defendant.DefendantType = SuitDefendantType.ForeignCorporateFiduciary;
				Defendant.Name = _name;
			}

			private void with_defendant_type__Individual()
			{
				Defendant.DefendantType = SuitDefendantType.Individual;
			}

			private void with_defendant_type__State_of_Texas()
			{
				Defendant.DefendantType = SuitDefendantType.StateOfTexas;
			}

			// ReSharper disable once IdentifierTypo
			private void with_name__Danvers_Savings_Bank()
			{
				Defendant.Name = "Danvers Savings Bank";
			}

			private void with_non_null_defendant_information()
			{
				_defendantInformation = "successor in interest to 123 Corporation";
				Defendant.Information = _defendantInformation;
			}

			private void with_null_defendant_information()
			{
				Defendant.Information = null;
			}

			private void with_service_type__Personal_Service()
			{
				Defendant.ServiceType = ServiceType.PersonalService;
			}

			private void with_service_type__Secretary_of_State()
			{
				Defendant.ServiceType = ServiceType.SecretaryOfState;
			}

			private void without_an_alias()
			{
				Defendant.Alias = null;
			}
		}

		[TestFixture]
		public class When_asked_for_Defendant_Description_with_capacity : DefendantExtensionTestsBase
		{
			private string _alias;
			private string _corpState;
			private string _defendantInformation;
			private DefendantExtensions.DefendantDescription _description;
			private Func<string> _expected;
			private string _name;

			[Test][Retry(2)]
			public void Given_Federal_Government_with_a_business_state()
			{
				_expected = () => "The United States of America, through its agency and instrumentality, the Name (No Personal Liability)";
				Test.Verify(
					with_defendant_type__Federal_Government,
					with_capacity__No_Personal_Liability,
					with_service_type__Secretary_of_State,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_State_of_Texas_with_a_business_state()
			{
				_expected = () => "Name (No Personal Liability)";
				Test.Verify(
					with_defendant_type__State_of_Texas,
					with_capacity__No_Personal_Liability,
					with_service_type__Secretary_of_State,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Bank_in_a_different_state()
			{
				_expected = () => "Danvers Savings Bank, a " + _corpState + " " + SuitDefendantType.Bank.TemplateText + ", Lienholder (No Personal Liability)";
				Test.Verify(
					with_defendant_type__Bank,
					without_an_alias,
					with_name__Danvers_Savings_Bank,
					with_business_status__Active,
					with_capacity__Lienholder,
					with_service_type__Personal_Service,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Active()
			{
				_expected = () => _name + ", a " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Active_and_is_foreign()
			{
				_expected = () => _name + ", a foreign " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Foreign,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Active_in_consonant_state()
			{
				_expected = () => _name + ", a " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Active_in_unknown_location()
			{
				_expected = () => _name + ", a " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Unknown,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Active_in_vowel_state()
			{
				_expected = () => _name + ", an " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Alaska,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Inactive()
			{
				_expected = () => _name + ", an " + BusinessStatus.InActive.TemplateText + " Delaware " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Inactive,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Inactive_in_Texas()
			{
				_expected = () => _name + ", " + _defendantInformation + ", an " + BusinessStatus.InActive.TemplateText + " " + _corpState + " " + SuitDefendantType.Corporation.TemplateText + " " + Defendant.Capacity.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Inactive,
					with_business_state__Texas,
					with_capacity__Personal_Liability,
					with_non_null_defendant_information,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Inactive_in_consonant_state()
			{
				_expected = () => _name + ", an " + BusinessStatus.InActive.TemplateText + " " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Inactive,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Inactive_in_vowel_state()
			{
				_expected = () => _name + ", an " + BusinessStatus.InActive.TemplateText + " " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Inactive,
					with_business_state__Alaska,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_with_an_alias()
			{
				_expected = () => _name + " " + _alias + ", a " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_an_alias,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_with_an_alias_and_defendant_information_and_a_state()
			{
				_expected = () => _name + " " + _alias + ", " + _defendantInformation
					+ ", a " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_an_alias,
					with_non_null_defendant_information,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_with_an_alias_and_defendant_information_and_is_foreign()
			{
				_expected = () => _name + " " + _alias + ", " + _defendantInformation
					+ ", a foreign " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_an_alias,
					with_non_null_defendant_information,
					with_business_status__Active,
					with_business_state__Foreign,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_with_an_alias_and_defendant_information_and_unknown_location()
			{
				_expected = () => _name + " " + _alias + ", " + _defendantInformation
					+ ", a " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_an_alias,
					with_non_null_defendant_information,
					with_business_status__Active,
					with_business_state__Unknown,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_without_an_alias()
			{
				_expected = () => _name + ", a " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Foreign_Corporate_Fiduciary_that_is_Active_and_is_foreign()
			{
				_expected = () => _name + ", a " + SuitDefendantType.ForeignCorporateFiduciary.TemplateText;
				Test.Verify(
					with_defendant_type__Foreign_Corporate_Fiduciary,
					with_business_status__Active,
					with_business_state__Foreign,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with_a_business_state()
			{
				_expected = () => "Name Alias (No Personal Liability)";
				Test.Verify(
					with_defendant_type__Individual,
					with_an_alias,
					with_capacity__No_Personal_Liability,
					with_service_type__Secretary_of_State,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with_an_alias()
			{
				_expected = () => "Name Alias (No Personal Liability)";
				Test.Verify(
					with_defendant_type__Individual,
					with_an_alias,
					with_capacity__No_Personal_Liability,
					with_service_type__Secretary_of_State,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with_personal_liability_and_personal_service()
			{
				_expected = () => "Name (Personal Liability)";
				Test.Verify(
					with_defendant_type__Individual,
					with_capacity__Personal_Liability,
					with_service_type__Personal_Service,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_defendant_information_is_not_null()
			{
				_expected = () => "Name, " + _defendantInformation;
				Test.Verify(
					with_service_type__Secretary_of_State,
					with_non_null_defendant_information,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_defendant_information_is_null()
			{
				_expected = () => "Name";
				Test.Verify(
					with_service_type__Secretary_of_State,
					with_null_defendant_information,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_the_service_type_is_Secretary_of_State_and_the_defendant_does_not_have_Personal_Liability()
			{
				_expected = () => "Name, Lienholder (No Personal Liability)";
				Test.Verify(
					with_service_type__Secretary_of_State,
					with_capacity__Lienholder,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_the_service_type_is_Secretary_of_State_and_the_defendant_has_Personal_Liability()
			{
				_expected = () => "Name (Personal Liability)";
				Test.Verify(
					with_service_type__Secretary_of_State,
					with_capacity__Personal_Liability,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_the_service_type_is_not_Secretary_of_State_and_the_defendant_does_not_have_Personal_Liability()
			{
				_expected = () => "Name, Lienholder (No Personal Liability)";
				Test.Verify(
					with_service_type__Personal_Service,
					with_capacity__Lienholder,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_the_service_type_is_not_Secretary_of_State_and_the_defendant_has_Personal_Liability()
			{
				_expected = () => "Name (Personal Liability)";
				Test.Verify(
					with_service_type__Personal_Service,
					with_capacity__Personal_Liability,
					when_asked_to_get_the_defendant_description_with_capacity,
					should_get_the_expected_description
					);
			}

			private void should_get_the_expected_description()
			{
				_description.ToString().ShouldBeEqualTo(_expected());
			}

			private void when_asked_to_get_the_defendant_description_with_capacity()
			{
				_description = Defendant.GetDescriptionWithCapacity();
			}

			private void with_an_alias()
			{
				_alias = Defendant.DefendantType.IsBusiness ? "DBA ABC & Co." : "Alias";
				Defendant.Alias = _alias;
			}

			private void with_business_state__Alaska()
			{
				_corpState = State.Alaska.Description;
				Defendant.BusinessState = State.Alaska;
			}

			private void with_business_state__Delaware()
			{
				_corpState = State.Delaware.Description;
				Defendant.BusinessState = State.Delaware;
			}

			private void with_business_state__Foreign()
			{
				_corpState = State.Foreign.Description;
				Defendant.BusinessState = State.Foreign;
			}

			private void with_business_state__Texas()
			{
				_corpState = State.Texas.Description;
				Defendant.BusinessState = State.Texas;
			}

			private void with_business_state__Unknown()
			{
				_corpState = State.Unknown.Description;
				Defendant.BusinessState = State.Unknown;
			}

			private void with_business_status__Active()
			{
				Defendant.BusinessStatus = BusinessStatus.Active;
			}

			private void with_business_status__Inactive()
			{
				Defendant.BusinessStatus = BusinessStatus.InActive;
			}

			private void with_capacity__Lienholder()
			{
				Defendant.Capacity = Capacity.Lienholder;
			}

			private void with_capacity__No_Personal_Liability()
			{
				Defendant.Capacity = Capacity.NoPersonalLiability;
			}

			private void with_capacity__Personal_Liability()
			{
				Defendant.Capacity = Capacity.PersonalLiability;
			}

			private void with_defendant_type__Bank()
			{
				Defendant.DefendantType = SuitDefendantType.Bank;
			}

			private void with_defendant_type__Corporation()
			{
				_name = AbcCompany;
				Defendant.DefendantType = SuitDefendantType.Corporation;
				Defendant.Name = _name;
			}

			private void with_defendant_type__Federal_Government()
			{
				Defendant.DefendantType = SuitDefendantType.FederalGovernment;
			}

			private void with_defendant_type__Foreign_Corporate_Fiduciary()
			{
				_name = AbcCompany;
				Defendant.DefendantType = SuitDefendantType.ForeignCorporateFiduciary;
				Defendant.Name = _name;
			}

			private void with_defendant_type__Individual()
			{
				Defendant.DefendantType = SuitDefendantType.Individual;
			}

			private void with_defendant_type__State_of_Texas()
			{
				Defendant.DefendantType = SuitDefendantType.StateOfTexas;
			}

			// ReSharper disable once IdentifierTypo
			private void with_name__Danvers_Savings_Bank()
			{
				Defendant.Name = "Danvers Savings Bank";
			}

			private void with_non_null_defendant_information()
			{
				_defendantInformation = "successor in interest to 123 Corporation";
				Defendant.Information = _defendantInformation;
			}

			private void with_null_defendant_information()
			{
				Defendant.Information = null;
			}

			private void with_service_type__Personal_Service()
			{
				Defendant.ServiceType = ServiceType.PersonalService;
			}

			private void with_service_type__Secretary_of_State()
			{
				Defendant.ServiceType = ServiceType.SecretaryOfState;
			}

			private void without_an_alias()
			{
				Defendant.Alias = null;
			}
		}

		[TestFixture]
		public class When_asked_for_Defendant_Name : DefendantExtensionTestsBase
		{
			[Test][Retry(2)]
			public void Should_append_Defendant_name_with_BankingSuffix_if_the_defendant_is_a_bank()
			{
				Defendant.DefendantType = SuitDefendantType.Bank;
				Defendant.GetNameWithAffixes().ShouldBeEqualTo(string.Concat(Defendant.Name, SuitDefendantType.Bank.TemplateText));
			}

			[Test][Retry(2)]
			public void Should_append_Defendant_name_with_FederalPrefix_if_the_defendant_is_federal()
			{
				Defendant.DefendantType = SuitDefendantType.FederalGovernment;
				Defendant.GetNameWithAffixes().ShouldBeEqualTo(string.Concat(SuitDefendantType.FederalGovernment.TemplateTextPrefix, " ", Defendant.Name));
			}

			[Test][Retry(2)]
			public void Should_append_Defendant_name_with_StateOfTexasPrefix_if_the_defendant_is_State_Of_Texas()
			{
				Defendant.DefendantType = SuitDefendantType.StateOfTexas;
				Defendant.GetNameWithAffixes().ShouldBeEqualTo(string.Concat(SuitDefendantType.StateOfTexas.TemplateTextPrefix, " ", Defendant.Name).Trim());
			}

			[Test][Retry(2)]
			public void Should_return_the_name_as_is_if_the_defendant_is_neither_State_of_Texas_or_Federal()
			{
				Defendant.GetNameWithAffixes().ShouldBeEqualTo(Defendant.Name);
			}
		}

		[TestFixture]
		public class When_asked_for_Defendant_Name_with_Alias : DefendantExtensionTestsBase
		{
			[Test][Retry(2)]
			public void Should_append_Defendant_name_and_alias_with_BankingSuffix_if_the_defendant_is_a_bank()
			{
				Defendant.DefendantType = SuitDefendantType.Bank;
				Defendant.Alias = "Alias";
				Defendant.GetNameWithAlias().ShouldBeEqualTo(string.Concat(Defendant.Name, SuitDefendantType.Bank.TemplateText, " ", Defendant.Alias).TrimEnd());
			}

			[Test][Retry(2)]
			public void Should_append_Defendant_name_and_alias_with_FederalPrefix_if_the_defendant_is_federal()
			{
				Defendant.DefendantType = SuitDefendantType.FederalGovernment;
				Defendant.Alias = "Alias";
				Defendant.GetNameWithAlias().ShouldBeEqualTo(string.Concat(SuitDefendantType.FederalGovernment.TemplateTextPrefix, " ", Defendant.Name, " ", Defendant.Alias).TrimEnd());
			}

			[Test][Retry(2)]
			public void Should_append_Defendant_name_and_alias_with_StateOfTexasPrefix_if_the_defendant_is_federal()
			{
				Defendant.DefendantType = SuitDefendantType.StateOfTexas;
				Defendant.Alias = "Alias";
				Defendant.GetNameWithAlias().ShouldBeEqualTo(string.Concat(SuitDefendantType.StateOfTexas.TemplateTextPrefix, " ", Defendant.Name, " ", Defendant.Alias).Trim());
			}

			[Test][Retry(2)]
			public void Should_return_the_name_and_alias_as_is_if_the_defendant_is_neither_State_of_Texas_or_Federal()
			{
				Defendant.Alias = "Alias";
				Defendant.GetNameWithAlias().ShouldBeEqualTo((Defendant.Name + " " + Defendant.Alias).TrimEnd());
			}

			[Test][Retry(2)]
			public void Should_return_the_name_as_is_if_the_alias_is_null()
			{
				Defendant.Alias = null;
				Defendant.GetNameWithAlias().ShouldBeEqualTo(Defendant.Name);
			}
		}

		[TestFixture]
		public class When_asked_for_Defendant_Service_Description : DefendantExtensionTestsBase
		{
			private string _alias;
			private string _corpState;
			private string _defendantInformation;
			private DefendantExtensions.DefendantDescription _description;
			private Func<string> _expected;
			private string _name;

			[Test][Retry(2)]
			public void Given_Federal_Government_with_a_business_state()
			{
				_expected = () => "The United States of America, through its agency and instrumentality, the Name (No Personal Liability)";
				Test.Verify(
					with_defendant_type__Federal_Government,
					with_capacity__No_Personal_Liability,
					with_service_type__Secretary_of_State,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_Secretary_of_State_service()
			{
				_expected = () => AbcCompany + ", Lienholder (No Personal Liability), a Texas corporation";
				Test.Verify(
					with_defendant_type__Corporation,
					with_capacity__Lienholder,
					with_service_type__Secretary_of_State,
					with_business_status__Active,
					with_business_state__Texas,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_State_of_Texas_with_a_business_state()
			{
				_expected = () => "Name (No Personal Liability)";
				Test.Verify(
					with_defendant_type__State_of_Texas,
					with_capacity__No_Personal_Liability,
					with_service_type__Secretary_of_State,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Bank_in_a_different_state()
			{
				_expected = () => "Danvers Savings Bank, a " + _corpState + " " + SuitDefendantType.Bank.TemplateText + ", Lienholder (No Personal Liability)";
				Test.Verify(
					with_defendant_type__Bank,
					without_an_alias,
					with_name__Danvers_Savings_Bank,
					with_business_status__Active,
					with_capacity__Lienholder,
					with_service_type__Personal_Service,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Active()
			{
				_expected = () => _name + ", a " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Active_and_is_foreign()
			{
				_expected = () => _name + ", a foreign " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Foreign,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Active_in_consonant_state()
			{
				_expected = () => _name + ", a " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Active_in_unknown_location()
			{
				_expected = () => _name + ", a " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Unknown,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Active_in_vowel_state()
			{
				_expected = () => _name + ", an " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Alaska,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Inactive()
			{
				_expected = () => _name + ", an " + BusinessStatus.InActive.TemplateText + " Delaware " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Inactive,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Inactive_in_Texas()
			{
				_expected = () => _name
					+ ", " + _defendantInformation
					+ " " + Defendant.Capacity.TemplateText
					+ ", is an " + BusinessStatus.InActive.TemplateText + " " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Inactive,
					with_business_state__Texas,
					with_capacity__Personal_Liability,
					with_non_null_defendant_information,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Inactive_in_consonant_state()
			{
				_expected = () => _name + ", an " + BusinessStatus.InActive.TemplateText + " " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Inactive,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_that_is_Inactive_in_vowel_state()
			{
				_expected = () => _name + ", an " + BusinessStatus.InActive.TemplateText + " " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Inactive,
					with_business_state__Alaska,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_with_an_alias()
			{
				_expected = () => _name + " " + _alias + ", a " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_an_alias,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_with_an_alias_and_defendant_information_and_a_state()
			{
				_expected = () => _name + " " + _alias + ", " + _defendantInformation
					+ ", a " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_an_alias,
					with_non_null_defendant_information,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_with_an_alias_and_defendant_information_and_is_foreign()
			{
				_expected = () => _name + " " + _alias + ", " + _defendantInformation
					+ ", a foreign " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_an_alias,
					with_non_null_defendant_information,
					with_business_status__Active,
					with_business_state__Foreign,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_with_an_alias_and_defendant_information_and_unknown_location()
			{
				_expected = () => _name + " " + _alias + ", " + _defendantInformation
					+ ", a " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_an_alias,
					with_non_null_defendant_information,
					with_business_status__Active,
					with_business_state__Unknown,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Corporation_without_an_alias()
			{
				_expected = () => _name + ", a " + _corpState + " " + SuitDefendantType.Corporation.TemplateText;
				Test.Verify(
					with_defendant_type__Corporation,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Foreign_Corporate_Fiduciary_that_is_Active_and_is_foreign()
			{
				_expected = () => _name + ", a " + SuitDefendantType.ForeignCorporateFiduciary.TemplateText;
				Test.Verify(
					with_defendant_type__Foreign_Corporate_Fiduciary,
					with_business_status__Active,
					with_business_state__Foreign,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_a_Limited_Liability_Company_that_is_Active_in_NULL_location()
			{
				_expected = () => _name + ", a " + SuitDefendantType.LimitedLiabilityCompany.TemplateText;
				Test.Verify(
					with_defendant_type__Limited_Liability_Corporation,
					with_business_status__Active,
					with_business_state__NULL,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with_a_business_state()
			{
				_expected = () => "Name Alias (No Personal Liability)";
				Test.Verify(
					with_defendant_type__Individual,
					with_an_alias,
					with_capacity__No_Personal_Liability,
					with_service_type__Secretary_of_State,
					with_business_status__Active,
					with_business_state__Delaware,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with_an_alias()
			{
				_expected = () => "Name Alias (No Personal Liability)";
				Test.Verify(
					with_defendant_type__Individual,
					with_an_alias,
					with_capacity__No_Personal_Liability,
					with_service_type__Secretary_of_State,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_an_Individual_with_personal_liability_and_personal_service()
			{
				_expected = () => "Name (Personal Liability)";
				Test.Verify(
					with_defendant_type__Individual,
					with_capacity__Personal_Liability,
					with_service_type__Personal_Service,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_defendant_information_is_not_null()
			{
				_expected = () => "Name, " + _defendantInformation;
				Test.Verify(
					with_service_type__Secretary_of_State,
					with_non_null_defendant_information,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_defendant_information_is_null()
			{
				_expected = () => "Name";
				Test.Verify(
					with_service_type__Secretary_of_State,
					with_null_defendant_information,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_the_service_type_is_Secretary_of_State_and_the_defendant_does_not_have_Personal_Liability()
			{
				_expected = () => "Name, Lienholder (No Personal Liability)";
				Test.Verify(
					with_service_type__Secretary_of_State,
					with_capacity__Lienholder,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_the_service_type_is_Secretary_of_State_and_the_defendant_has_Personal_Liability()
			{
				_expected = () => "Name (Personal Liability)";
				Test.Verify(
					with_service_type__Secretary_of_State,
					with_capacity__Personal_Liability,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_the_service_type_is_not_Secretary_of_State_and_the_defendant_does_not_have_Personal_Liability()
			{
				_expected = () => "Name, Lienholder (No Personal Liability)";
				Test.Verify(
					with_service_type__Personal_Service,
					with_capacity__Lienholder,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			[Test][Retry(2)]
			public void Given_the_service_type_is_not_Secretary_of_State_and_the_defendant_has_Personal_Liability()
			{
				_expected = () => "Name (Personal Liability)";
				Test.Verify(
					with_service_type__Personal_Service,
					with_capacity__Personal_Liability,
					when_asked_to_get_the_defendant_service_description,
					should_get_the_expected_description
					);
			}

			private void should_get_the_expected_description()
			{
				_description.ToString().ShouldBeEqualTo(_expected());
			}

			private void when_asked_to_get_the_defendant_service_description()
			{
				_description = Defendant.GetServiceDescription();
			}

			private void with_an_alias()
			{
				_alias = Defendant.DefendantType.IsBusiness ? "DBA ABC & Co." : "Alias";
				Defendant.Alias = _alias;
			}

			private void with_business_state__Alaska()
			{
				_corpState = State.Alaska.Description;
				Defendant.BusinessState = State.Alaska;
			}

			private void with_business_state__Delaware()
			{
				_corpState = State.Delaware.Description;
				Defendant.BusinessState = State.Delaware;
			}

			private void with_business_state__Foreign()
			{
				_corpState = State.Foreign.Description;
				Defendant.BusinessState = State.Foreign;
			}

			private void with_business_state__NULL()
			{
				_corpState = State.Unknown.Description;
				Defendant.BusinessState = null;
			}

			private void with_business_state__Texas()
			{
				_corpState = State.Texas.Description;
				Defendant.BusinessState = State.Texas;
			}

			private void with_business_state__Unknown()
			{
				_corpState = State.Unknown.Description;
				Defendant.BusinessState = State.Unknown;
			}

			private void with_business_status__Active()
			{
				Defendant.BusinessStatus = BusinessStatus.Active;
			}

			private void with_business_status__Inactive()
			{
				Defendant.BusinessStatus = BusinessStatus.InActive;
			}

			private void with_capacity__Lienholder()
			{
				Defendant.Capacity = Capacity.Lienholder;
			}

			private void with_capacity__No_Personal_Liability()
			{
				Defendant.Capacity = Capacity.NoPersonalLiability;
			}

			private void with_capacity__Personal_Liability()
			{
				Defendant.Capacity = Capacity.PersonalLiability;
			}

			private void with_defendant_type__Bank()
			{
				Defendant.DefendantType = SuitDefendantType.Bank;
			}

			private void with_defendant_type__Corporation()
			{
				_name = AbcCompany;
				Defendant.DefendantType = SuitDefendantType.Corporation;
				Defendant.Name = _name;
			}

			private void with_defendant_type__Federal_Government()
			{
				Defendant.DefendantType = SuitDefendantType.FederalGovernment;
			}

			private void with_defendant_type__Foreign_Corporate_Fiduciary()
			{
				_name = AbcCompany;
				Defendant.DefendantType = SuitDefendantType.ForeignCorporateFiduciary;
				Defendant.Name = _name;
			}

			private void with_defendant_type__Individual()
			{
				Defendant.DefendantType = SuitDefendantType.Individual;
			}

			private void with_defendant_type__Limited_Liability_Corporation()
			{
				_name = AbcCompany;
				Defendant.DefendantType = SuitDefendantType.LimitedLiabilityCompany;
				Defendant.Name = _name;
			}

			private void with_defendant_type__State_of_Texas()
			{
				Defendant.DefendantType = SuitDefendantType.StateOfTexas;
			}

			// ReSharper disable once IdentifierTypo
			private void with_name__Danvers_Savings_Bank()
			{
				Defendant.Name = "Danvers Savings Bank";
			}

			private void with_non_null_defendant_information()
			{
				_defendantInformation = "successor in interest to 123 Corporation";
				Defendant.Information = _defendantInformation;
			}

			private void with_null_defendant_information()
			{
				Defendant.Information = null;
			}

			private void with_service_type__Personal_Service()
			{
				Defendant.ServiceType = ServiceType.PersonalService;
			}

			private void with_service_type__Secretary_of_State()
			{
				Defendant.ServiceType = ServiceType.SecretaryOfState;
			}

			private void without_an_alias()
			{
				Defendant.Alias = null;
			}
		}

		[TestFixture]
		public class When_asked_if_Certificate_of_Service_is_needed
		{
			private List<Defendant> _defendants;

			[SetUp]
			public void SetUp()
			{
				_defendants = new List<Defendant>
				              {
					              new Defendant
					              {
						              Id = 1
					              },
					              new Defendant
					              {
						              Id = 2
					              }
				              };
			}

			[Test][Retry(2)]
			public void Should_return_false_for_any_other_case()
			{
				_defendants.NeedsCertificateOfService().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_true_if_any_of_the_defendants_has_been_issued_a_citation_but_not_served()
			{
				_defendants[0].CitationHistory.Add(new Citation
				                                   {
					                                   CitationDate = Convert.ToDateTime("4/2/2010"),
					                                   Outcome = ServiceOutcomeType.NotServed
				                                   });
				_defendants.NeedsCertificateOfService().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_true_if_any_of_the_defendants_has_furnished_answers()
			{
				_defendants[0].Answers.Add(new Answer
				                           {
					                           AnswerType = AnswerType.GeneralDenial
				                           });

				_defendants.NeedsCertificateOfService().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_return_true_if_any_of_the_defendants_is_federal_government()
			{
				_defendants[0].DefendantType = SuitDefendantType.FederalGovernment;

				_defendants.NeedsCertificateOfService().ShouldBeTrue();
			}
		}

		[TestFixture]
		public class When_asked_if_any_of_the_defendants_has_been_served
		{
			private List<Defendant> _defendants;

			[SetUp]
			public void SetUp()
			{
				_defendants = new List<Defendant>
				              {
					              new Defendant
					              {
						              Id = 1
					              },
					              new Defendant
					              {
						              Id = 2
					              }
				              };
			}

			[Test][Retry(2)]
			public void Should_return_false_if_any_of_the_defendants_has_not_been_served()
			{
				_defendants.NeedsCertificateOfService().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_false_if_the_defendants_that_has_been_served_are_citation_by_posting_or_publication()
			{
				_defendants[0].ServiceType = ServiceType.CitationByPosting;
				_defendants[0].CitationHistory.Add(new Citation
				{
					Id = 1,
					Outcome = ServiceOutcomeType.Served,
					OutcomeDate = new DateTime(2021, 2,1),
					CitationDate = new DateTime(2021, 2, 1),
					ServiceType = ServiceType.CitationByPosting
				});

				_defendants.NeedsCertificateOfService().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_true_if_any_defendant_has_been_served()
			{
				_defendants[0].ServiceType = ServiceType.CertifiedMail;
				_defendants[0].CitationHistory.Add(new Citation
				{
					Id = 1,
					Outcome = ServiceOutcomeType.Served,
					OutcomeDate = new DateTime(2021, 2,1),
					CitationDate = new DateTime(2021, 2, 1),
					ServiceType = ServiceType.CertifiedMail
				});

				_defendants.NeedsCertificateOfService().ShouldBeTrue();
			}
		}

		[TestFixture]
		public class When_asked_to_Get_ServiceParty_with_ServicePartyType : DefendantExtensionTestsBase
		{
			private string _result;

			[Test][Retry(2)]
			public void Given_service_party_is_not_null_and_service_party_type_is_None()
			{
				Test.Verify(
					with_non_null_service_party,
					with_service_party_type__None,
					when_asked_for_the_service_party_description,
					should_return_the_service_party
					);
			}

			[Test][Retry(2)]
			public void Given_service_party_is_not_null_and_service_party_type_is_not_null()
			{
				Test.Verify(
					with_non_null_service_party,
					with_non_null_service_party_type,
					when_asked_for_the_service_party_description,
					should_return_the_service_party_comma_service_party_type
					);
			}

			[Test][Retry(2)]
			public void Given_service_party_is_not_null_and_service_party_type_is_null()
			{
				Test.Verify(
					with_non_null_service_party,
					with_null_service_party_type,
					when_asked_for_the_service_party_description,
					should_return_the_service_party
					);
			}

			[Test][Retry(2)]
			public void Given_service_party_is_null_and_service_party_type_is_None()
			{
				Test.Verify(
					with_null_service_party,
					with_service_party_type__None,
					when_asked_for_the_service_party_description,
					should_return_blank
					);
			}

			[Test][Retry(2)]
			public void Given_service_party_is_null_and_service_party_type_is_not_null()
			{
				Test.Verify(
					with_null_service_party,
					with_non_null_service_party_type,
					when_asked_for_the_service_party_description,
					should_return_the_service_party_type
					);
			}

			[Test][Retry(2)]
			public void Given_service_party_is_null_and_service_party_type_is_null()
			{
				Test.Verify(
					with_null_service_party,
					with_null_service_party_type,
					when_asked_for_the_service_party_description,
					should_return_blank
					);
			}

			private void should_return_blank()
			{
				_result.ShouldBeEqualTo("");
			}

			private void should_return_the_service_party()
			{
				_result.ShouldBeEqualTo(Defendant.ServiceParty);
			}

			private void should_return_the_service_party_comma_service_party_type()
			{
				_result.ShouldBeEqualTo(Defendant.ServiceParty + ", " + Defendant.ServicePartyType?.TemplateText);
			}

			private void should_return_the_service_party_type()
			{
				_result.ShouldBeEqualTo(Defendant.ServicePartyType?.TemplateText);
			}

			private void when_asked_for_the_service_party_description()
			{
				_result = Defendant.GetServicePartyDescription();
			}

			private void with_non_null_service_party()
			{
				Defendant.ServiceParty = "Test Party";
			}

			private void with_non_null_service_party_type()
			{
				Defendant.ServicePartyType = ServicePartyType.Attorney;
			}

			private void with_null_service_party()
			{
				Defendant.ServiceParty = null;
			}

			private void with_null_service_party_type()
			{
				Defendant.ServicePartyType = null;
			}

			private void with_service_party_type__None()
			{
				Defendant.ServicePartyType = ServicePartyType.None;
			}
		}

		[TestFixture]
		public class When_asked_to_check_for_a_Federal_Government_defendant_in_a_given_list_of_defendants
		{
			private List<Defendant> _defendants;

			[SetUp]
			public void SetUp()
			{
				_defendants = new List<Defendant>
				              {
					              new Defendant
					              {
						              DefendantType = SuitDefendantType.Bank
					              }
				              };
			}

			[Test][Retry(2)]
			public void Should_return_false_if_the_list_has_no_Federal_Government_defendant()
			{
				_defendants.HasFederalDefendant().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_true_if_the_list_has_at_least_one_Federal_Government_defendant()
			{
				_defendants.Add(new Defendant
				                {
					                DefendantType = SuitDefendantType.FederalGovernment
				                });
				_defendants.HasFederalDefendant().ShouldBeTrue();
			}
		}

		[TestFixture]
		public class When_asked_to_check_if_it_is_Out_of_State_Personal_Service : DefendantExtensionTestsBase
		{
			private bool _needsAffidavit;

			[Test][Retry(2)]
			public void Given_ServiceType_as_Personal_Service_and_Service_Address_with_Texas()
			{
				Test.Static()
					.When(Asked_to_check_if_an_affidavit_is_needed)
					.With(ServiceType_as_Personal_Service)
					.With(Service_Address_with_Texas)
					.Should(Return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_ServiceType_as_Personal_Service_and_Service_Address_with_any_state_other_than_Texas()
			{
				Test.Static()
					.When(Asked_to_check_if_an_affidavit_is_needed)
					.With(ServiceType_as_Personal_Service)
					.With(Service_Address_with_any_state_other_than_Texas)
					.Should(Return_true)
					.Verify();
			}

			private void Asked_to_check_if_an_affidavit_is_needed()
			{
				_needsAffidavit = Defendant.NeedsAffidavit();
			}

			private void Return_false()
			{
				_needsAffidavit.ShouldBeFalse();
			}

			private void Return_true()
			{
				_needsAffidavit.ShouldBeTrue();
			}

			private void ServiceType_as_Personal_Service()
			{
				Defendant.ServiceType = ServiceType.PersonalService;
			}

			private void Service_Address_with_Texas()
			{
// ReSharper disable once PossibleNullReferenceException
				Defendant.ServiceAddress.State = State.Texas;
			}

			private void Service_Address_with_any_state_other_than_Texas()
			{
// ReSharper disable once PossibleNullReferenceException
				Defendant.ServiceAddress.State = State.Oklahoma;
			}
		}

		[TestFixture]
		public class When_asked_to_check_if_it_needs_an_affidavit : DefendantExtensionTestsBase
		{
			private bool _needsAffidavit;

			[Test][Retry(2)]
			public void Given_ServiceType_as_Personal_Service_and_Service_Address_with_Texas()
			{
				Test.Static()
					.When(Asked_to_check_if_an_affidavit_is_needed)
					.With(ServiceType_as_Personal_Service)
					.With(Service_Address_with_Texas)
					.Should(Return_false)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_ServiceType_as_Personal_Service_and_Service_Address_with_any_state_other_than_Texas()
			{
				Test.Static()
					.When(Asked_to_check_if_an_affidavit_is_needed)
					.With(ServiceType_as_Personal_Service)
					.With(Service_Address_with_any_state_other_than_Texas)
					.Should(Return_true)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_ServiceType_as_Private_Process_Server()
			{
				Test.Static()
					.When(Asked_to_check_if_an_affidavit_is_needed)
					.With(ServiceType_as_Private_Process_Server)
					.Should(Return_true)
					.Verify();
			}

			private void Asked_to_check_if_an_affidavit_is_needed()
			{
				_needsAffidavit = Defendant.NeedsAffidavit();
			}

			private void Return_false()
			{
				_needsAffidavit.ShouldBeFalse();
			}

			private void Return_true()
			{
				_needsAffidavit.ShouldBeTrue();
			}

			private void ServiceType_as_Personal_Service()
			{
				Defendant.ServiceType = ServiceType.PersonalService;
			}

			private void ServiceType_as_Private_Process_Server()
			{
				Defendant.ServiceType = ServiceType.PrivateProcessServer;
			}

			private void Service_Address_with_Texas()
			{
// ReSharper disable once PossibleNullReferenceException
				Defendant.ServiceAddress.State = State.Texas;
			}

			private void Service_Address_with_any_state_other_than_Texas()
			{
// ReSharper disable once PossibleNullReferenceException
				Defendant.ServiceAddress.State = State.Oklahoma;
			}
		}

		[TestFixture]
		public class When_asked_to_check_if_there_are_any_defendants_with_answers
		{
			private List<Defendant> _defendants;

			[Test][Retry(2)]
			public void Should_return_false_if_there_are_no_answers()
			{
				_defendants = new List<Defendant>
				              {
					              new Defendant(),
					              new Defendant()
				              };

				_defendants.HasAnswers().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_true_if_there_is_at_least_one_answer()
			{
				var answers = new List<Answer>
				              {
					              new Answer
					              {
						              AnswerType = AnswerType.GeneralDenial,
						              Attorney = new NonMvbaAttorney
						                         {
							                         Name = "A1",
							                         Address = new Address
							                                   {
								                                   Street = "123 Main Street",
								                                   City = "Georgetown",
								                                   State = State.Texas,
								                                   ZipCode = "78664",
								                                   ZipPlus = "1234"
							                                   }
						                         }
					              }
				              };
				var defendant = new Defendant();
				answers.ForEach(defendant.Answers.Add);
				_defendants = new List<Defendant>
				              {
					              defendant
				              };

				_defendants.HasAnswers().ShouldBeTrue();
			}
		}

		[TestFixture]
		public class When_asked_to_check_if_there_are_any_defendants_with_non_disclaimer_answers
		{
			private List<Defendant> _defendants;

			[Test][Retry(2)]
			public void Should_return_false_if_there_are_no_answers()
			{
				_defendants = new List<Defendant>
				              {
					              new Defendant(),
					              new Defendant()
				              };

				_defendants.HasNonDisclaimerAnswers().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_false_if_there_is_only_disclaimer_answer()
			{
				var answers = new List<Answer>
				              {
					              new Answer
					              {
						              AnswerType = AnswerType.Disclaimer,
						              Attorney = new NonMvbaAttorney
						                         {
							                         Name = "A1",
							                         Address = new Address
							                                   {
								                                   Street = "123 Main Street",
								                                   City = "Georgetown",
								                                   State = State.Texas,
								                                   ZipCode = "78664",
								                                   ZipPlus = "1234"
							                                   }
						                         }
					              }
				              };
				var defendant = new Defendant();
				answers.ForEach(defendant.Answers.Add);
				_defendants = new List<Defendant>
				              {
					              defendant
				              };

				_defendants.HasNonDisclaimerAnswers().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_true_if_there_is_at_least_one_answer()
			{
				var answers = new List<Answer>
				              {
					              new Answer
					              {
						              AnswerType = AnswerType.GeneralDenial,
						              Attorney = new NonMvbaAttorney
						                         {
							                         Name = "A1",
							                         Address = new Address
							                                   {
								                                   Street = "123 Main Street",
								                                   City = "Georgetown",
								                                   State = State.Texas,
								                                   ZipCode = "78664",
								                                   ZipPlus = "1234"
							                                   }
						                         }
					              }
				              };
				var defendant = new Defendant();
				answers.ForEach(defendant.Answers.Add);
				_defendants = new List<Defendant>
				              {
					              defendant
				              };

				_defendants.HasNonDisclaimerAnswers().ShouldBeTrue();
			}
		}

		[TestFixture]
		public class When_asked_to_format_answers
		{
			private string _answer;
			private Case _case;
			private string _expectedAnswer;

			[SetUp]
			public void SetUp()
			{
				_case = new Case
				        {
					        Id = 3
				        };
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_an_answer_by_attorney()
			{
				Test.Static()
					.When(Asked_to_format_answers)
					.With(Defendant_with_an_answer_by_attorney)
					.Should(Format_the_answer)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_disclaimer_defendant_with_an_answer()
			{
				Test.Static()
					.When(Asked_to_format_answers)
					.With(Disclaimer_defendant_with_an_answer)
					.Should(Format_the_answer)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_pro_se_defendant_with_an_answer()
			{
				Test.Static()
					.When(Asked_to_format_answers)
					.With(Pro_se_defendant_with_an_answer)
					.Should(Format_the_answer)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_pro_se_defendant_with_an_answer_that_has_a_mailing_address()
			{
				Test.Static()
					.When(Asked_to_format_answers)
					.With(Pro_se_defendant_with_an_answer_that_has_a_mailing_address)
					.Should(Format_the_answer)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_waiver_of_service_defendant_with_an_answer_that_has_an_attorney()
			{
				Test.Static()
					.When(Asked_to_format_answers)
					.With(Waiver_of_service_defendant_with_an_answer_that_has_an_attorney)
					.Should(Format_the_answer)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_waiver_of_service_defendant_with_an_answer_that_has_no_attorney()
			{
				Test.Static()
					.When(Asked_to_format_answers)
					.With(Waiver_of_service_defendant_with_an_answer_that_has_no_attorney)
					.Should(Format_the_answer)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_multiple_defendants_with_answers()
			{
				Test.Static()
					.When(Asked_to_format_answers)
					.With(Multiple_defendants_with_answers)
					.Should(Format_the_answer)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_two_defendants_with_answers()
			{
				Test.Static()
					.When(Asked_to_format_answers)
					.With(Two_defendants_with_answers)
					.Should(Format_the_answer)
					.Verify();
			}

			private void AddDisclaimerDefendant()
			{
				var defendant = GetDefendantSamDoe();
				defendant.Answers.Add(new Answer
				                      {
					                      Id = 4,
					                      AnswerType = AnswerType.Disclaimer,
					                      AnswerDate = new DateTime(2010, 1, 6)
				                      });

				_case.Defendants.Add(defendant);
			}

			private void AddJohnDoeDefendantWithAttorney()
			{
				var defendant = GetDefendantJohnDoe();
				defendant.Answers.Add(new Answer
				                      {
					                      Id = 7,
					                      AnswerDate = new DateTime(2010, 1, 8),
					                      AnswerType = AnswerType.GeneralDenial,
					                      Attorney = GetAttorneyJohnnyDepp()
				                      });

				_case.Defendants.Add(defendant);
			}

			private void AddProSeDefendant()
			{
				var defendant = GetDefendantSamDoe();
				defendant.Answers.Add(new Answer
				                      {
					                      Id = 3,
					                      AnswerType = AnswerType.Prose,
					                      AnswerDate = new DateTime(2010, 1, 8)
				                      });

				_case.Defendants.Add(defendant);
			}

			private void AddProSeDefendantWithMailingAddress()
			{
				var defendant = GetDefendantSamDoe();
				defendant.MailingAddress = new AddressWithCountry
				                           {
					                           Street = "1st Street",
					                           City = "Austin",
					                           State = State.Texas,
					                           CountryType = Country.UnitedStates,
					                           ZipCode = "78701"
				                           };
				defendant.Answers.Add(new Answer
				                      {
					                      Id = 1,
					                      AnswerType = AnswerType.Prose,
					                      AnswerDate = new DateTime(2010, 1, 8)
				                      });

				_case.Defendants.Add(defendant);
			}

			private void AddWaiverOfServiceDefendantWithAttorney()
			{
				var defendant = GetDefendantJohnDoe();
				defendant.Answers.Add(new Answer
				                      {
					                      AnswerType = AnswerType.WaiverOfService,
					                      Attorney = GetAttorneyJohnnyDepp()
				                      });
				_case.Defendants.Add(defendant);
			}

			private void AddWaiverOfServiceDefendantWithoutAttorney()
			{
				var defendant = GetDefendantSamDoe();
				defendant.Answers.Add(new Answer
				                      {
					                      AnswerType = AnswerType.WaiverOfService
				                      });

				_case.Defendants.Add(defendant);
			}

			private void Asked_to_format_answers()
			{
				_answer = _case.Defendants.FormatAnswers();
			}

			private void Defendant_with_an_answer_by_attorney()
			{
				AddJohnDoeDefendantWithAttorney();

				_expectedAnswer = "Johnny Depp, "+ GetAttorneyJohnnyDepp().AttorneysForText + " John Doe, Beverly Hills, Los Angeles, California 90210";
			}

			private void Disclaimer_defendant_with_an_answer()
			{
				AddDisclaimerDefendant();

				_expectedAnswer = "";
			}

			private void Format_the_answer()
			{
				_answer.ShouldBeEqualTo(_expectedAnswer);
			}

			private static NonMvbaAttorney GetAttorneyJohnnyDepp()
			{
				return new NonMvbaAttorney
				       {
					       Name = "Johnny Depp",
					       BarNumber = "B1234",
					       Address = new Address
					                 {
						                 Street = "Beverly Hills",
						                 City = "Los Angeles",
						                 State = State.California,
						                 ZipCode = "90210"
					                 }
				       };
			}

			private static Defendant GetDefendantJohnDoe()
			{
				return new Defendant
				       {
					       Id = 2,
					       Name = "John Doe",
					       ServiceAddress = new AddressWithCountryAndCounty
					                        {
						                        Street = "700 Jeffrey way",
						                        City = "Round Rock",
						                        State = State.Texas,
						                        CountryType = Country.UnitedStates,
						                        ZipCode = "78665"
					                        }
				       };
			}

			private static Defendant GetDefendantSamDoe()
			{
				return new Defendant
				       {
					       Id = 1,
					       Name = "Sam Doe",
					       ServiceAddress = new AddressWithCountryAndCounty
					                        {
						                        Street = "700 Jeffrey way",
						                        City = "Round Rock",
						                        State = State.Texas,
						                        CountryType = Country.UnitedStates,
						                        ZipCode = "78665"
					                        }
				       };
			}

			private void Multiple_defendants_with_answers()
			{
				AddProSeDefendant();
				AddJohnDoeDefendantWithAttorney();

				_case.Defendants.Single(x => x.Name == "Sam Doe").Answers.Add(new Answer
				                                                              {
					                                                              Id = 9,
					                                                              AnswerDate = new DateTime(2010, 1, 10),
					                                                              AnswerType = AnswerType.GeneralDenial,
					                                                              Attorney = GetAttorneyJohnnyDepp()
				                                                              });

				_expectedAnswer = "Johnny Depp, " + GetAttorneyJohnnyDepp().AttorneysForText + " Sam Doe and John Doe, Beverly Hills, Los Angeles, California 90210";
			}

			private void Pro_se_defendant_with_an_answer()
			{
				AddProSeDefendant();

				_expectedAnswer = "Sam Doe, 700 Jeffrey way, Round Rock, Texas 78665";
			}

			private void Pro_se_defendant_with_an_answer_that_has_a_mailing_address()
			{
				AddProSeDefendantWithMailingAddress();

				_expectedAnswer = "Sam Doe, 1st Street, Austin, Texas 78701";
			}

			private void Two_defendants_with_answers()
			{
				AddProSeDefendant();
				AddJohnDoeDefendantWithAttorney();

				_expectedAnswer = "Sam Doe, 700 Jeffrey way, Round Rock, Texas 78665; and Johnny Depp, " + GetAttorneyJohnnyDepp().AttorneysForText + " John Doe, Beverly Hills, Los Angeles, California 90210";
			}

			private void Waiver_of_service_defendant_with_an_answer_that_has_an_attorney()
			{
				AddWaiverOfServiceDefendantWithAttorney();

				_expectedAnswer = "Johnny Depp, " + GetAttorneyJohnnyDepp().AttorneysForText + " John Doe, Beverly Hills, Los Angeles, California 90210";
			}

			private void Waiver_of_service_defendant_with_an_answer_that_has_no_attorney()
			{
				AddWaiverOfServiceDefendantWithoutAttorney();

				_expectedAnswer = "Sam Doe, 700 Jeffrey way, Round Rock, Texas 78665";
			}
		}

		[TestFixture]
		public class When_asked_to_get_Executing_Officer : DefendantExtensionTestsBase
		{
            [CanBeNull]
			private DocumentType _documentType;
			private string _serviceOfficer;

			[Test][Retry(2)]
			public void Given_ServiceType_as_Certified_Mail__should_return_Sheriff__Constable__District_Clerk()
			{
				Test.Static()
					.When(Asked_to_get_Executing_Officer)
					.With(ServiceType_as_Certified_Mail)
					.Should(Return_Sheriff_Constable_DistrictClerk_as_Executing_Officer)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_ServiceType_as_Personal_Service_and_Service_Address_with_any_state_other_than_Texas__should_return_Sheriff__Constable()
			{
				Test.Static()
					.When(Asked_to_get_Executing_Officer)
					.With(ServiceType_as_Personal_Service)
					.With(Service_Address_with_any_state_other_than_Texas)
					.Should(Return_Sheriff_Constable_as_Executing_Officer)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_ServiceType_as_Secretary_of_State__should_return_Constable()
			{
				Test.Static()
					.When(Asked_to_get_Executing_Officer)
					.With(ServiceType_as_Secretary_of_State)
					.Should(Return_Constable_as_Executing_Officer)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_inputs_not_covered_by_other_tests__should_return_the_service_officer_of_the_county()
			{
				Test.Static()
					.When(Asked_to_get_Executing_Officer)
					.With(ServiceType_as_Private_Process_Server)
					.Should(Return_Service_Officer_on_the_County)
					.Verify();
			}

			private void Asked_to_get_Executing_Officer()
			{
				if (_documentType is null)
				{
					_documentType = DocumentType.None;
				}
				_serviceOfficer = Defendant.GetExecutingOfficer(County);
			}

			private void Return_Constable_as_Executing_Officer()
			{
				_serviceOfficer.ShouldBeEqualTo(ServiceOfficer.Constable.Description);
			}

			private void Return_Service_Officer_on_the_County()
			{
                // ReSharper disable once PossibleNullReferenceException
                _serviceOfficer.ShouldBeEqualTo(County.ServiceOfficer.Description);
			}

			private void Return_Sheriff_Constable_DistrictClerk_as_Executing_Officer()
			{
				_serviceOfficer.ShouldBeEqualTo($"{ServiceOfficer.Sheriff.Description}/{ServiceOfficer.Constable.Description}/{ServiceOfficer.DistrictClerk.Description}");
			}

			private void Return_Sheriff_Constable_as_Executing_Officer()
			{
				_serviceOfficer.ShouldBeEqualTo($"{ServiceOfficer.Sheriff.Description}/{ServiceOfficer.Constable.Description}");
			}

			private void ServiceType_as_Certified_Mail()
			{
				Defendant.ServiceType = ServiceType.CertifiedMail;
			}

			private void ServiceType_as_Personal_Service()
			{
				Defendant.ServiceType = ServiceType.PersonalService;
			}

			private void ServiceType_as_Private_Process_Server()
			{
				Defendant.ServiceType = ServiceType.PrivateProcessServer;
			}

			private void ServiceType_as_Secretary_of_State()
			{
				Defendant.ServiceType = ServiceType.SecretaryOfState;
			}

			private void Service_Address_with_any_state_other_than_Texas()
			{
// ReSharper disable once PossibleNullReferenceException
				Defendant.ServiceAddress.State = State.Oklahoma;
			}
		}

		[TestFixture]
		public class When_asked_to_get_defendant_capacity : DefendantExtensionTestsBase
		{
			private bool _demandLetterType;

			[Test][Retry(2)]
			public void Given_a_defendant_with_judgment_lienholder_capacity()
			{
				Test.Static()
					.When(Asked_to_get_lienholder_demand_letter_type)
					.With(A_judgment_lienholder_defendant)
					.Should(Return_true)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_judgment_lienholder_capacity_and_government_defendant_type()
			{
				Test.Static()
					.When(Asked_to_get_government_lienholder_demand_letter_type)
					.With(A_judgment_lienholder_defendant)
					.With(A_government_defendant)
					.Should(Return_true)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_lienholder_capacity()
			{
				Test.Static()
					.When(Asked_to_get_lienholder_demand_letter_type)
					.With(A_lienholder_defendant)
					.Should(Return_true)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_lienholder_capacity_and_government_defendant_type()
			{
				Test.Static()
					.When(Asked_to_get_government_lienholder_demand_letter_type)
					.With(A_lienholder_defendant)
					.With(A_government_defendant)
					.Should(Return_true)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_no_personal_liability_capacity()
			{
				Test.Static()
					.When(Asked_to_get_no_personal_liability_demand_letter_type)
					.With(A_no_personal_liability_defendant)
					.Should(Return_true)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_personal_liability_capacity()
			{
				Test.Static()
					.When(Asked_to_get_personal_liability_demand_letter_type)
					.With(A_personal_liability_defendant)
					.Should(Return_true)
					.Verify();
			}

			private void A_government_defendant()
			{
				Defendant.DefendantType = SuitDefendantType.FederalGovernment;
			}

			private void A_judgment_lienholder_defendant()
			{
				Defendant.Capacity = Capacity.JudgmentLienholder;
			}

			private void A_lienholder_defendant()
			{
				Defendant.Capacity = Capacity.Lienholder;
			}

			private void A_no_personal_liability_defendant()
			{
				Defendant.Capacity = Capacity.NoPersonalLiability;
			}

			private void A_personal_liability_defendant()
			{
				Defendant.Capacity = Capacity.PersonalLiability;
			}

			private void Asked_to_get_government_lienholder_demand_letter_type()
			{
				_demandLetterType = Defendant.IsGovernmentLienHolder();
			}

			private void Asked_to_get_lienholder_demand_letter_type()
			{
				_demandLetterType = Defendant.IsLienHolder();
			}

			private void Asked_to_get_no_personal_liability_demand_letter_type()
			{
				_demandLetterType = Defendant.HasNoPersonalLiability();
			}

			private void Asked_to_get_personal_liability_demand_letter_type()
			{
				_demandLetterType = Defendant.HasPersonalLiability();
			}

			private void Return_true()
			{
				_demandLetterType.ShouldBeTrue();
			}
		}

		[TestFixture]
		public class When_asked_to_get_demand_letter_type : DefendantExtensionTestsBase
		{
			private string _demandLetterType;
			private string _expectedDemandLetterType;

			[Test][Retry(2)]
			public void Given_a_defendant_with_government_lienholder_capacity()
			{
				Test.Static()
					.When(Asked_to_get_demand_letter_type)
					.With(A_government_lienholder_defendant)
					.Should(Return_appropriate_demand_letter_type)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_lienholder_capacity()
			{
				Test.Static()
					.When(Asked_to_get_demand_letter_type)
					.With(A_lienholder_defendant)
					.Should(Return_appropriate_demand_letter_type)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_no_personal_liability_capacity()
			{
				Test.Static()
					.When(Asked_to_get_demand_letter_type)
					.With(A_no_personal_liability_defendant)
					.Should(Return_appropriate_demand_letter_type)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_null_capacity()
			{
				Test.Static()
					.When(Asked_to_get_demand_letter_type)
					.With(A_no_capacity_defendant)
					.Should(Return_appropriate_demand_letter_type)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_personal_liability_capacity()
			{
				Test.Static()
					.When(Asked_to_get_demand_letter_type)
					.With(A_personal_liability_defendant)
					.Should(Return_appropriate_demand_letter_type)
					.Verify();
			}

			private void A_government_lienholder_defendant()
			{
				Defendant.Capacity = Capacity.JudgmentLienholder;
				Defendant.DefendantType = SuitDefendantType.FederalGovernment;
				_expectedDemandLetterType = "Government Lienholder";
			}

			private void A_lienholder_defendant()
			{
				Defendant.Capacity = Capacity.Lienholder;
				_expectedDemandLetterType = Capacity.Lienholder.Description;
			}

			private void A_no_capacity_defendant()
			{
				Defendant.Capacity = null;
				_expectedDemandLetterType = "";
			}

			private void A_no_personal_liability_defendant()
			{
				Defendant.Capacity = Capacity.NoPersonalLiability;
				_expectedDemandLetterType = Capacity.NoPersonalLiability.Description;
			}

			private void A_personal_liability_defendant()
			{
				Defendant.Capacity = Capacity.PersonalLiability;
				_expectedDemandLetterType = Capacity.PersonalLiability.Description;
			}

			private void Asked_to_get_demand_letter_type()
			{
				_demandLetterType = Defendant.GetDemandLetterType();
			}

			private void Return_appropriate_demand_letter_type()
			{
				_demandLetterType.ShouldBeEqualTo(_expectedDemandLetterType);
			}
		}

		[TestFixture]
		public class When_asked_to_get_mailing_address
		{
			private AddressWithCountry _address;
			private Defendant _defendant;

			[Test][Retry(2)]
			public void Given_a_defendant_with_mailing_address()
			{
				Test.Static()
					.When(Asked_to_get_mailing_address)
					.With(Defendant_with_mailing_address)
					.Should(Return_mailing_address)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_no_mailing_address()
			{
				Test.Static()
					.When(Asked_to_get_mailing_address)
					.With(Defendant_with_no_mailing_address)
					.Should(Return_service_address)
					.Verify();
			}

			private void Asked_to_get_mailing_address()
			{
				_address = _defendant.GetMailingAddress();
			}

			private void Defendant_with_mailing_address()
			{
				_defendant = new Defendant
				             {
					             MailingAddress = new AddressWithCountry
					                              {
						                              Street = "700 Jeffrey Way",
						                              CountryType = Country.UnitedStates
					                              }
				             };
			}

			private void Defendant_with_no_mailing_address()
			{
				_defendant = new Defendant
				             {
					             ServiceAddress = new AddressWithCountryAndCounty
					                              {
						                              Street = "700 Jeffrey Way",
						                              CountryType = Country.UnitedStates
					                              }
				             };
			}

			private void Return_mailing_address()
			{
				_address.ShouldBeEqualTo(_defendant.MailingAddress);
			}

			private void Return_service_address()
			{
				_address.ShouldBeEqualTo(_defendant.ServiceAddress.MapTo<AddressWithCountryAndCounty>());
			}
		}

		[TestFixture]
		public class When_asked_to_get_serviceType
		{
			private Defendant _defendant;
			private ServiceType _serviceType;

			[Test][Retry(2)]
			public void Given_a_defendant_with_at_least_one_citation()
			{
				Test.Static()
					.When(Asked_to_get_service_type)
					.With(Defendant_with_at_least_one_citation)
					.Should(Return_last_service_type)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_no_citations()
			{
				Test.Static()
					.When(Asked_to_get_service_type)
					.With(Defendant_with_no_citations)
					.Should(Return_null)
					.Verify();
			}

			private void Asked_to_get_service_type()
			{
				_serviceType = _defendant.GetServiceType();
			}

			private void Defendant_with_at_least_one_citation()
			{
				_defendant = new Defendant();
				_defendant.CitationHistory.Add(new Citation
				                               {
					                               CitationDate = new DateTime(2010, 2, 1),
					                               ServiceType = ServiceType.PersonalService
				                               });

				_defendant.CitationHistory.Add(new Citation
				                               {
					                               CitationDate = new DateTime(2010, 6, 1),
					                               ServiceType = ServiceType.CitationByPosting
				                               });
			}

			private void Defendant_with_no_citations()
			{
				_defendant = new Defendant();
			}

			private void Return_last_service_type()
			{
				_serviceType.ShouldBeEqualTo(_defendant.CitationHistory.Last().ServiceType);
			}

			private void Return_null()
			{
				_serviceType.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_to_get_the_AddressState : DefendantExtensionTestsBase
		{
			[Test][Retry(2)]
			public void Should_return_Texas_if_the_service_type_is_certified_mail()
			{
				Defendant.ServiceAddress = new AddressWithCountryAndCounty
				                           {
					                           State = State.Florida
				                           };
				Defendant.ServiceType = ServiceType.CertifiedMail;
				var result = Defendant.GetAddressState();
				result.ShouldBeEqualTo(SystemDefaults.DefaultStateName);
			}

			[Test][Retry(2)]
			public void Should_return_Texas_if_the_service_type_is_secretary_of_state()
			{
				Defendant.ServiceAddress = new AddressWithCountryAndCounty
				                           {
					                           State = State.Florida
				                           };
				Defendant.ServiceType = ServiceType.SecretaryOfState;
				var result = Defendant.GetAddressState();
				result.ShouldBeEqualTo(SystemDefaults.DefaultStateName);
			}

			[Test][Retry(2)]
			public void Should_return_the_county_where_the_suit_was_filed_given_ServiceType_is_CertifiedMail()
			{
				Defendant.ServiceType = ServiceType.CertifiedMail;
				var result = Defendant.GetExecutionCounty(Case);
                // ReSharper disable once PossibleNullReferenceException
                result.ShouldBeEqualTo(Case.FilingCounty.Name);
			}

			[Test][Retry(2)]
			public void Should_return_the_default_county_given_ServiceType_is_SecretaryOfState()
			{
				Defendant.ServiceType = ServiceType.SecretaryOfState;
				var result = Defendant.GetExecutionCounty(Case);
				result.ShouldBeEqualTo(DefendantExtensions.SecretaryOfStateExecutionCounty);
			}

			[Test][Retry(2)]
			public void Should_return_the_defendants_address_given_any_other_ServiceType_and_county_is_not_null()
			{
				Defendant.ServiceType = ServiceType.Rule106;
				var result = Defendant.GetExecutionCounty(Case);
// ReSharper disable once PossibleNullReferenceException
				result.ShouldBeEqualTo(Defendant.ServiceAddress.County);
			}

			[Test][Retry(2)]
			public void Should_return_the_state_on_Service_Address_if_the_service_type_is_not_secretary_of_state()
			{
				Defendant.ServiceAddress = new AddressWithCountryAndCounty
				                           {
					                           State = State.Florida,
					                           CountryType = Country.UnitedStates
				                           };
				Defendant.ServiceType = ServiceType.Rule106;
				var result = Defendant.GetAddressState();
				result.ShouldBeEqualTo(State.Florida.Description);
			}
		}

		[TestFixture]
		public class When_asked_to_get_the_ExecutionCounty : DefendantExtensionTestsBase
		{
			[Test][Retry(2)]
			public void Should_return_an_empty_string_given_any_other_ServiceType_and_defendants_address_county_is_null()
			{
				Defendant.ServiceAddress = new AddressWithCountryAndCounty
				                           {
					                           County = null,
					                           CountryType = Country.UnitedStates
				                           };
				Defendant.ServiceType = ServiceType.Rule106;
				var result = Defendant.GetExecutionCounty(Case);
				result.ShouldBeEqualTo("");
			}

			[Test][Retry(2)]
			public void Should_return_the_county_where_the_suit_was_filed_given_ServiceType_is_CertifiedMail()
			{
				Defendant.ServiceType = ServiceType.CertifiedMail;
				var result = Defendant.GetExecutionCounty(Case);
                // ReSharper disable once PossibleNullReferenceException
                result.ShouldBeEqualTo(Case.FilingCounty.Name);
			}

			[Test][Retry(2)]
			public void Should_return_the_default_county_given_ServiceType_is_SecretaryOfState()
			{
				Defendant.ServiceType = ServiceType.SecretaryOfState;
				var result = Defendant.GetExecutionCounty(Case);
				result.ShouldBeEqualTo(DefendantExtensions.SecretaryOfStateExecutionCounty);
			}

			[Test][Retry(2)]
			public void Should_return_the_defendants_address_given_any_other_ServiceType_and_county_is_not_null()
			{
				Defendant.ServiceType = ServiceType.Rule106;
				var result = Defendant.GetExecutionCounty(Case);
// ReSharper disable once PossibleNullReferenceException
				result.ShouldBeEqualTo(Defendant.ServiceAddress.County);
			}
		}

		[TestFixture]
		public class When_asked_to_get_the_defendant_description_without_the_business_description : DefendantExtensionTestsBase
		{
			[Test][Retry(2)]
			public void Given_the_defendant_has_an_alias_and_alias_is_requested__should_include_the_alias()
			{
				Defendant.Alias = "AKA Bob Lee";
				var result = Defendant.GetDescriptionNoBusinessDescription(true);
				result.ToString().ShouldBeEqualTo("Name AKA Bob Lee");
			}

			[Test][Retry(2)]
			public void Given_the_defendant_has_an_alias_but_alias_is_not_requested__should_not_include_the_alias()
			{
				Defendant.Alias = "AKA Bob Lee";
				var result = Defendant.GetDescriptionNoBusinessDescription(false);
				result.ToString().ShouldBeEqualTo("Name");
			}
		}
	}
}
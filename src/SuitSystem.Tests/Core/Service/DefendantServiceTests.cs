using System;
using System.Diagnostics;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

namespace SuitSystem.Tests.Core.Service
{
	[UsedImplicitly]
	public class DefendantServiceTests
	{
		[TestFixture]
		public class When_mailing_address_has_to_be_displayed
		{
			private AddressWithCountry _address;

			[OneTimeSetUp]
			public void Before_first_test()
			{
				_address = new AddressWithCountry();
			}

			[Test][Retry(2)]
			public void Should_return_false_if_mailing_address_is_null()
			{
				GetDefendantMailingAddressWithFallbackToServiceAddress.HasMailingAddress(_address).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_false_if_mailing_address_country_type_is_null()
			{
				_address = new AddressWithCountry
				{
					CountryType = null
				};
				GetDefendantMailingAddressWithFallbackToServiceAddress.HasMailingAddress(_address).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_false_if_mailing_address_country_code_is_US_and_street_is_null()
			{
				_address = new AddressWithCountry
				{
					CountryType = Country.UnitedStates,
					Street = null
				};

				GetDefendantMailingAddressWithFallbackToServiceAddress.HasMailingAddress(_address).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_false_if_mailing_address_country_code_is_non_US_and_street_is_null()
			{
				_address = new AddressWithCountry
				{
					CountryType = Country.Australia,
					Street = null
				};

				GetDefendantMailingAddressWithFallbackToServiceAddress.HasMailingAddress(_address).ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Should_return_true_if_mailing_address_country_code_is_non_US_and_street_and_city_are_non_null()
			{
				_address = new AddressWithCountry
				{
					CountryType = Country.Australia,
					Street = "33 Wallaby Way",
					City = "Sidney"
				};

				GetDefendantMailingAddressWithFallbackToServiceAddress.HasMailingAddress(_address).ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Should_return_true_if_mailing_address_country_code_is_non_US_and_street_is_non_null()
			{
				_address = new AddressWithCountry
				{
					CountryType = Country.Australia,
					Street = "33 Wallaby Way"
				};

				GetDefendantMailingAddressWithFallbackToServiceAddress.HasMailingAddress(_address).ShouldBeTrue();
			}
		}

		[TestFixture]
		public class When_asked_for_defendant_search_terms
		{
			private Case _case;
			private Defendant _defendant;
			private string _expectedResult;
			private string _result;
			private GetDefendantSearchTerms _defendantService;

			[SetUp]
			public void BeforeEachTest()
			{
				_defendantService = new GetDefendantSearchTerms();

				_case = new Case
				        {
					        Id = 2
				        };
			}

			[Test][Retry(2)]
			public void Should_not_include__AND__in_search_terms()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_with__AND)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_not_include__OR__in_search_terms()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_with__OR)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_not_include__and__as_search_terms()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_as__and)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_not_include__and__at_end_of_search_terms()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_ending_with__and)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_not_include__and__at_start_of_search_terms()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_starting_with__and)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_not_include__and__in_search_terms()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_with__and)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_not_include__or__as_search_terms()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_as__or)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_not_include__or__at_end_of_search_terms()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_ending_with__or)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_not_include__or__at_start_of_search_terms()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_starting_with__or)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_not_include__or__in_search_terms()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_with__or)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_remove_all__and__from_search_terms()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_with_multiple__and)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_remove_all__or__from_search_terms()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_with_multiple__or)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_not_remove__aka__from_the_end_of_a_defendant_name_token()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_name_token_ending_with__aka)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_not_remove__fka__from_the_end_of_a_defendant_name_token()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_name_token_ending_with__fka)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_not_remove__aka__from_the_start_of_a_defendant_name_token()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_name_token_starting_with__aka)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_remove__SPACE_aka__from_the_end_of_a_defendant_name_string()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_name_string_ending_with__SPACE_aka)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}
			[Test][Retry(2)]
			public void Should_split_on__FDBA__as_a_defendant_name_token()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_name_containing_token__FDBA)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_remove__aka_SPACE__from_the_start_of_a_defendant_name_string()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_name_string_starting_with__AKA_SPACE)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_split_text_on_any_of_the_reserved_words()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_with_aka)
					.Should(Return_defendant_search_terms_without_reserved_words)
					.Verify();
			}

			[Test][Retry(2)]
			public void Should_split_text_on_name_alias_info()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_search_terms)
					.With(defendant_with_name_alias_information)
					.Should(Return_defendant_name_alias_information)
					.Verify();
			}

			private void Asked_to_get_defendant_search_terms()
			{
				_result = GetDefendantSearchTerms.Get(_case);
			}

			private void Return_defendant_name_alias_information()
			{
				_result.ShouldBeEqualTo($"{_defendant.Name}\n{_defendant.Alias}\n{_defendant.Information}");
			}

			private void Return_defendant_search_terms_without_reserved_words()
			{
				_result.ShouldBeEqualTo(_expectedResult);
			}

			private void defendant_as__and()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
					             Name = "and"
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "";
			}

			private void defendant_as__or()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
					             Name = "or"
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "";
			}

			private void defendant_ending_with__and()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
					             Name = "Bob And"
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "Bob";
			}

			private void defendant_ending_with__or()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
					             Name = "Bob Or"
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "Bob";
			}

			private void defendant_starting_with__and()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
					             Name = "And Bob"
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "Bob";
			}

			private void defendant_starting_with__or()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
					             Name = "Or Bob"
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "Bob";
			}

			private void defendant_with__AND()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
					             Name = "John AND Doe"
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "John Doe";
			}

			private void defendant_with__OR()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
					             Name = "John OR Doe"
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "John Doe";
			}

			private void defendant_with__and()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
					             Name = "John and Doe"
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "John Doe";
			}

			private void defendant_with__or()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
					             Name = "John or Dore"
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "John Dore";
			}

			private void defendant_with_aka()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
					             Name = "John Doe",
					             Alias = "John Doe AKA Johnny Doe"
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = $"{_defendant.Name}\nJohnny Doe";
			}

			private void defendant_name_token_ending_with__aka()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
					             Name = "Shaka Doe",
					             Alias = null
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "Shaka Doe";
			}

			private void defendant_name_token_ending_with__fka()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
								 Name = "Bessie Stefka Estate",
					             Alias = null
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "Bessie Stefka Estate";
			}

			private void defendant_name_token_starting_with__aka()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
								 Name = "Killeen Akash Hotels International, Inc.",
					             Alias = null
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "Killeen Akash Hotels International, Inc.";
			}

			private void defendant_name_string_ending_with__SPACE_aka()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
								 Name = "Bernice Vickery aka",
					             Alias = null
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "Bernice Vickery";
			}
			private void defendant_name_containing_token__FDBA()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
								 Name = "Angie Clark FDBA Angie's Treasures",
					             Alias = null
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "Angie Clark\nAngie\'s Treasures";
			}
			private void defendant_name_string_starting_with__AKA_SPACE()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
								 Name = "AKA Vanderbilt Mortgage and Finance, Inc.",
					             Alias = null
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "Vanderbilt Mortgage Finance, Inc.";
			}

			private void defendant_with_multiple__and()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
					             Name = "and andI and Jand and"
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "andI Jand";
			}

			private void defendant_with_multiple__or()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
					             Name = "or orI or Jor or"
				             };
				_case.Defendants.Add(_defendant);
				_expectedResult = "orI Jor";
			}

			private void defendant_with_name_alias_information()
			{
				_defendant = new Defendant
				             {
					             Id = 2,
					             Name = "John Doe",
					             Alias = "Johnny Doe",
					             Information = "Hello Doe"
				             };
				_case.Defendants.Add(_defendant);
			}
		}

		[TestFixture]
		public class When_asked_to_get_Service_address : IntegrationTestBase
		{
			private Defendant _defendant;
			private AddressWithCounty _usAttorneyAddress;
			private Address _serviceAddress;
			private GetDefendantServiceAddress _defendantService;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_defendantService = IoCUtility.GetInstance<GetDefendantServiceAddress>();
			}

			[Test][Retry(2)]
			public void Given_a_federal_government_defendant()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_service_address)
					.With(Federal_defendant)
					.Should(Return_US_Attorney_address)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_individual_defendant()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_service_address)
					.With(Individual_defendant)
					.Should(Return_Service_address)
					.Verify();
			}

			private void Asked_to_get_service_address()
			{
				_serviceAddress = _defendantService.Get(_defendant);
			}

			private void Federal_defendant()
			{
				_usAttorneyAddress = new AddressWithCounty
				                          {
					                          City = "Austin"
				                          };
				_defendant = new Defendant
				             {
					             DefendantType = SuitDefendantType.FederalGovernment,
					             ServiceAddress = new AddressWithCountryAndCounty
					                              {
						                              City = "Round Rock"
					                              },
					             Case = new Case
					                    {
						                    FilingCounty = new County
						                                   {
							                                   Id = 1,
							                                   UsAttorney = new USAttorney
							                                                     {
								                                                     Address = _usAttorneyAddress
							                                                     }
						                                   }
					                    }
				             };
			}

			private void Individual_defendant()
			{
				_defendant = new Defendant
				             {
					             DefendantType = SuitDefendantType.Individual,
					             ServiceAddress = new AddressWithCountryAndCounty
					                              {
						                              City = "Round Rock"
					                              }
				             };
			}

			private void Return_US_Attorney_address()
			{
				_serviceAddress.City.ShouldBeEqualTo(_usAttorneyAddress.City);
			}

			private void Return_Service_address()
			{
// ReSharper disable once PossibleNullReferenceException
				_serviceAddress.City.ShouldBeEqualTo(_defendant.ServiceAddress.City);
			}
		}

		[TestFixture]
		public class When_asked_to_get_last_answer
		{
			private Defendant _defendant;
			private string _expectedResult;
			private string _result;
			private GetLastAnswer _defendantService;

			[SetUp]
			public void BeforeEachTest()
			{
				_defendantService = new GetLastAnswer();
			}

			[Test][Retry(2)]
			public void Given_a_defendant_with_multiple_answers()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_last_answer)
					.With(Defendant_with_multiple_answers)
					.Should(Return_last_answer)
					.Verify();
			}

			private void Asked_to_get_last_answer()
			{
				_result = GetLastAnswer.Get(_defendant);
			}

			private void Defendant_with_multiple_answers()
			{
				_defendant = new Defendant();
				_defendant.Answers.Add(new Answer
				                       {
					                       Id = 1,
					                       AnswerDate = new DateTime(2010, 2, 1),
					                       AnswerType = AnswerType.Disclaimer,
					                       Attorney = new NonMvbaAttorney
					                                  {
						                                  Name = "Johnny Depp"
					                                  }
				                       });
				_defendant.Answers.Add(new Answer
				                       {
					                       Id = 2,
					                       AnswerDate = new DateTime(2010, 2, 1),
					                       AnswerType = AnswerType.Disclaimer,
					                       Attorney = new NonMvbaAttorney
					                                  {
						                                  Name = "Johnny Depp"
					                                  }
				                       });
				var answer = _defendant.Answers[1];
                // ReSharper disable once PossibleNullReferenceException
                _expectedResult = $"{answer.AnswerDate.DisplayAs_9_23_1976()} {answer.AnswerType.Description} {answer.Attorney.Name}";
			}

			private void Return_last_answer()
			{
				_result.ShouldBeEqualTo(_expectedResult);
			}
		}


		[TestFixture]
		public class When_asked_to_get_mailing_address : IntegrationTestBase
		{
			private Defendant _defendant;
			private AddressWithCountry _result;
			private bool _useMailingAddress;
			private GetDefendantAddress _defendantService;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_defendantService = IoCUtility.GetInstance<GetDefendantAddress>();
				_defendant = new Defendant
				             {
					             Id = 1,
					             Name = "Name1",
					             MailingAddress = new AddressWithCountry
					                              {
													  Street = "&00 Jeffrey Way",
						                              State = State.Texas,
													  CountryType = Country.UnitedStates
					                              },
					             ServiceAddress = new AddressWithCountryAndCounty
					                              {
						                              State = State.Wyoming
					                              }
				             };
			}

			[Test][Retry(2)]
			public void Given_useMailingAddress_set_to_false()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_address)
					.With(UseMailingAddress_set_to_false)
					.Should(Return_defendant_service_address)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_useMailingAddress_set_to_true_empty_street()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_address)
					.With(UseMailingAddress_set_to_true)
					.With(Empty_street)
					.Should(Return_defendant_service_address)
					.Verify();
			}
			
			[Test][Retry(2)]
			public void Given_useMailingAddress_set_to_true_and_valid_mailing_address()
			{
				Test.Given(_defendantService)
					.When(Asked_to_get_defendant_address)
					.With(UseMailingAddress_set_to_true)
					.With(valid_mailing_address)
					.Should(Return_defendant_mailing_address)
					.Verify();
			}

			private void Asked_to_get_defendant_address()
			{
				_result = _defendantService.Get(_defendant, _useMailingAddress);
			}

			private void Return_defendant_mailing_address()
			{
				_result.ShouldBeEqualTo(_defendant.MailingAddress);
			}

			private void Return_defendant_service_address()
			{
				_result.ShouldBeEqualTo(_defendant.ServiceAddress);
			}

			private void UseMailingAddress_set_to_false()
			{
				_useMailingAddress = false;
			}

			private void Empty_street()
			{
				Debug.Assert(!(_defendant.MailingAddress is null), "!(_defendant.MailingAddress is null)");
				_defendant.MailingAddress.Street = "";
			}

			private void UseMailingAddress_set_to_true()
			{
				_useMailingAddress = true;
			}

			private void valid_mailing_address()
			{
				_defendant.MailingAddress = new AddressWithCountry
				{
					Street = "&00 Jeffrey Way",
					City = "Round Rock",
					State = State.Texas,
					ZipCode = "78665",
					CountryType = Country.UnitedStates
				};
			}
		}

		[TestFixture]
		public class When_asked_to_parse_a_defendant_name : IntegrationTestBase
		{
			[Test][Retry(2)]
			public void Given_an_incomplete_name__should_return_an_empty_result()
			{
				const string input = "E.V.";
				var result = ParseDefendantNameAngular.Parse(input);
				result.GivenName.ShouldBeNull();
			}
		}
	}
}
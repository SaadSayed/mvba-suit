using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Xpertdoc.Model;

using Case = SuitSystem.Core.Domain.Case;
using CaseFee = SuitSystem.Core.Domain.CaseFee;
using Defendant = SuitSystem.Core.Domain.Defendant;
using LegalAssistant = SuitSystem.Core.Domain.LegalAssistant;
using Party = SuitSystem.Core.Domain.Party;
using Tract = SuitSystem.Core.Domain.Tract;

namespace SuitSystem.Tests.Core.Service
{
	[UsedImplicitly]
	public class CaseServiceTests
	{
		[TestFixture]
		public class When_asked_to_case_header
		{
			private Case _case;
			private string _expectedTitle;
			private string _title;

			private void Asked_to_get_header()
			{
				_title = _case.GetCaseDetails();
			}

			private void Case_that_has_cause_number()
			{
				_case = new Case
				{
					CauseNumber = "C1234",
					ControlNumber = "CN123",
					PlaintiffStyling = "PS",
					DefendantStyling = "DS"
				};
				_expectedTitle = "C1234: PS vs. DS";
			}

			private void Case_that_has_no_cause_number()
			{
				_case = new Case
				{
					ControlNumber = "CN123",
					PlaintiffStyling = "PS",
					DefendantStyling = "DS"
				};
				_expectedTitle = "CN123: PS vs. DS";
			}

			private void Return_the_right_title()
			{
				_title.ShouldBeEqualTo(_expectedTitle);
			}

			[Test][Retry(2)]
			public void Given_a_case_with_a_cause_number()
			{
				Case_that_has_cause_number();
				Asked_to_get_header();
				Return_the_right_title();
			}

			[Test][Retry(2)]
			public void Given_a_case_with_no_cause_number()
			{
				Case_that_has_no_cause_number();
				Asked_to_get_header();
				Return_the_right_title();
			}
		}

		[TestFixture]
		public class When_asked_to_determine_CTA_title_research_fees
		{
			[SetUp]
			public void BeforeEachTest()
			{
				_propertyTaxStatementWithRealProperty1 = new PropertyTaxStatementModelForTemplates
				{
					AccountNumber = "R123",
					AccountType = PropertyAccountType.Real.Key,
					JurisdictionCode = "Jcode"
				};
				_propertyTaxStatementWithRealProperty2 = new PropertyTaxStatementModelForTemplates
				{
					AccountNumber = "R456",
					AccountType = PropertyAccountType.Real.Key,
					JurisdictionCode = "Jcode"
				};
				_propertyTaxStatementWithOilProperty1 = new PropertyTaxStatementModelForTemplates
				{
					AccountNumber = "O123",
					AccountType = PropertyAccountType.Oil.Key,
					JurisdictionCode = "Jcode"
				};
				_propertyTaxStatementWithOilProperty2 = new PropertyTaxStatementModelForTemplates
				{
					AccountNumber = "O456",
					AccountType = PropertyAccountType.Oil.Key,
					JurisdictionCode = "Jcode"
				};
				_taxOffice1 = new TaxOfficeModelForTemplates
				{
					TaxCollectorName = "Connie Owens",
					TaxCollectorTitle = "Tax Assessor",
					CountyName = "CountyY",
					CollectsTitleResearchFee = true
				};
				_taxOffice2 = new TaxOfficeModelForTemplates
				{
					TaxCollectorName = "Harry Smith",
					TaxCollectorTitle = "Tax Assessor",
					CountyName = "CountyZ",
					CollectsTitleResearchFee = true
				};
				_taxOffices = new List<TaxOfficeModelForTemplates>();
				_jurisdictionThatCollects = new Jurisdiction
				{
					ContractSortName = "This Jurisdiction",
					JurisdictionCode = "Jcode",
					CollectsTitleResearchFee = true,
					TitleResearchFee = 100m
				};
				_jurisdictionThatDoesNotCollect = new Jurisdiction
				{
					ContractSortName = "This Jurisdiction",
					JurisdictionCode = "Jcode",
					CollectsTitleResearchFee = false,
					TitleResearchFee = 100m
				};
				_subjurisdictionThatCollects = new Subjurisdiction
				{
					Jurisdiction = _jurisdictionThatCollects,
					ContractSortName = "This Subjurisdiction"
				};
				_subjurisdictionThatDoesNotCollect = new Subjurisdiction
				{
					Jurisdiction = _jurisdictionThatDoesNotCollect,
					ContractSortName = "This Subjurisdiction"
				};
				_caseFee = new CaseFee
				{
					Amount = TitleResearchFee,
					Type = SuitCaseFeeType.TitleResearchFee
				};

				_case = NewTestObject.Case();
				_case.CaseFees.Add(_caseFee);
				_case.SuitType = SuitType.Suit;
			}

			private const decimal TitleResearchFee = 100m;
			private Case _case;
			private CaseFee _caseFee;
			private Jurisdiction _jurisdictionThatCollects;
			private Jurisdiction _jurisdictionThatDoesNotCollect;
			private PropertyTaxStatementModelForTemplates _propertyTaxStatementWithOilProperty1;
			private PropertyTaxStatementModelForTemplates _propertyTaxStatementWithOilProperty2;
			private PropertyTaxStatementModelForTemplates _propertyTaxStatementWithRealProperty1;
			private PropertyTaxStatementModelForTemplates _propertyTaxStatementWithRealProperty2;
			private Subjurisdiction _subjurisdictionThatCollects;
			private Subjurisdiction _subjurisdictionThatDoesNotCollect;
			private TaxOfficeModelForTemplates _taxOffice1;
			private TaxOfficeModelForTemplates _taxOffice2;
			private List<TaxOfficeModelForTemplates> _taxOffices;

			private Party CreateFirstPlaintiff()
			{
				var firstPlaintiff = new Party
				{
					DisplayOrderNumber = 20,
					Name = "FirstPlaintiff",
					ClientType = ClientType.MvbaClient,
					PartyType = SuitCaseEntityType.Plaintiff,
					ClientSubjurisdiction = _subjurisdictionThatCollects
				};
				return firstPlaintiff;
			}

			private Party CreateForthPlaintiff()
			{
				var fourthPlaintiff = new Party
				{
					DisplayOrderNumber = 50,
					Name = "FourthPlaintiff",
					ClientType = ClientType.MvbaClient,
					PartyType = SuitCaseEntityType.Plaintiff,
					ClientSubjurisdiction = _subjurisdictionThatDoesNotCollect
				};
				return fourthPlaintiff;
			}

			private Tract CreateOilTract1()
			{
				var oilTract1 = NewTestObject.Tract(
					x => x.AccountNumber = "O123",
					x => x.AccountType = PropertyAccountType.Oil,
					x => x.Case = _case,
					x => x.DisplayOrderNumber = 1
				);
				oilTract1.TractPropertyAccounts.Add(CreateOilTractPropertyAccount());
				return oilTract1;
			}

			private Tract CreateOilTract2()
			{
				var oilTract2 = NewTestObject.Tract(
					x => x.AccountNumber = "O123",
					x => x.AccountType = PropertyAccountType.Oil,
					x => x.Case = _case,
					x => x.DisplayOrderNumber = 1
				);
				oilTract2.TractPropertyAccounts.Add(CreateOilTractPropertyAccount());
				return oilTract2;
			}

			private static TractPropertyAccount CreateOilTractPropertyAccount()
			{
				var oilTractPropertyAccount1 = new TractPropertyAccount
				{
					AccountNumber = "O123",
					AccountType = PropertyAccountType.Oil,
					AssessedName = "Sally Sample",
					Jurisdiction = new Jurisdiction(),
					LegalDescription = "Oil Field"
				};
				return oilTractPropertyAccount1;
			}

			private Tract CreateRealTract1()
			{
				var realTract1 = new Tract
				{
					AccountNumber = "R123",
					AccountType = PropertyAccountType.Real,
					Case = _case,
					DisplayOrderNumber = 10
				};
				realTract1.TractPropertyAccounts.Add(CreateRealTractPropertyAccount());
				return realTract1;
			}

			private Tract CreateRealTract2()
			{
				var realTract2 = NewTestObject.Tract(
					x => x.AccountNumber = "R456",
					x => x.AccountType = PropertyAccountType.Real,
					x => x.Case = _case,
					x => x.DisplayOrderNumber = 20
				);
				realTract2.TractPropertyAccounts.Add(CreateRealTractPropertyAccount());
				return realTract2;
			}

			private static TractPropertyAccount CreateRealTractPropertyAccount()
			{
				var realTractPropertyAccount = new TractPropertyAccount
				{
					AccountNumber = "R123",
					AccountType = PropertyAccountType.Real,
					AssessedName = "Sally Sample",
					Jurisdiction = new Jurisdiction(),
					LegalDescription = "Brick house"
				};
				return realTractPropertyAccount;
			}

			private Party CreateSecondPlaintiff()
			{
				var secondPlaintiff = new Party
				{
					DisplayOrderNumber = 50,
					Name = "SecondPlaintiff",
					ClientType = ClientType.MvbaClient,
					PartyType = SuitCaseEntityType.Plaintiff,
					ClientSubjurisdiction = _subjurisdictionThatCollects
				};
				return secondPlaintiff;
			}

			private Party CreateThirdPlaintiff()
			{
				var thirdPlaintiff = new Party
				{
					DisplayOrderNumber = 80,
					Name = "ThirdPlaintiff",
					ClientType = ClientType.MvbaClient,
					PartyType = SuitCaseEntityType.Plaintiff,
					ClientSubjurisdiction = _subjurisdictionThatDoesNotCollect
				};
				return thirdPlaintiff;
			}

			private void should_put_fees_on_property_of_first_tax_office()
			{
				_taxOffices[0].PropertyTaxStatements.First().TitleResearchFee.ShouldBeEqualTo(TitleResearchFee);
				_taxOffices[1].PropertyTaxStatements.First().TitleResearchFee.ShouldBeEqualTo(0m);
			}

			private void should_put_the_fee_on_none_of_the_properties()
			{
				foreach (var taxOffice in _taxOffices)
				{
					taxOffice.TitleResearchFee.ShouldBeEqualTo(0m);
				}
			}

			private void should_put_the_fee_on_the_first_property()
			{
				_taxOffices[0].PropertyTaxStatements[0].TitleResearchFee.ShouldBeEqualTo(TitleResearchFee);
				_taxOffices[0].PropertyTaxStatements[1].TitleResearchFee.ShouldBeEqualTo(0m);
			}

			private void should_put_the_fee_on_the_property()
			{
				_taxOffices[0].PropertyTaxStatements[0].TitleResearchFee.ShouldBeEqualTo(TitleResearchFee);
			}

			private void should_put_the_fee_on_the_real_property()
			{
				var realProp = _taxOffices.SelectMany(x => x.PropertyTaxStatements).Where(x => x.AccountType == PropertyAccountType.Real.Key).ToList();
				realProp[0].TitleResearchFee.ShouldBeEqualTo(TitleResearchFee);
				var oilProp = _taxOffices.SelectMany(x => x.PropertyTaxStatements).Where(x => x.AccountType == PropertyAccountType.Oil.Key).ToList();
				oilProp[0].TitleResearchFee.ShouldBeEqualTo(0m);
			}

			private void when_asked_to_determine_fees()
			{
				DetermineCTATitleResearchFees.Determine(_taxOffices, _case);
			}

			private void with_one_oil_tract()
			{
				_case.Tracts.Add(CreateOilTract1());
				var firstPlaintiff = CreateFirstPlaintiff();
				_case.Parties.Add(firstPlaintiff);
				_taxOffice1.Plaintiffs.Add(firstPlaintiff.Name);
				_taxOffice1.PropertyTaxStatements.Add(_propertyTaxStatementWithOilProperty1);
				_taxOffices.Add(_taxOffice1);
			}

			private void with_one_real_tract()
			{
				_case.Tracts.Add(CreateRealTract1());
				var firstPlaintiff = CreateFirstPlaintiff();
				_case.Parties.Add(firstPlaintiff);
				_taxOffice1.Plaintiffs.Add(firstPlaintiff.Name);
				_taxOffice1.PropertyTaxStatements.Add(_propertyTaxStatementWithRealProperty2);
				_taxOffices.Add(_taxOffice1);
			}

			private void with_two_offices_each_with_real_property()
			{
				_case.Tracts.Add(CreateRealTract1());
				_case.Tracts.Add(CreateRealTract2());
				var firstPlaintiff = CreateFirstPlaintiff();
				_case.Parties.Add(firstPlaintiff);
				var secondPlaintiff = CreateSecondPlaintiff();
				_case.Parties.Add(secondPlaintiff);
				_taxOffice1.Plaintiffs.Add(firstPlaintiff.Name);
				_taxOffice1.PropertyTaxStatements.Add(_propertyTaxStatementWithRealProperty1);
				_taxOffices.Add(_taxOffice1);
				_taxOffice2.Plaintiffs.Add(secondPlaintiff.Name);
				_taxOffice2.PropertyTaxStatements.Add(_propertyTaxStatementWithRealProperty2);
				_taxOffices.Add(_taxOffice2);
			}

			private void with_two_offices_each_with_real_property_but_do_not_collect_fees()
			{
				_case.Tracts.Add(CreateRealTract1());
				_case.Tracts.Add(CreateRealTract2());
				var thirdPlaintiff = CreateThirdPlaintiff();
				_case.Parties.Add(thirdPlaintiff);
				var fourthPlaintiff = CreateForthPlaintiff();
				_case.Parties.Add(fourthPlaintiff);
				_taxOffice1.Plaintiffs.Add(thirdPlaintiff.Name);
				_taxOffice1.PropertyTaxStatements.Add(_propertyTaxStatementWithRealProperty2);
				_taxOffices.Add(_taxOffice1);
				_taxOffice2.Plaintiffs.Add(fourthPlaintiff.Name);
				_taxOffice2.PropertyTaxStatements.Add(_propertyTaxStatementWithRealProperty1);
				_taxOffices.Add(_taxOffice2);
			}

			private void with_two_oil_tracts()
			{
				_case.Tracts.Add(CreateOilTract1());
				_case.Tracts.Add(CreateOilTract2());
				var firstPlaintiff = CreateFirstPlaintiff();
				_case.Parties.Add(firstPlaintiff);
				_taxOffice1.Plaintiffs.Add(firstPlaintiff.Name);
				_taxOffice1.PropertyTaxStatements.Add(_propertyTaxStatementWithOilProperty1);
				_taxOffice1.PropertyTaxStatements.Add(_propertyTaxStatementWithOilProperty2);
				_taxOffices.Add(_taxOffice1);
			}

			private void with_two_real_tracts()
			{
				_case.Tracts.Add(CreateRealTract1());
				_case.Tracts.Add(CreateRealTract2());
				var firstPlaintiff = CreateFirstPlaintiff();
				_case.Parties.Add(firstPlaintiff);
				_taxOffice1.Plaintiffs.Add(firstPlaintiff.Name);
				_taxOffice1.PropertyTaxStatements.Add(_propertyTaxStatementWithRealProperty1);
				_taxOffice1.PropertyTaxStatements.Add(_propertyTaxStatementWithRealProperty2);
				_taxOffices.Add(_taxOffice1);
			}

			[Test][Retry(2)]
			public void Given_a_case_with_one_real_property_and_one_oil_property_sets_the_fee_on_the_real_property()
			{
				Test.Verify(
					with_one_real_tract,
					with_one_oil_tract,
					when_asked_to_determine_fees,
					should_put_the_fee_on_the_real_property
				);
			}

			[Test][Retry(2)]
			public void Given_a_case_with_one_real_property_sets_the_fee_properly()
			{
				Test.Verify(
					with_one_real_tract,
					when_asked_to_determine_fees,
					should_put_the_fee_on_the_property
				);
			}

			[Test][Retry(2)]
			public void Given_a_case_with_two_collecting_tax_offices_each_having_real_properties_sets_the_fee_on_property_from_office_with_highest_display_order()
			{
				Test.Verify(
					with_two_offices_each_with_real_property,
					when_asked_to_determine_fees,
					should_put_fees_on_property_of_first_tax_office);
			}

			[Test][Retry(2)]
			public void Given_a_case_with_two_non_collecting_tax_offices_each_having_real_properties_sets_the_fee_on_property_from_office_with_highest_display_order()
			{
				Test.Verify(
					with_two_offices_each_with_real_property_but_do_not_collect_fees,
					when_asked_to_determine_fees,
					should_put_fees_on_property_of_first_tax_office);
			}

			[Test][Retry(2)]
			public void Given_a_case_with_two_oil_properties_does_not_set_the_fee_on_either_property()
			{
				Test.Verify(
					with_two_oil_tracts,
					when_asked_to_determine_fees,
					should_put_the_fee_on_none_of_the_properties
				);
			}

			[Test][Retry(2)]
			public void Given_a_case_with_two_real_properties_sets_the_fee_on_first_displayed_real_property()
			{
				Test.Verify(
					with_two_real_tracts,
					when_asked_to_determine_fees,
					should_put_the_fee_on_the_first_property
				);
			}
		}

		[TestFixture]
		public class When_asked_to_generate_plaintiff_styling
		{
			private Party _firstPlaintiff;
			private List<Party> _plaintiffs;
			private string _result;
			private Party _secondPlaintiff;

			private void should_return_an_empty_string()
			{
				_result.ShouldBeEqualTo(string.Empty);
			}

			private void should_return_the_first_plaintiff_by_display_order()
			{
				_result.ShouldBeEqualTo(_secondPlaintiff.Name);
			}

			private void that_have_two_plaintiffs()
			{
				_firstPlaintiff = new Party
				{
					DisplayOrderNumber = 20,
					Name = "FirstPlaintiff"
				};
				_secondPlaintiff = new Party
				{
					DisplayOrderNumber = 10,
					Name = "SecondPlaintiff"
				};
				_plaintiffs.Add(_firstPlaintiff);
				_plaintiffs.Add(_secondPlaintiff);
			}

			private void when_asked_to_generate_plaintiff_styling()
			{
				_result = GeneratePlaintiffStyling.Generate(_plaintiffs);
			}

			private void with_a_list_of_plaintiffs()
			{
				_plaintiffs = new List<Party>();
			}

			private void with_a_null_for_the_list_of_plaintiffs()
			{
				_plaintiffs = null;
			}

			private void with_an_empty_list_of_plaintiffs()
			{
				_plaintiffs = new List<Party>();
			}

			[Test][Retry(2)]
			public void Given_a_list_of_plaintiffs_should_return_plaintiff_with_the_first_DisplayOrder_value()
			{
				Test.Verify(
					with_a_list_of_plaintiffs,
					that_have_two_plaintiffs,
					when_asked_to_generate_plaintiff_styling,
					should_return_the_first_plaintiff_by_display_order
				);
			}

			[Test][Retry(2)]
			public void Given_a_null_for_the_list_of_plaintiffs_should_return_empty_string()
			{
				Test.Verify(
					with_a_null_for_the_list_of_plaintiffs,
					when_asked_to_generate_plaintiff_styling,
					should_return_an_empty_string
				);
			}

			[Test][Retry(2)]
			public void Given_an_empty_list_of_plaintiffs_should_return_empty_string()
			{
				Test.Verify(
					with_an_empty_list_of_plaintiffs,
					when_asked_to_generate_plaintiff_styling,
					should_return_an_empty_string
				);
			}
		}

		[TestFixture]
		public class When_asked_to_get_a_list_of_distinct_attorneys_for_a_list_of_cases
		{
			[SetUp]
			public void BeforeEachTest()
			{
				_cases = new List<Case>();
			}

			private List<CaseAttorney> _attorneys;
			private List<Case> _cases;
			private NonMvbaAttorney _harveyAllenAttorney;
			private NonMvbaAttorney _johnnyDeppAttorney;

			private void A_list_of_cases_with_multiple_answers_with_no_overlapping_attorneys_across_cases()
			{
				_johnnyDeppAttorney = new NonMvbaAttorney
				{
					Name = "Johnny Depp",
					BarNumber = "B1234"
				};
				var answer1 = new Answer
				{
					Id = 1,
					AnswerType = AnswerType.AdLitem,
					Attorney = _johnnyDeppAttorney
				};
				var defendant1 = new Defendant
				{
					Id = 1,
					Name = "D1"
				};
				answer1.Defendants.Add(defendant1);
				defendant1.Answers.Add(answer1);

				var case1 = new Case
				{
					Id = 1,
					PlaintiffStyling = "PS1",
					DefendantStyling = "DS1"
				};

				case1.Defendants.Add(defendant1);
				case1.Answers.Add(answer1);

				var answer2 = new Answer
				{
					Id = 2,
					AnswerType = AnswerType.Disclaimer,
					Attorney = _johnnyDeppAttorney
				};
				answer2.Defendants.Add(defendant1);
				defendant1.Answers.Add(answer2);

				case1.Answers.Add(answer1);

				_harveyAllenAttorney = new NonMvbaAttorney
				{
					Name = "Harvey Allen",
					BarNumber = "B2134"
				};
				var answer3 = new Answer
				{
					Id = 3,
					AnswerType = AnswerType.AdLitem,
					Attorney = _harveyAllenAttorney
				};
				var defendant2 = new Defendant
				{
					Id = 2,
					Name = "D2"
				};
				answer3.Defendants.Add(defendant2);
				defendant2.Answers.Add(answer3);

				var case2 = new Case
				{
					Id = 2,
					PlaintiffStyling = "PS2",
					DefendantStyling = "DS2"
				};
				case2.Defendants.Add(defendant2);
				case2.Answers.Add(answer3);

				_cases.Add(case1);
				_cases.Add(case2);
			}

			private void A_list_of_cases_with_multiple_answers_with_overlapping_attorneys_across_cases()
			{
				_johnnyDeppAttorney = new NonMvbaAttorney
				{
					Name = "Johnny Depp",
					BarNumber = "B1234"
				};
				var answer1 = new Answer
				{
					Id = 1,
					AnswerType = AnswerType.AdLitem,
					Attorney = _johnnyDeppAttorney
				};
				var defendant1 = new Defendant
				{
					Id = 1,
					Name = "D1"
				};
				answer1.Defendants.Add(defendant1);
				defendant1.Answers.Add(answer1);

				var case1 = new Case
				{
					Id = 1,
					PlaintiffStyling = "PS1",
					DefendantStyling = "DS1"
				};

				case1.Defendants.Add(defendant1);
				case1.Answers.Add(answer1);

				var answer2 = new Answer
				{
					Id = 2,
					AnswerType = AnswerType.Disclaimer,
					Attorney = _johnnyDeppAttorney
				};
				answer2.Defendants.Add(defendant1);
				defendant1.Answers.Add(answer2);

				case1.Answers.Add(answer1);

				var answer3 = new Answer
				{
					Id = 3,
					AnswerType = AnswerType.AdLitem,
					Attorney = _johnnyDeppAttorney
				};
				var defendant2 = new Defendant
				{
					Id = 2,
					Name = "D2"
				};
				answer3.Defendants.Add(defendant2);
				defendant2.Answers.Add(answer3);

				var case2 = new Case
				{
					Id = 2,
					PlaintiffStyling = "PS2",
					DefendantStyling = "DS2"
				};
				case2.Defendants.Add(defendant2);
				case2.Answers.Add(answer3);

				_cases.Add(case1);
				_cases.Add(case2);
			}

			private void Asked_to_get_attorneys_for_a_list_of_cases()
			{
				_attorneys = GetCaseAttorneys.Get(_cases).ToList();
			}

			private void Return_a_distinct_list_of_non_overlapping_attorneys_on_case()
			{
				_attorneys.Count.ShouldBeEqualTo(2);
				_attorneys[0].Attorney.ShouldBeEqualTo(_johnnyDeppAttorney);
				_attorneys[0].Case.ShouldBeEqualTo(_cases[0]);
				_attorneys[1].Attorney.ShouldBeEqualTo(_harveyAllenAttorney);
				_attorneys[1].Case.ShouldBeEqualTo(_cases[1]);
			}

			private void Return_a_distinct_list_of_overlapping_attorneys_on_case()
			{
				_attorneys.Count.ShouldBeEqualTo(2);
				_attorneys[0].Attorney.ShouldBeEqualTo(_johnnyDeppAttorney);
				_attorneys[0].Case.ShouldBeEqualTo(_cases[0]);
				_attorneys[1].Attorney.ShouldBeEqualTo(_johnnyDeppAttorney);
				_attorneys[1].Case.ShouldBeEqualTo(_cases[1]);
			}

			[Test][Retry(2)]
			public void Given_a_list_of_cases_with_multiple_answers_with_no_overlapping_attorneys_across_cases()
			{
				A_list_of_cases_with_multiple_answers_with_no_overlapping_attorneys_across_cases();
				Asked_to_get_attorneys_for_a_list_of_cases();
				Return_a_distinct_list_of_non_overlapping_attorneys_on_case();
			}

			[Test][Retry(2)]
			public void Given_a_list_of_cases_with_multiple_answers_with_overlapping_attorneys_across_cases()
			{
				A_list_of_cases_with_multiple_answers_with_overlapping_attorneys_across_cases();
				Asked_to_get_attorneys_for_a_list_of_cases();
				Return_a_distinct_list_of_overlapping_attorneys_on_case();
			}
		}

		[TestFixture]
		public class When_asked_to_get_Ad_Litem_Attorneys
		{
			private List<NonMvbaAttorney> _attorneys;
			private Case _case;

			private void Ad_Litem_attorneys()
			{
				_case = new Case();

				var defendant = new Defendant();
				defendant.Answers.Add(new Answer
				{
					Attorney = new NonMvbaAttorney
					{
						BarNumber = "B1234",
						Name = "Name1"
					},
					AnswerType = AnswerType.AdLitem
				});
				defendant.Answers.Add(new Answer
				{
					Attorney = new NonMvbaAttorney
					{
						BarNumber = "",
						Name = "Name2"
					},
					AnswerType = AnswerType.AdLitem
				});

				defendant.Answers.Add(new Answer
				{
					Attorney = new NonMvbaAttorney
					{
						BarNumber = "B2345",
						Name = "Name3"
					},
					AnswerType = AnswerType.Disclaimer
				});
			}

			private void Asked_to_get_Ad_Litem_attorneys()
			{
				_attorneys = GetDefendantAttorneys.Get(_case).ToList();
			}

			private void Return_attorneys_with_non_null_or_non_empty_bar_numbers()
			{
				_attorneys.ForEach(x => x.BarNumber.ShouldNotBeNullOrEmpty());
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_Ad_Litem_Attorneys()
			{
				Ad_Litem_attorneys();
				Asked_to_get_Ad_Litem_attorneys();
				Return_attorneys_with_non_null_or_non_empty_bar_numbers();
			}
		}

		[TestFixture]
		public class When_asked_to_get_Defendant_Attorneys
		{
			private List<NonMvbaAttorney> _attorneys;
			private Case _case;

			private void Asked_to_get_Defendant_attorneys()
			{
				_attorneys = GetDefendantAttorneys.Get(_case).ToList();
			}

			private void Defendant_attorneys()
			{
				_case = new Case();

				var defendant = new Defendant();
				defendant.Answers.Add(new Answer
				{
					Attorney = new NonMvbaAttorney
					{
						BarNumber = "B1234",
						Name = "Name1"
					},
					AnswerType = AnswerType.GeneralDenial
				});
				defendant.Answers.Add(new Answer
				{
					Attorney = new NonMvbaAttorney
					{
						BarNumber = "",
						Name = "Name2"
					},
					AnswerType = AnswerType.GeneralDenial
				});

				defendant.Answers.Add(new Answer
				{
					Attorney = new NonMvbaAttorney
					{
						BarNumber = "B2345",
						Name = "Name3"
					},
					AnswerType = AnswerType.Disclaimer
				});
			}

			private void Return_attorneys_with_non_null_or_non_empty_bar_numbers()
			{
				_attorneys.ForEach(x => x.BarNumber.ShouldNotBeNullOrEmpty());
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_Defendant_Attorneys()
			{
				Defendant_attorneys();
				Asked_to_get_Defendant_attorneys();
				Return_attorneys_with_non_null_or_non_empty_bar_numbers();
			}
		}

		[TestFixture]
		public class When_asked_to_get_legal_assistant : IntegrationTestBase
		{
			private LegalAssistant _legalAssistant;
			private List<Tract> _tracts;

			private void Asked_to_get_legal_assistant()
			{
				_legalAssistant = IoCUtility.GetInstance<TryGetLegalAssistant>().Get(_tracts);
			}

			private void Return_legal_assistant_from_the_first_jurisdiction()
			{
				_legalAssistant.ShouldBeEqualTo(_tracts.First().TractPropertyAccounts.First().Jurisdiction.LegalAssistant);
			}

			private void Return_null()
			{
				_legalAssistant.ShouldBeNull();
			}

			private void Tracts_with_no_property_accounts()
			{
				_tracts = new List<Tract>();
				var tract = NewTestObject.Tract();
				_tracts.Add(tract);
			}

			private void Tracts_with_property_accounts()
			{
				_tracts = new List<Tract>();
				var tract = NewTestObject.Tract();
				tract.TractPropertyAccounts.Add(new TractPropertyAccount
				{
					AccountNumber = "A1",
					Jurisdiction = new Jurisdiction
					{
						Id = 1,
						LegalAssistant = new LegalAssistant
						{
							Id = 1,
							Name = "Name1"
						}
					}
				});

				tract.TractPropertyAccounts.Add(new TractPropertyAccount
				{
					AccountNumber = "A2",
					Jurisdiction = new Jurisdiction
					{
						Id = 2,
						LegalAssistant = new LegalAssistant
						{
							Id = 2,
							Name = "Name2"
						}
					}
				});

				_tracts.Add(tract);
			}

			[Test][Retry(2)]
			public void Given_tracts_with_no_property_accounts()
			{
				Test.Given(_tracts)
					.When(Asked_to_get_legal_assistant)
					.With(Tracts_with_no_property_accounts)
					.Should(Return_null)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_tracts_with_property_accounts()
			{
				Test.Given(_tracts)
					.When(Asked_to_get_legal_assistant)
					.With(Tracts_with_property_accounts)
					.Should(Return_legal_assistant_from_the_first_jurisdiction)
					.Verify();
			}
		}

		[TestFixture]
		public class When_asked_to_get_Non_Mvba_Client_Attorneys
		{
			private List<NonMvbaAttorney> _attorneys;
			private Case _case;

			private void Asked_to_get_non_Mvba_Client_attorneys()
			{
				_attorneys = GetNonMvbaClientAttorneys.Get(_case).ToList();
			}

			private void External_attorneys()
			{
				_case = new Case();
				_case.Parties.Add(new Party
				{
					Name = "Party1",
					ExternalAttorney = new NonMvbaAttorney
					{
						BarNumber = "B1234",
						Name = "Name1"
					}
				});
				_case.Parties.Add(new Party
				{
					Name = "Party2",
					ExternalAttorney = new NonMvbaAttorney
					{
						BarNumber = "",
						Name = "Name2"
					}
				});
			}

			private void Return_valid_attorneys()
			{
				_attorneys.ForEach(x => x.IsValid());
			}

			[Test][Retry(2)]
			public void Given_a_Case_with_External_Attorneys()
			{
				External_attorneys();
				Asked_to_get_non_Mvba_Client_attorneys();
				Return_valid_attorneys();
			}
		}

		[TestFixture]
		public class When_asked_to_get_parties_for_setting
		{
			[SetUp]
			public void BeforeEachTest()
			{
				_case = new Case
				{
					Id = 2
				};
				_case.Parties.Add(new Party
				{
					Id = 1,
					PartyType = SuitCaseEntityType.Plaintiff,
					ClientType = ClientType.MvbaClient,
					Name = "Test1"
				});
				_case.Parties.Add(new Party
				{
					Id = 2,
					PartyType = SuitCaseEntityType.Plaintiff,
					ClientType = ClientType.NonMvbaClient,
					Name = "Test2"
				});
				_case.Parties.Add(new Party
				{
					Id = 3,
					PartyType = SuitCaseEntityType.Intervenor,
					ClientType = ClientType.MvbaClient,
					Name = "Test3"
				});
				_case.Parties.Add(new Party
				{
					Id = 4,
					PartyType = SuitCaseEntityType.Intervenor,
					ClientType = ClientType.NonMvbaClient,
					Name = "Test4"
				});
			}

			private Case _case;
			private IEnumerable<string> _result;

			private void Asked_to_get_parties_for_the_setting()
			{
				_result = GetPartiesForSetting.Get(_case);
			}

			private void Return_empty_list()
			{
				_result.Count().ShouldBeEqualTo(0);
			}

			private void Return_list_with_parties()
			{
				_result.Count().ShouldBeEqualTo(3);
				_result.Any(x => x.Contains("Test1")).ShouldBeFalse("client plaintiff");
				_result.Any(x => x.Contains("Test2")).ShouldBeTrue("non-client plaintiff");
				_result.Any(x => x.Contains("Test3")).ShouldBeTrue("client intervenor");
				_result.Any(x => x.Contains("Test4")).ShouldBeTrue("non-client intervenor");
			}

			[Test][Retry(2)]
			public void Given_the_judgment_type_is_court_cost_judgment()
			{
				_case.JudgmentType = JudgmentType.CourtCostsJudgment;
				Test.Given(_case)
					.When(Asked_to_get_parties_for_the_setting)
					.Should(Return_empty_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_the_judgment_type_is_judgment()
			{
				_case.JudgmentType = JudgmentType.Judgment;
				Test.Given(_case)
					.When(Asked_to_get_parties_for_the_setting)
					.Should(Return_list_with_parties)
					.Verify();
			}
		}


		[TestFixture]
		public class When_asked_to_get_valid_legal_documents : IntegrationTestBase
		{
			private const string AttachmentCode = "331";

			private static void CreateALegalDocumentForInitialAndSubsequentFilingSuitsAndTaxWarrants(Case @case, string code = AttachmentCode, bool codeShouldMatch = true)
			{
				const bool legalDocumentConfiguredForSuits = true;
				const bool legalDocumentConfiguredForTaxWarrants = true;
				var eFileTexasFilingType = EFileTexasFilingType.Both;

				CreateLegalDocumentConfiguration(@case, legalDocumentConfiguredForSuits, legalDocumentConfiguredForTaxWarrants, eFileTexasFilingType, codeShouldMatch, code);
			}

			private static void CreateALegalDocumentForInitialAndSubsequentFilingSuitsOnly(Case @case, string code = AttachmentCode, bool codeShouldMatch = true)
			{
				const bool legalDocumentConfiguredForSuits = true;
				const bool legalDocumentConfiguredForTaxWarrants = false;
				var eFileTexasFilingType = EFileTexasFilingType.Both;

				CreateLegalDocumentConfiguration(@case, legalDocumentConfiguredForSuits, legalDocumentConfiguredForTaxWarrants, eFileTexasFilingType, codeShouldMatch, code);
			}

			private static void CreateALegalDocumentForInitialAndSubsequentFilingTaxWarrantsOnly(Case @case, string code = AttachmentCode, bool codeShouldMatch = true)
			{
				const bool legalDocumentConfiguredForSuits = false;
				const bool legalDocumentConfiguredForTaxWarrants = true;
				var eFileTexasFilingType = EFileTexasFilingType.Both;

				CreateLegalDocumentConfiguration(@case, legalDocumentConfiguredForSuits, legalDocumentConfiguredForTaxWarrants, eFileTexasFilingType, codeShouldMatch, code);
			}

			private static void CreateALegalDocumentForInitialFilingSuitsAndTaxWarrants(Case @case, string code = AttachmentCode, bool codeShouldMatch = true)
			{
				const bool legalDocumentConfiguredForSuits = true;
				const bool legalDocumentConfiguredForTaxWarrants = true;
				var eFileTexasFilingType = EFileTexasFilingType.Initial;

				CreateLegalDocumentConfiguration(@case, legalDocumentConfiguredForSuits, legalDocumentConfiguredForTaxWarrants, eFileTexasFilingType, codeShouldMatch, code);
			}

			private static void CreateALegalDocumentForInitialFilingSuitsOnly(Case @case, string code = AttachmentCode, bool codeShouldMatch = true)
			{
				const bool legalDocumentConfiguredForSuits = true;
				const bool legalDocumentConfiguredForTaxWarrants = false;
				var eFileTexasFilingType = EFileTexasFilingType.Initial;

				CreateLegalDocumentConfiguration(@case, legalDocumentConfiguredForSuits, legalDocumentConfiguredForTaxWarrants, eFileTexasFilingType, codeShouldMatch, code);
			}

			private static void CreateALegalDocumentForInitialFilingTaxWarrantsOnly(Case @case, string code = AttachmentCode, bool codeShouldMatch = true)
			{
				const bool legalDocumentConfiguredForSuits = false;
				const bool legalDocumentConfiguredForTaxWarrants = true;
				var eFileTexasFilingType = EFileTexasFilingType.Initial;

				CreateLegalDocumentConfiguration(@case, legalDocumentConfiguredForSuits, legalDocumentConfiguredForTaxWarrants, eFileTexasFilingType, codeShouldMatch, code);
			}

			private static void CreateALegalDocumentForSubsequentFilingSuitsAndTaxWarrants(Case @case, string code = AttachmentCode, bool codeShouldMatch = true)
			{
				const bool legalDocumentConfiguredForSuits = true;
				const bool legalDocumentConfiguredForTaxWarrants = true;
				var eFileTexasFilingType = EFileTexasFilingType.Subsequent;

				CreateLegalDocumentConfiguration(@case, legalDocumentConfiguredForSuits, legalDocumentConfiguredForTaxWarrants, eFileTexasFilingType, codeShouldMatch, code);
			}

			private static void CreateALegalDocumentForSubsequentFilingSuitsOnly(Case @case, string code = AttachmentCode, bool codeShouldMatch = true)
			{
				const bool legalDocumentConfiguredForSuits = true;
				const bool legalDocumentConfiguredForTaxWarrants = false;
				var eFileTexasFilingType = EFileTexasFilingType.Subsequent;

				CreateLegalDocumentConfiguration(@case, legalDocumentConfiguredForSuits, legalDocumentConfiguredForTaxWarrants, eFileTexasFilingType, codeShouldMatch, code);
			}

			private static void CreateALegalDocumentForSubsequentFilingTaxWarrantsOnly(Case @case, string code = AttachmentCode, bool codeShouldMatch = true)
			{
				const bool legalDocumentConfiguredForSuits = false;
				const bool legalDocumentConfiguredForTaxWarrants = true;
				var eFileTexasFilingType = EFileTexasFilingType.Subsequent;

				CreateLegalDocumentConfiguration(@case, legalDocumentConfiguredForSuits, legalDocumentConfiguredForTaxWarrants, eFileTexasFilingType, codeShouldMatch, code);
			}

			private static Case CreateIntervention()
			{
				var @case = CreateSuit();
				@case.SuitType = SuitType.Intervention;
				return @case;
			}

			private static void CreateLegalDocumentConfiguration(Case @case, bool legalDocumentConfiguredForSuits, bool legalDocumentConfiguredForTaxWarrants, EFileTexasFilingType filingType, bool codeShouldMatch, string code)
			{
				var configuration = new EFileTexasFilingCodeConfiguration
				{
					Name = "Wanted",
					County = @case.FilingCounty,
					LegalDocument = new LegalDocument
					{
						IsSuitCaseType = legalDocumentConfiguredForSuits,
						IsTaxWarrantCaseType = legalDocumentConfiguredForTaxWarrants,
						FilingType = filingType
					}
				};
				var component = new EFileTexasFilingComponentConfiguration
				{
					Code = codeShouldMatch ? code : ""
				};
				configuration.EFileTexasFilingComponents.Add(component);
                @case.FilingCourt?.EFileTexasFilingCodeConfigurations.Add(configuration);
				@case.FilingCounty?.EFileTexasFilingCodeConfigurations.Add(configuration);
			}

			private static Case CreateSuit()
			{
				var @case = new Case
				{
					SuitType = SuitType.Suit,
					FilingCounty = new County
					{
						Name = "bob"
					}
				};
				return @case;
			}

			private static Case CreateTaxWarrant()
			{
				var @case = CreateSuit();
				@case.SuitType = SuitType.TaxWarrant;
				return @case;
			}

			private static void MakeItLookFiled(Case @case)
			{
				@case.CauseNumber = "abc123";
				@case.FileDate = new DateTime(2014, 4, 15);
				@case.FilingCourt = new StateCourt
				{
					CourtNumber = "5"
				};
			}

			[Test][Retry(2)]
			public void Given_a_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_both_Suits_and_Tax_Warrants__Should_display_the_legal_document()
			{
				var @case = CreateIntervention();

				MakeItLookFiled(@case);
				CreateALegalDocumentForInitialAndSubsequentFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_both_Suits_and_Tax_Warrants_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateIntervention();

				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsAndTaxWarrants(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Suits_only__Should_display_the_legal_document()
			{
				var @case = CreateIntervention();
				MakeItLookFiled(@case);
				CreateALegalDocumentForInitialAndSubsequentFilingSuitsOnly(@case);

				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Suits_only_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateIntervention();
				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsOnly(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Tax_Warrants_only__Should_not_display_the_legal_document()
			{
				var @case = CreateIntervention();
				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialAndSubsequentFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_filings_in_both_Suits_and_Tax_Warrants__Should_not_display_the_legal_document()
			{
				var @case = CreateIntervention();

				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_filings_in_Suits_only__Should_not_display_the_legal_document()
			{
				var @case = CreateIntervention();
				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialFilingSuitsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_filings_in_Tax_Warrants_only__Should_not_display_the_legal_document()
			{
				var @case = CreateIntervention();

				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Intervention__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_both_Suits_and_Tax_Warrants__Should_display_the_legal_document()
			{
				var @case = CreateIntervention();

				MakeItLookFiled(@case);

				CreateALegalDocumentForSubsequentFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Intervention__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_both_Suits_and_Tax_Warrants_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateIntervention();

				MakeItLookFiled(@case);

				CreateALegalDocumentForSubsequentFilingSuitsAndTaxWarrants(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Intervention__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_Suits_only__Should_display_the_legal_document()
			{
				var @case = CreateIntervention();
				MakeItLookFiled(@case);

				CreateALegalDocumentForSubsequentFilingSuitsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Intervention__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_Suits_only_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateIntervention();
				MakeItLookFiled(@case);

				CreateALegalDocumentForSubsequentFilingSuitsOnly(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Intervention__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_Tax_Warrants_only__Should_not_display_the_legal_document()
			{
				var @case = CreateIntervention();
				MakeItLookFiled(@case);

				CreateALegalDocumentForSubsequentFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_both_Suits_and_Tax_Warrants__Should_display_the_legal_document()
			{
				var @case = CreateSuit();

				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_both_Suits_and_Tax_Warrants_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateSuit();

				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsAndTaxWarrants(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Suits_only__Should_display_the_legal_document()
			{
				var @case = CreateSuit();
				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Suits_only_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateSuit();
				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsOnly(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Tax_Warrants_only__Should_not_display_the_legal_document()
			{
				var @case = CreateSuit();
				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialAndSubsequentFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_filings_in_both_Suits_and_Tax_Warrants__Should_not_display_the_legal_document()
			{
				var @case = CreateSuit();

				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_filings_in_Suits_only__Should_not_display_the_legal_document()
			{
				var @case = CreateSuit();
				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialFilingSuitsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_filings_in_Tax_Warrants_only__Should_not_display_the_legal_document()
			{
				var @case = CreateSuit();

				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Suit__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_both_Suits_and_Tax_Warrants__Should_display_the_legal_document()
			{
				var @case = CreateSuit();

				MakeItLookFiled(@case);

				CreateALegalDocumentForSubsequentFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Suit__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_both_Suits_and_Tax_Warrants_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateSuit();

				MakeItLookFiled(@case);

				CreateALegalDocumentForSubsequentFilingSuitsAndTaxWarrants(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Suit__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_Suits_only__Should_display_the_legal_document()
			{
				var @case = CreateSuit();
				MakeItLookFiled(@case);

				CreateALegalDocumentForSubsequentFilingSuitsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Suit__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_Suits_only_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateSuit();
				MakeItLookFiled(@case);

				CreateALegalDocumentForSubsequentFilingSuitsOnly(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Suit__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_Tax_Warrants_only__Should_not_display_the_legal_document()
			{
				var @case = CreateSuit();
				MakeItLookFiled(@case);

				CreateALegalDocumentForSubsequentFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_both_Suits_and_Tax_Warrants__Should_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_both_Suits_and_Tax_Warrants_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsAndTaxWarrants(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Suits_only__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();
				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Tax_Warrants_only__Should_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();
				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialAndSubsequentFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Tax_Warrants_only_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();
				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialAndSubsequentFilingTaxWarrantsOnly(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_filings_in_both_Suits_and_Tax_Warrants__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_filings_in_Suits_only__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialFilingSuitsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_filings_in_Tax_Warrants_only__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();
				MakeItLookFiled(@case);

				CreateALegalDocumentForInitialFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_both_Suits_and_Tax_Warrants__Should_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				MakeItLookFiled(@case);

				CreateALegalDocumentForSubsequentFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_both_Suits_and_Tax_Warrants_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				MakeItLookFiled(@case);

				CreateALegalDocumentForSubsequentFilingSuitsAndTaxWarrants(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_Suits_only__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();
				MakeItLookFiled(@case);

				CreateALegalDocumentForSubsequentFilingSuitsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_Tax_Warrants_only__Should_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();
				MakeItLookFiled(@case);

				CreateALegalDocumentForSubsequentFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_Tax_Warrants_only_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();
				MakeItLookFiled(@case);

				CreateALegalDocumentForSubsequentFilingTaxWarrantsOnly(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_both_Suits_and_Tax_Warrants__Should_display_the_legal_document()
			{
				var @case = CreateIntervention();

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_both_Suits_and_Tax_Warrants_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateIntervention();

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsAndTaxWarrants(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Suits_only__Should_display_the_legal_document()
			{
				var @case = CreateIntervention();

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Suits_only_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateIntervention();

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsOnly(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Tax_Warrants_only__Should_not_display_the_legal_document()
			{
				var @case = CreateIntervention();

				CreateALegalDocumentForInitialAndSubsequentFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_filings_in_both_Suits_and_Tax_Warrants__Should_display_the_legal_document()
			{
				var @case = CreateIntervention();

				CreateALegalDocumentForInitialFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_filings_in_both_Suits_and_Tax_Warrants_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateIntervention();

				CreateALegalDocumentForInitialFilingSuitsAndTaxWarrants(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_filings_in_Suits_only__Should_display_the_legal_document()
			{
				var @case = CreateIntervention();

				CreateALegalDocumentForInitialFilingSuitsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_filings_in_Suits_only_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateIntervention();

				CreateALegalDocumentForInitialFilingSuitsOnly(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Intervention__and_a_legal_document_has_been_defined_for_Initial_filings_in_Tax_Warrants_only__Should_display_the_legal_document()
			{
				var @case = CreateIntervention();

				CreateALegalDocumentForInitialFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Intervention__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_both_Suits_and_Tax_Warrants__Should_not_display_the_legal_document()
			{
				var @case = CreateIntervention();

				CreateALegalDocumentForSubsequentFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Intervention__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_Suits_only__Should_not_display_the_legal_document()
			{
				var @case = CreateIntervention();

				CreateALegalDocumentForSubsequentFilingSuitsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Intervention__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_Tax_Warrants_only__Should_not_display_the_legal_document()
			{
				var @case = CreateIntervention();

				CreateALegalDocumentForSubsequentFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_both_Suits_and_Tax_Warrants__Should_display_the_legal_document()
			{
				var @case = CreateSuit();

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_both_Suits_and_Tax_Warrants_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateSuit();

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsAndTaxWarrants(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Suits_only__Should_display_the_legal_document()
			{
				var @case = CreateSuit();

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Suits_only_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateSuit();

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsOnly(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Tax_Warrants_only__Should_not_display_the_legal_document()
			{
				var @case = CreateSuit();

				CreateALegalDocumentForInitialAndSubsequentFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_filings_in_both_Suits_and_Tax_Warrants__Should_display_the_legal_document()
			{
				var @case = CreateSuit();

				CreateALegalDocumentForInitialFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_filings_in_both_Suits_and_Tax_Warrants_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateSuit();

				CreateALegalDocumentForInitialFilingSuitsAndTaxWarrants(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_filings_in_Suits_only__Should_display_the_legal_document()
			{
				var @case = CreateSuit();

				CreateALegalDocumentForInitialFilingSuitsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_filings_in_Suits_only_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateSuit();

				CreateALegalDocumentForInitialFilingSuitsOnly(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Suit__and_a_legal_document_has_been_defined_for_Initial_filings_in_Tax_Warrants_only__Should_not_display_the_legal_document()
			{
				var @case = CreateSuit();

				CreateALegalDocumentForInitialFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Suit__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_both_Suits_and_Tax_Warrants__Should_display_the_legal_document()
			{
				var @case = CreateSuit();

				CreateALegalDocumentForSubsequentFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Suit__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_Suits_only__Should_not_display_the_legal_document()
			{
				var @case = CreateSuit();

				CreateALegalDocumentForSubsequentFilingSuitsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Suit__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_Tax_Warrants_only__Should_not_display_the_legal_document()
			{
				var @case = CreateSuit();

				CreateALegalDocumentForSubsequentFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_both_Suits_and_Tax_Warrants__Should_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_both_Suits_and_Tax_Warrants_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsAndTaxWarrants(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Suits_only__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				CreateALegalDocumentForInitialAndSubsequentFilingSuitsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Tax_Warrants_only__Should_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				CreateALegalDocumentForInitialAndSubsequentFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_and_Subsequent_filings_in_Tax_Warrants_only_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				CreateALegalDocumentForInitialAndSubsequentFilingTaxWarrantsOnly(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_filings_in_both_Suits_and_Tax_Warrants__Should_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				CreateALegalDocumentForInitialFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_filings_in_both_Suits_and_Tax_Warrants_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				CreateALegalDocumentForInitialFilingSuitsAndTaxWarrants(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_filings_in_Suits_only__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				CreateALegalDocumentForInitialFilingSuitsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_filings_in_Tax_Warrants_only__Should_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				CreateALegalDocumentForInitialFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeTrue();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Initial_filings_in_Tax_Warrants_only_but_the_code_is_different__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				CreateALegalDocumentForInitialFilingTaxWarrantsOnly(@case, null, false);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_both_Suits_and_Tax_Warrants__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				CreateALegalDocumentForSubsequentFilingSuitsAndTaxWarrants(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_Suits_only__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				CreateALegalDocumentForSubsequentFilingSuitsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}

			[Test][Retry(2)]
			public void Given_a_non_filed_Tax_Warrant__and_a_legal_document_has_been_defined_for_Subsequent_filings_in_Tax_Warrants_only__Should_not_display_the_legal_document()
			{
				var @case = CreateTaxWarrant();

				CreateALegalDocumentForSubsequentFilingTaxWarrantsOnly(@case);
				var result = GetValidLegalDocuments.Get(@case, AttachmentCode);
				result.Any().ShouldBeFalse();
			}
		}
	}
}
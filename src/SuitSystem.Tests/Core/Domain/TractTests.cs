using System;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain
{
	[UsedImplicitly]
	public class TractTests
	{
		[TestFixture]
		public class When_asked_for_ActiveTractPropertyAccounts
		{
			[Test][Retry(2)]
			public void Given_a_tract_has_both_active_and_inactive_TractPropertyAccounts__should_only_return_the_active_ones()
			{
				var tract = new Tract();
				tract.TractPropertyAccounts.Add(new TractPropertyAccount
				                                {
					                                AccountNumber = "a"
				                                });
				tract.TractPropertyAccounts.Add(new TractPropertyAccount
				                                {
					                                AccountNumber = "b",
					                                Inactive = true
				                                });
				tract.TractPropertyAccounts.Add(new TractPropertyAccount
				                                {
					                                AccountNumber = "c"
				                                });
				var activeAccountNumbers = TractPropertyAccountFilter.Active.GetFrom(tract).Select(x => x.AccountNumber).ToList();
				activeAccountNumbers.ShouldContainAll(new[] { "a", "c" });
				activeAccountNumbers.Contains("b").ShouldBeFalse();
			}
		}

		[TestFixture]
		public class When_asked_for_its_TractNumber
		{
			private Case _case;
			private int _expected;
			private int _result;
			private Tract _tract;

			[SetUp]
			public void BeforeEachTest()
			{
				_tract = NewTestObject.Tract();
				_case = new Case();
			}

			[Test][Retry(2)]
			public void Given_case_has_multiple_tracts_and_this_is_first_tract()
			{
				Test.Given(_tract)
					.When(Asked_for_its_DisplayOrderNumber)
					.With(A_Case_that_has_multiple_tracts_and_this_tract_is_first)
					.Should(Get_the_correct_value)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_case_has_multiple_tracts_and_this_is_not_first_tract()
			{
				Test.Given(_tract)
					.When(Asked_for_its_DisplayOrderNumber)
					.With(A_Case_that_has_multiple_tracts_and_this_tract_is_not_first)
					.Should(Get_the_correct_value)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_case_has_no_tracts()
			{
				Test.Given(_tract)
					.When(Asked_for_its_DisplayOrderNumber)
					.With(Case_has_no_tracts)
					.Should(Get_the_correct_value)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_it_is_the_only_Tract()
			{
				Test.Given(_tract)
					.When(Asked_for_its_DisplayOrderNumber)
					.With(It_being_the_only_tract)
					.Should(Get_the_correct_value)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_its_Case_is_null()
			{
				Test.Given(_tract)
					.When(Asked_for_its_DisplayOrderNumber)
					.With(A_null_Case)
					.Should(Get_the_correct_value)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_tract_has_tract_number_and_no_other_tract_has_that_number()
			{
				Test.Given(_tract)
					.When(Asked_for_its_DisplayOrderNumber)
					.With(Tract_has_tract_number_and_no_other_tract_has_that_number)
					.Should(Get_the_correct_value)
					.Verify();
			}

			private void A_Case_that_has_multiple_tracts_and_this_tract_is_first()
			{
				_tract.Case = _case;
				_case.Tracts.Add(_tract);
				_case.Tracts.Add(NewTestObject.Tract());

				_expected = 1;
			}

			private void A_Case_that_has_multiple_tracts_and_this_tract_is_not_first()
			{
				_tract.Case = _case;
				_case.Tracts.Add(NewTestObject.Tract());
				_case.Tracts.Add(_tract);

				_expected = 2;
			}

			private void A_null_Case()
			{
				_tract.Case = null;
				_expected = 0;
			}

			private void Asked_for_its_DisplayOrderNumber()
			{
				_result = _tract.DisplayOrderNumber;
			}

			private void Case_has_no_tracts()
			{
				_tract.Case = _case;

				_expected = 0;
			}

			private void Get_the_correct_value()
			{
				_result.ShouldBeEqualTo(_expected);
			}

			private void It_being_the_only_tract()
			{
				_tract.Case = _case;
				_case.Tracts.Add(_tract);

				_expected = 1;
			}

			private void Tract_has_tract_number_and_no_other_tract_has_that_number()
			{
				_tract.DisplayOrderNumber = 2;
				_expected = 2;
			}
		}

		[TestFixture]
		public class When_asked_to_add_a_Defendant
		{
			private Defendant _defendant;
			private int _preCallDefendantCount;
			private Tract _tract;

			[SetUp]
			public void BeforeEachTest()
			{
				_tract = NewTestObject.Tract();
			}

			[Test][Retry(2)]
			public void Given_a_Defendant_that_is_already_in_the_Defendants_list()
			{
				Test.Verify(
					with_a_non_null_Defendant,
					with_any_non_default_natural_keys,
					with_a_Defendant_that_is_already_in_the_Defendants_list,
					when_asked_to_add_a_Defendant,
					should_not_add_the_Defendant_to_the_Defendants_list
					);
			}

			[Test][Retry(2)]
			public void Given_a_Defendant_with_default_natural_keys()
			{
				Test.Verify(
					with_a_Defendant_that_has_default_natural_key_values,
					when_asked_to_add_a_Defendant,
					should_not_add_the_Defendant_to_the_Defendants_list
					);
			}

			[Test][Retry(2)]
			public void Given_a_non_null_Defendant_that_is_not_already_in_the_Defendants_list()
			{
				Test.Verify(
					with_a_non_null_Defendant,
					with_any_non_default_natural_keys,
					when_asked_to_add_a_Defendant,
					should_add_the_Defendant_to_the_Defendants_list
					);
			}

			[Test][Retry(2)]
			public void Given_a_null_Defendant()
			{
				Test.Verify(
					with_a_null_Defendant,
					when_asked_to_add_a_Defendant,
					should_not_add_the_Defendant_to_the_Defendants_list
					);
			}

			private void should_add_the_Defendant_to_the_Defendants_list()
			{
				_tract.Defendants.Count.ShouldBeEqualTo(1 + _preCallDefendantCount);
			}

			private void should_not_add_the_Defendant_to_the_Defendants_list()
			{
				_tract.Defendants.Count.ShouldBeEqualTo(_preCallDefendantCount);
			}

			private void when_asked_to_add_a_Defendant()
			{
				_preCallDefendantCount = _tract.Defendants.Count;
				_tract.Defendants.Add(_defendant);
			}

			private void with_a_Defendant_that_has_default_natural_key_values()
			{
				_defendant = new Defendant();
			}

			private void with_a_Defendant_that_is_already_in_the_Defendants_list()
			{
				_tract.Defendants.Add(_defendant);
				_tract.Defendants.Count.ShouldBeGreaterThan(0);
			}

			private void with_a_non_null_Defendant()
			{
				_defendant = new Defendant();
			}

			private void with_a_null_Defendant()
			{
				_defendant = null;
			}

			private void with_any_non_default_natural_keys()
			{
				_defendant.Name = "Bobby";
			}
		}

		[TestFixture]
		public class When_asked_to_add_a_tract_property_account
		{
			private int _preCallTractPropertyAccountCount;
			private Tract _tract;
			private TractPropertyAccount _tractPropertyAccount;

			[SetUp]
			public void BeforeEachTest()
			{
				_tract = NewTestObject.Tract();
			}

			[Test][Retry(2)]
			public void Given_a_non_null_tract_property_account_with_a_non_default_key_value()
			{
				Test.Given(_tract)
					.When(Adding_a_tract_property_account)
					.With(A_non_null_tract_property_account)
					.With(A_non_default_key_value)
					.Should(Add_the_tract_property_account_to_the_tract_property_account_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_tract_property_account()
			{
				Test.Given(_tract)
					.When(Adding_a_tract_property_account)
					.With(A_null_tract_property_account)
					.Should(Not_add_the_tract_property_account_to_the_tract_property_account_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_tract_property_account_that_has_default_natural_key_values()
			{
				Test.Given(_tract)
					.When(Adding_a_tract_property_account)
					.With(A_non_null_tract_property_account)
					.With(The_tract_property_account_that_has_default_natural_key_values)
					.Should(Not_add_the_tract_property_account_to_the_tract_property_account_list)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_tract_property_account_that_is_already_in_the_tract_property_account_list()
			{
				Test.Given(_tract)
					.When(Adding_a_tract_property_account)
					.With(A_non_null_tract_property_account)
					.With(A_non_default_key_value)
					.With(The_tract_property_account_already_in_the_tract_property_account_list)
					.Should(Not_add_the_tract_property_account_to_the_tract_property_account_list)
					.Verify();
			}

			private void A_non_default_key_value()
			{
				_tractPropertyAccount.AccountNumber = "1232123";
			}

			private void A_non_null_tract_property_account()
			{
				_tractPropertyAccount = NewTestObject.TractPropertyAccount();
			}

			private void A_null_tract_property_account()
			{
				_tractPropertyAccount = null;
			}

			private void Add_the_tract_property_account_to_the_tract_property_account_list()
			{
				_tract.TractPropertyAccounts.Count.ShouldBeEqualTo(_preCallTractPropertyAccountCount + 1);
			}

			private void Adding_a_tract_property_account()
			{
				_preCallTractPropertyAccountCount = _tract.TractPropertyAccounts.Count;
				_tract.TractPropertyAccounts.Add(_tractPropertyAccount);
			}

			private void Not_add_the_tract_property_account_to_the_tract_property_account_list()
			{
				_tract.TractPropertyAccounts.Count.ShouldBeEqualTo(_preCallTractPropertyAccountCount);
			}

			private void The_tract_property_account_already_in_the_tract_property_account_list()
			{
				_tract.TractPropertyAccounts.Add(_tractPropertyAccount);
				_tract.TractPropertyAccounts.Count.ShouldBeEqualTo(1);
			}

			private void The_tract_property_account_that_has_default_natural_key_values()
			{
				var keys = _tractPropertyAccount.GetNaturalKeys();
				foreach (var propertyInfo in keys)
				{
					object instance = null;
					if (propertyInfo.PropertyType.IsValueType)
					{
						instance = Activator.CreateInstance(propertyInfo.PropertyType);
					}
					propertyInfo.SetValue(_tractPropertyAccount, instance, null);
				}
			}
		}
	}
}
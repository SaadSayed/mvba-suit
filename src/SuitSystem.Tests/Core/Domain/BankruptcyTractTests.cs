using System;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;

namespace SuitSystem.Tests.Core.Domain
{
	[UsedImplicitly]
	public class BankruptcyTractTests
	{
		[TestFixture]
		public class When_asked_for_its_TractNumber
		{
			private BankruptcyCase _case;
			private int _expected;
			private int _result;
			private BankruptcyTract _tract;

			[SetUp]
			public void BeforeEachTest()
			{
				_tract = NewTestObject.BankruptcyTract();
				_case = new BankruptcyCase();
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
				_tract.BankruptcyCase = _case;
				_case.BankruptcyTracts.Add(_tract);
				_case.BankruptcyTracts.Add(NewTestObject.BankruptcyTract());

				_expected = 1;
			}

			private void A_Case_that_has_multiple_tracts_and_this_tract_is_not_first()
			{
				_tract.BankruptcyCase = _case;
				_case.BankruptcyTracts.Add(NewTestObject.BankruptcyTract());
				_case.BankruptcyTracts.Add(_tract);

				_expected = 2;
			}

			private void A_null_Case()
			{
                // ReSharper disable once AssignNullToNotNullAttribute
                _tract.BankruptcyCase = null;
				_expected = 0;
			}

			private void Asked_for_its_DisplayOrderNumber()
			{
				_result = _tract.DisplayOrderNumber;
			}

			private void Case_has_no_tracts()
			{
				_tract.BankruptcyCase = _case;

				_expected = 0;
			}

			private void Get_the_correct_value()
			{
				_result.ShouldBeEqualTo(_expected);
			}

			private void It_being_the_only_tract()
			{
				_tract.BankruptcyCase = _case;
				_case.BankruptcyTracts.Add(_tract);

				_expected = 1;
			}

			private void Tract_has_tract_number_and_no_other_tract_has_that_number()
			{
				_tract.DisplayOrderNumber = 2;
				_expected = 2;
			}
		}

		[TestFixture]
		public class When_asked_to_add_a_tract_property_account
		{
			private int _preCallTractPropertyAccountCount;
			private BankruptcyTract _tract;
			private BankruptcyPropertyAccount _propertyAccount;

			[SetUp]
			public void BeforeEachTest()
			{
				_tract = NewTestObject.BankruptcyTract();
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
				_propertyAccount.AccountNumber = "1232123";
			}

			private void A_non_null_tract_property_account()
			{
				_propertyAccount = NewTestObject.BankruptcyPropertyAccount();
			}

			private void A_null_tract_property_account()
			{
				_propertyAccount = null;
			}

			private void Add_the_tract_property_account_to_the_tract_property_account_list()
			{
				_tract.BankruptcyPropertyAccounts.Count.ShouldBeEqualTo(_preCallTractPropertyAccountCount + 1);
			}

			private void Adding_a_tract_property_account()
			{
				_preCallTractPropertyAccountCount = _tract.BankruptcyPropertyAccounts.Count;
				_tract.BankruptcyPropertyAccounts.Add(_propertyAccount);
			}

			private void Not_add_the_tract_property_account_to_the_tract_property_account_list()
			{
				_tract.BankruptcyPropertyAccounts.Count.ShouldBeEqualTo(_preCallTractPropertyAccountCount);
			}

			private void The_tract_property_account_already_in_the_tract_property_account_list()
			{
				_tract.BankruptcyPropertyAccounts.Add(_propertyAccount);
				_tract.BankruptcyPropertyAccounts.Count.ShouldBeEqualTo(1);
			}

			private void The_tract_property_account_that_has_default_natural_key_values()
			{
				var keys = _propertyAccount.GetNaturalKeys();
				foreach (var propertyInfo in keys)
				{
					object instance = null;
					if (propertyInfo.PropertyType.IsValueType)
					{
						instance = Activator.CreateInstance(propertyInfo.PropertyType);
					}
					propertyInfo.SetValue(_propertyAccount, instance, null);
				}
			}
		}
	}
}
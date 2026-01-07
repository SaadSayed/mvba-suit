using System.Collections.Generic;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;

namespace SuitSystem.Tests.Core.Domain.Converters
{
	[UsedImplicitly]
	public class BankruptcyPropertyAccountServiceTests
	{
		[TestFixture]
		public class When_asked_to_get_an_account_number_for_a_tract
		{
			private const string PropertyAccount1 = "A0001";
			private const string PropertyAccount2 = "A0002";
			private const string PropertyAccount3 = "A0003";
			private const string PropertyAccount4 = "A0004";
			private string _accountNumber;
			private List<BankruptcyPropertyAccount> _tractPropertyAccounts;
			private GetBankruptcyPropertyAccountNumbersForDisplay _bankruptcyPropertyAccountService;

			[SetUp]
			public void BeforeEachTest()
			{
				_bankruptcyPropertyAccountService = new GetBankruptcyPropertyAccountNumbersForDisplay();
			}

			[Test][Retry(2)]
			public void Given_multiple_property_accounts_and_empty_tract_account_number()
			{
				Test.Given(_bankruptcyPropertyAccountService)
					.When(Asked_to_get_the_account_number)
					.With(Multiple_property_accounts_and_empty_tract_account_number)
					.Should(Return_property_account_numbers_separated_by_slash)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_multiple_property_accounts_that_have_same_account_numbers()
			{
				Test.Given(_bankruptcyPropertyAccountService)
					.When(Asked_to_get_the_account_number)
					.With(Multiple_property_accounts_that_have_same_account_numbers)
					.Should(Return_distinct_property_account_numbers_separated_by_slash)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_no_property_accounts_and_empty_tract_account_number()
			{
				Test.Given(_bankruptcyPropertyAccountService)
					.When(Asked_to_get_the_account_number)
					.With(No_property_accounts_and_empty_tract_account_number)
					.Should(Return_an_empty_account_number)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_one_property_account_and_empty_tract_account_number()
			{
				Test.Given(_bankruptcyPropertyAccountService)
					.When(Asked_to_get_the_account_number)
					.With(One_property_account_and_empty_tract_account_number)
					.Should(Return_the_property_account_number)
					.Verify();
			}

			private void AddPropertyAccount(string accountNumber)
			{
				var tractPropertyAccount = NewTestObject.BankruptcyPropertyAccount(x => x.AccountNumber = accountNumber);
				_tractPropertyAccounts.Add(tractPropertyAccount);
			}

			private void Asked_to_get_the_account_number()
			{
				_accountNumber = GetBankruptcyPropertyAccountNumbersForDisplay.Get(_tractPropertyAccounts);
			}

			private void Multiple_property_accounts_and_empty_tract_account_number()
			{
				_tractPropertyAccounts = new List<BankruptcyPropertyAccount>();

				AddPropertyAccount(PropertyAccount1);
				AddPropertyAccount(PropertyAccount2);
				AddPropertyAccount(PropertyAccount3);
				AddPropertyAccount(PropertyAccount4);
			}

			private void Multiple_property_accounts_that_have_same_account_numbers()
			{
				_tractPropertyAccounts = new List<BankruptcyPropertyAccount>();

				AddPropertyAccount(PropertyAccount1);
				AddPropertyAccount(PropertyAccount1);
				AddPropertyAccount(PropertyAccount2);
				AddPropertyAccount(PropertyAccount2);
			}

			private void No_property_accounts_and_empty_tract_account_number()
			{
				_tractPropertyAccounts = new List<BankruptcyPropertyAccount>();
			}

			private void One_property_account_and_empty_tract_account_number()
			{
				_tractPropertyAccounts = new List<BankruptcyPropertyAccount>();
				AddPropertyAccount(PropertyAccount1);
			}

			private void Return_an_empty_account_number()
			{
				_accountNumber.ShouldBeEqualTo("");
			}

			private void Return_distinct_property_account_numbers_separated_by_slash()
			{
				_accountNumber.ShouldBeEqualTo($"{PropertyAccount1}/{PropertyAccount2}");
			}

			private void Return_property_account_numbers_separated_by_slash()
			{
				_accountNumber.ShouldBeEqualTo($"{PropertyAccount1}/{PropertyAccount2}/{PropertyAccount3}/{PropertyAccount4}");
			}

			private void Return_the_property_account_number()
			{
				_accountNumber.ShouldBeEqualTo(PropertyAccount1);
			}
		}
 
	}
}
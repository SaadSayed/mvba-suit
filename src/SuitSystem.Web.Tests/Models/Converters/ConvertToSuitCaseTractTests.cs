using System;
using System.Collections.Generic;
using System.Diagnostics;

using FluentAssert;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using MvbaMapper;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Web.Tests.Models.Converters
{
	[UsedImplicitly]
	public class ConvertToSuitCaseTractTests
	{
		[TestFixture]
		public class When_asked_to_convert_TractModel_to_Tract : SubcutaneousIntegrationTestBase
		{
			private Address _address;

			private ConvertToSuitCaseTract _converter;
			private Tract _expectedConvertResult;
			private Tract _result;
			private CreateSuitCaseTract.Request _source;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_address = new Address();

				_source = new CreateSuitCaseTract.Request(new Case{Id = 1},
                    " an123 ",
                    "Book 5 Page 20" + Environment.NewLine,
                    "Charlie Brown" + Environment.NewLine,
                    "Description" + Environment.NewLine,
                    25000.00m,
                    new DropDownListRequestModelHavingSelectedValueWithKey
                    {
                        SelectedValue = GetPropertyAccountTypesDropDownList.GetItem(PropertyAccountType.Personal)
                    },
                    new List<SelectedValueWithIdAndSelected>(),
                    new MobileHomeLienRequestModel(),
                    new NonMvbaClientTractAngularModel(),
                    null,
                     new AddressRequestModel());

				_converter = IoCUtility.GetInstance<ConvertToSuitCaseTract>();
			}


			[Test][Retry(2)]
			public void Given_a_TractModel()
			{
				Test.Given(_converter)
					.When(Convert_is_called)
					.With(TractModel_as_source)
					.Should(Map_the_values)
					.Verify();
			}

			private void Convert_is_called()
			{
				_result = _converter.Convert(_source, _expectedConvertResult);
			}

			private void Map_the_values()
			{
				var mapperTester = new MappingTester<Tract>();
				var mapResult = mapperTester.Verify(_result, _expectedConvertResult);
				mapResult.IsValid.ShouldBeTrue(mapResult.ToString());
			}

			private void TractModel_as_source()
			{
                Debug.Assert(_source.PropertyType.SelectedValue != null, "_source.PropertyType.SelectedValue != null");
                _expectedConvertResult = new Tract
				                         {
					                         AccountNumber = _source.AccountNumber.Trim(),
					                         AssessedName = _source.AssessedName.Trim(),
					                         DeedReference = _source.DeedReference.Trim(),
					                         LegalDescription = _source.LegalDescription.Trim(),
                                             AccountType = NamedConstant<PropertyAccountType>.GetFor(_source.PropertyType.SelectedValue.Key),
					                         MarketValue = _source.MarketValue.GetValueOrDefault(),
					                         SitusAddress = _address,
					                         Case = _source.Case,
					                         DisplayOrderNumber = 2
				                         };
				new List<TractPropertyAccount>().ForEach(_expectedConvertResult.TractPropertyAccounts.Add);
			}
		}

		[TestFixture]
		public class When_asked_to_create_a_tract_from_tract_property_accounts : SubcutaneousIntegrationTestBase
		{
			private ConvertToSuitCaseTract _converter;
			private Tract _expected;
			private Tract _result;
			private List<TractPropertyAccount> _tractPropertyAccounts;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_converter = IoCUtility.GetInstance<ConvertToSuitCaseTract>();
			}

			[Test][Retry(2)]
			public void Given_a_valid_list_of_tract_property_accounts()
			{
				Test.Given(_converter)
					.When(Asked_to_get_a_tract)
					.With(Valid_list_of_tractPropertyAccounts)
					.Should(Map_tract_values)
					.Should(Return_tract_with_tract_property_accounts)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_an_empty_list_of_tract_property_accounts()
			{
				Test.Given(_converter)
					.When(Asked_to_get_a_tract)
					.With(Empty_list_of_tractPropertyAccounts)
					.Should(Return_empty_tract)
					.Verify();
			}

			private void Asked_to_get_a_tract()
			{
				_result = _converter.Convert(_tractPropertyAccounts);
			}

			private void Empty_list_of_tractPropertyAccounts()
			{
				_tractPropertyAccounts = new List<TractPropertyAccount>();
			}

			private void Map_tract_values()
			{
				var mapperTester = new MappingTester<Tract>();
				var result = mapperTester.Verify(_result, _expected);
				result.IsValid.ShouldBeTrue(result.ToString());
			}

			private void Return_empty_tract()
			{
				_result.AccountNumber.ShouldBeNull();
			}

			private void Return_tract_with_tract_property_accounts()
			{
				_result.TractPropertyAccounts.Count.ShouldBeEqualTo(_tractPropertyAccounts.Count);
				_result.TractPropertyAccounts.ForEach(x => _tractPropertyAccounts.Contains(x).ShouldBeTrue());
			}

			private void Valid_list_of_tractPropertyAccounts()
			{
				_tractPropertyAccounts = new List<TractPropertyAccount>
				                         {
					                         new TractPropertyAccount
					                         {
						                         AccountNumber = "A00001",
						                         AssessedName = "Joe Bob",
						                         DeedReference = "Bk 6 P 23",
						                         Id = 6,
						                         LegalDescription = "Route 6 Box 9",
						                         SitusAddress = new Address
						                                        {
							                                        City = "Round Rock"
						                                        }
					                         },
					                         new TractPropertyAccount
					                         {
						                         AccountNumber = "A00002",
						                         AssessedName = "John Bobby",
						                         DeedReference = "Bk1234",
						                         Id = 7,
						                         LegalDescription = "Box 10",
						                         SitusAddress = new Address
						                                        {
							                                        City = "Austin"
						                                        }
					                         }
				                         };

				_expected = new Tract
				            {
					            AccountNumber = IoCUtility.GetInstance<IMediator>().Send(new GetDisplayAccountNumberForMultipleTractPropertyAccounts.Request(_tractPropertyAccounts)).Result,
					            AssessedName = _tractPropertyAccounts[0].AssessedName,
					            DeedReference = _tractPropertyAccounts[0].DeedReference,
					            Id = 0,
					            LegalDescription = _tractPropertyAccounts[0].LegalDescription,
					            SitusAddress = _tractPropertyAccounts[0].SitusAddress
				            };
				_tractPropertyAccounts.ForEach(_expected.TractPropertyAccounts.Add);
			}
		}

		[TestFixture]
		public class When_asked_to_get_an_account_number_for_a_tract : SubcutaneousIntegrationTestBase
		{
			private const string PropertyAccount1 = "A0001";
			private const string PropertyAccount2 = "A0002";
			private const string PropertyAccount3 = "A0003";
			private const string PropertyAccount4 = "A0004";
			private string _accountNumber;
			private ConvertToSuitCaseTract _toSuitCaseTractConverter;
			private List<TractPropertyAccount> _tractPropertyAccounts;

			protected override void Before_Each_Test()
			{
				base.Before_Each_Test();
				_toSuitCaseTractConverter = IoCUtility.GetInstance<ConvertToSuitCaseTract>();
			}

			[Test][Retry(2)]
			public void Given_multiple_property_accounts_and_empty_tract_account_number()
			{
				Test.Given(_toSuitCaseTractConverter)
					.When(Asked_to_get_the_account_number)
					.With(Multiple_property_accounts_and_empty_tract_account_number)
					.Should(Return_property_account_numbers_separated_by_slash)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_multiple_property_accounts_that_have_same_account_numbers()
			{
				Test.Given(_toSuitCaseTractConverter)
					.When(Asked_to_get_the_account_number)
					.With(Multiple_property_accounts_that_have_same_account_numbers)
					.Should(Return_distinct_property_account_numbers_separated_by_slash)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_no_property_accounts_and_empty_tract_account_number()
			{
				Test.Given(_toSuitCaseTractConverter)
					.When(Asked_to_get_the_account_number)
					.With(No_property_accounts_and_empty_tract_account_number)
					.Should(Return_an_empty_account_number)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_one_property_account_and_empty_tract_account_number()
			{
				Test.Given(_toSuitCaseTractConverter)
					.When(Asked_to_get_the_account_number)
					.With(One_property_account_and_empty_tract_account_number)
					.Should(Return_the_property_account_number)
					.Verify();
			}

			private void AddPropertyAccount(string accountNumber)
			{
				var tractPropertyAccount = NewTestObject.TractPropertyAccount(x => x.AccountNumber = accountNumber);
				_tractPropertyAccounts.Add(tractPropertyAccount);
			}

			private void Asked_to_get_the_account_number()
			{
				_accountNumber = GetDisplayAccountNumberForMultipleTractPropertyAccounts.GetAccountNumber(_tractPropertyAccounts);
			}

			private void Multiple_property_accounts_and_empty_tract_account_number()
			{
				_tractPropertyAccounts = new List<TractPropertyAccount>();

				AddPropertyAccount(PropertyAccount1);
				AddPropertyAccount(PropertyAccount2);
				AddPropertyAccount(PropertyAccount3);
				AddPropertyAccount(PropertyAccount4);
			}

			private void Multiple_property_accounts_that_have_same_account_numbers()
			{
				_tractPropertyAccounts = new List<TractPropertyAccount>();

				AddPropertyAccount(PropertyAccount1);
				AddPropertyAccount(PropertyAccount1);
				AddPropertyAccount(PropertyAccount2);
				AddPropertyAccount(PropertyAccount2);
			}

			private void No_property_accounts_and_empty_tract_account_number()
			{
				_tractPropertyAccounts = new List<TractPropertyAccount>();
			}

			private void One_property_account_and_empty_tract_account_number()
			{
				_tractPropertyAccounts = new List<TractPropertyAccount>();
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
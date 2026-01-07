using System;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

using Address = SuitSystem.Core.Common.Messaging.SuitSystem.Messages.Address;

namespace SuitSystem.Tests.Core.Service.EnterpriseData
{
	[UsedImplicitly]
	public class OneOffEnterprisePropertyAccountTests
	{
		[TestFixture]
		public class When_asked_to_MapTo_an_object_that_does_not_implement_ICanChangeMvbaAndClientFields
		{
			[Test][Retry(2)]
			public void Given_LegalDescription_is_not_in_the_ignore_list__Should_populate_LegalDescription()
			{
				var input = new OneOffEnterprisePropertyAccount();
				const string expectedValue = "abc";
				input.LegalDescription = expectedValue;
				var result = input.MapTo<BankruptcyPropertyAccount>();
				var value = result.LegalDescription;
				value.ShouldBeEqualTo(expectedValue);
			}
			[Test][Retry(2)]
			public void Given_LegalDescription_is_in_the_ignore_list__Should_not_populate_LegalDescription()
			{
				var input = new OneOffEnterprisePropertyAccount();
				const string expectedValue = "abc";
				input.LegalDescription = expectedValue;

				var result = input.MapTo<BankruptcyPropertyAccount>(x => x.LegalDescription);

				var value = result.LegalDescription;
				value.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_to_MapTo_and_object_that_does_not_implement_ICanChangeMvbaAndClientFields_but_has_BankruptcyCaseNumber
		{
			[Test][Retry(2)]
			public void Given_BankruptcyCaseNumber_is_not_in_the_ignore_list__Should_populate_BankruptcyCaseNumber()
			{
				var input = new OneOffEnterprisePropertyAccount { MvbaOwner = new Owner { Address = new Address() } };
				const string expectedValue = "abc";
				input.SetBankruptcyCaseNumber(expectedValue, InformationSource.MVBA);
				var result = input.MapTo<PropertyAccountRow>(x => x.Id); // ignoring Id so we don't have to create one
                var value = result.BankruptcyCaseNumber;
				value.ShouldBeEqualTo(expectedValue);
			}

			[Test][Retry(2)]
			public void Given_BankruptcyCaseNumber_is_in_the_ignore_list__Should_not_populate_BankruptcyCaseNumber()
			{
				var input = new OneOffEnterprisePropertyAccount { MvbaOwner = new Owner { Address = new Address() } };
				const string expectedValue = "abc";
				input.SetBankruptcyCaseNumber(expectedValue, InformationSource.MVBA);

				var result = input.MapTo<PropertyAccountRow>(x => x.BankruptcyCaseNumber, x => x.Id); // ignoring Id so we don't have to create one

                var value = result.BankruptcyCaseNumber;
				value.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_to_MapTo_and_object_that_does_not_implement_ICanChangeMvbaAndClientFields_but_has_JudgmentDate
		{
			[Test][Retry(2)]
			public void Given_JudgmentDate_is_not_in_the_ignore_list__Should_populate_JudgmentDate()
			{
				var input = new OneOffEnterprisePropertyAccount { MvbaOwner = new Owner { Address = new Address() } };
				var expectedValue = new DateTime(2018, 4, 25);
				input.SetJudgmentDate(expectedValue, InformationSource.MVBA);
				var result = input.MapTo<PropertyAccountRow>(x => x.Id); // ignoring Id so we don't have to create one
                var value = result.JudgmentDate;
				value.ShouldBeEqualTo(expectedValue);
			}

			[Test][Retry(2)]
			public void Given_JudgmentDate_is_in_the_ignore_list__Should_not_populate_JudgmentDate()
			{
				var input = new OneOffEnterprisePropertyAccount { MvbaOwner = new Owner { Address = new Address() } };
				var expectedValue = new DateTime(2018, 4, 25);
				input.SetJudgmentDate(expectedValue, InformationSource.MVBA);

				var result = input.MapTo<PropertyAccountRow>(x => x.JudgmentDate, x => x.Id); // ignoring Id so we don't have to create one

                var value = result.JudgmentDate;
				value.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_to_MapTo_and_object_that_does_not_implement_ICanChangeMvbaAndClientFields_but_has_LegalInfo
		{
			[Test][Retry(2)]
			public void Given_LegalInfo_is_not_in_the_ignore_list__Should_populate_LegalInfo()
			{
				var input = new OneOffEnterprisePropertyAccount { MvbaOwner = new Owner { Address = new Address() } };
				var expectedValue = new LegalInfo { Acres = 7 };
				input.LegalInfo = expectedValue;
				var result = input.MapTo<EnterprisePropertyAccount>();
				var value = result.LegalInfo;
				value.ShouldBeEqualTo(expectedValue);
			}

			[Test][Retry(2)]
			public void Given_LegalInfo_is_in_the_ignore_list__Should_not_populate_LegalInfo()
			{
				var input = new OneOffEnterprisePropertyAccount { MvbaOwner = new Owner { Address = new Address() } };
				var expectedValue = new LegalInfo { Acres = 7 };
				input.LegalInfo = expectedValue;

				var result = input.MapTo<EnterprisePropertyAccount>(x => x.LegalInfo);

				var value = result.LegalInfo;
				value.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_to_MapTo_and_object_that_does_not_implement_ICanChangeMvbaAndClientFields_but_has_SitusAddress
		{

			[Test][Retry(2)]
			public void Given_SitusAddress_is_not_in_the_ignore_list__Should_populate_SitusAddress()
			{
				var input = new OneOffEnterprisePropertyAccount { MvbaOwner = new Owner { Address = new Address() } };
				var expectedValue = new Address { Street = "Bob" };
				input.SetSitusAddress(expectedValue, InformationSource.MVBA);
				var result = input.MapTo<EnterprisePropertyAccount>();
				var value = result.GetSitusAddress();
				value.ShouldBeEqualTo(expectedValue);
			}

			[Test][Retry(2)]
			public void Given_SitusAddress_is_in_the_ignore_list__Should_not_populate_SitusAddress()
			{
				var input = new OneOffEnterprisePropertyAccount { MvbaOwner = new Owner { Address = new Address() } };
				var expectedValue = new Address { Street = "Bob" };
				input.SetSitusAddress(expectedValue, InformationSource.MVBA);

				var result = input.MapTo<Infrastructure.Messaging.DataloadAccountFilterTests.TestObject>(x => x.SitusAddress);

				var value = result.SitusAddress;
				value.ShouldBeNull();
			}
		}
		[TestFixture]
		public class When_asked_to_MapTo_and_object_that_does_not_implement_ICanChangeMvbaAndClientFields_but_has_SuitCauseNumber
		{
			[Test][Retry(2)]
			public void Given_SuitCauseNumber_is_not_in_the_ignore_list__Should_populate_SuitCauseNumber()
			{
				var input = new OneOffEnterprisePropertyAccount { MvbaOwner = new Owner { Address = new Address() }};
				const string expectedValue = "abc";
				input.SetSuitCauseNumber(expectedValue, InformationSource.MVBA);
				var result = input.MapTo<PropertyAccountRow>(x => x.Id); // ignoring Id so we don't have to create one
                var value = result.SuitCauseNumber;
				value.ShouldBeEqualTo(expectedValue);
			}
			[Test][Retry(2)]
			public void Given_SuitCauseNumber_is_in_the_ignore_list__Should_not_populate_SuitCauseNumber()
			{
				var input = new OneOffEnterprisePropertyAccount { MvbaOwner = new Owner { Address = new Address() }};
				const string expectedValue = "abc";
				input.SetSuitCauseNumber(expectedValue, InformationSource.MVBA);

				var result = input.MapTo<PropertyAccountRow>(x => x.SuitCauseNumber, x => x.Id); // ignoring Id so we don't have to create one

                var value = result.SuitCauseNumber;
				value.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_to_MapTo_and_object_that_implements_ICanChangeMvbaAndClientFields
		{
			[Test][Retry(2)]
			public void Given_BankruptcyCaseNumber_is_not_in_the_ignore_list__Should_populate_BankruptcyCaseNumber()
			{
				var input = new OneOffEnterprisePropertyAccount();
				const string expectedValue = "abc";
				input.SetBankruptcyCaseNumber(expectedValue, InformationSource.MVBA);
				var result = input.MapTo<EnterprisePropertyAccount>();
				var value = result.GetBankruptcyCaseNumber();
				value.ShouldBeEqualTo(expectedValue);
			}

			[Test][Retry(2)]
			public void Given_BankruptcyCaseNumber_is_not_in_the_ignore_list_and_source_has_both_Mvba_and_Client_BankruptcyCaseNumber__Should_populate_both()
			{
				var input = new OneOffEnterprisePropertyAccount();
				const string mvbaExpectedValue = "abc";
				const string clientExpectedValue = "def";
				input.SetBankruptcyCaseNumber(mvbaExpectedValue, InformationSource.MVBA);
				input.SetBankruptcyCaseNumber(clientExpectedValue, InformationSource.TaxOffice);
				var result = input.MapTo<EnterprisePropertyAccount>();
				result.MvbaBankruptcyCaseNumber.ShouldBeEqualTo(mvbaExpectedValue);
				result.ClientBankruptcyCaseNumber.ShouldBeEqualTo(clientExpectedValue);
				var value = result.GetBankruptcyCaseNumber();
				value.ShouldBeEqualTo(mvbaExpectedValue);
			}
			
			[Test][Retry(2)]
			public void Given_BankruptcyCaseNumber_is_in_the_ignore_list__Should_not_populate_BankruptcyCaseNumber()
			{
				var input = new OneOffEnterprisePropertyAccount();
				const string expectedValue = "abc";
				input.SetBankruptcyCaseNumber(expectedValue, InformationSource.MVBA);

				var result = input.MapTo<Infrastructure.Messaging.DataloadAccountFilterTests.TestObject>(x => x.BankruptcyCaseNumber);

				var value = result.BankruptcyCaseNumber;
				value.ShouldBeNull();
			}
			

			[Test][Retry(2)]
			public void Given_JudgmentDate_is_not_in_the_ignore_list_and_source_has_both_Mvba_and_Client_JudgmentDate__Should_populate_both()
			{
				var input = new OneOffEnterprisePropertyAccount();
				var mvbaExpectedValue = new DateTime(2018, 4, 25);
				var clientExpectedValue = new DateTime(2018, 4, 1);
				input.SetJudgmentDate(mvbaExpectedValue, InformationSource.MVBA);
				input.SetJudgmentDate(clientExpectedValue, InformationSource.TaxOffice);
				var result = input.MapTo<EnterprisePropertyAccount>();
				result.MvbaJudgmentDate.ShouldBeEqualTo(mvbaExpectedValue);
				result.ClientJudgmentDate.ShouldBeEqualTo(clientExpectedValue);
				var value = result.GetJudgmentDate();
				value.ShouldBeEqualTo(mvbaExpectedValue);
			}
			[Test][Retry(2)]
			public void Given_JudgmentDate_is_not_in_the_ignore_list__Should_populate_JudgmentDate()
			{
				var input = new OneOffEnterprisePropertyAccount();
				var expectedValue = new DateTime(2018, 4, 25);
				input.SetJudgmentDate(expectedValue, InformationSource.MVBA);
				var result = input.MapTo<EnterprisePropertyAccount>();
				var value = result.GetJudgmentDate();
				value.ShouldBeEqualTo(expectedValue);
			}
			[Test][Retry(2)]
			public void Given_JudgmentDate_is_in_the_ignore_list__Should_not_populate_JudgmentDate()
			{
				var input = new OneOffEnterprisePropertyAccount();
				var expectedValue = new DateTime(2018, 4, 25);
				input.SetJudgmentDate(expectedValue, InformationSource.MVBA);

				var result = input.MapTo<Infrastructure.Messaging.DataloadAccountFilterTests.TestObject>(x => x.JudgmentDate);

				var value = result.JudgmentDate;
				value.ShouldBeNull();
			}
			
			
			[Test][Retry(2)]
			public void Given_LegalInfo_is_not_in_the_ignore_list__Should_populate_LegalInfo()
			{
				var input = new OneOffEnterprisePropertyAccount();
				var expectedValue = new LegalInfo{Acres = 7};
				input.LegalInfo = expectedValue;
				var result = input.MapTo<EnterprisePropertyAccount>();
				var value = result.LegalInfo;
				value.ShouldBeEqualTo(expectedValue);
			}
			[Test][Retry(2)]
			public void Given_LegalInfo_is_in_the_ignore_list__Should_not_populate_LegalInfo()
			{
				var input = new OneOffEnterprisePropertyAccount();
				var expectedValue = new LegalInfo{Acres = 7};
				input.LegalInfo = expectedValue;
				var result = input.MapTo<EnterprisePropertyAccount>(x => x.LegalInfo);
				var value = result.LegalInfo;
				value.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_SitusAddress_is_not_in_the_ignore_list_and_source_has_both_Mvba_and_Client_SitusAddress__Should_populate_both()
			{
				var input = new OneOffEnterprisePropertyAccount();
				var mvbaExpectedValue = new Address{Street = "abc"};
				var clientExpectedValue = new Address{Street = "def"};
				input.SetSitusAddress(mvbaExpectedValue, InformationSource.MVBA);
				input.SetSitusAddress(clientExpectedValue, InformationSource.TaxOffice);
				var result = input.MapTo<EnterprisePropertyAccount>();
				result.MvbaSitusAddress.ShouldBeEqualTo(mvbaExpectedValue);
				result.ClientSitusAddress.ShouldBeEqualTo(clientExpectedValue);
				var value = result.GetSitusAddress();
				value.ShouldBeEqualTo(mvbaExpectedValue);
			}
			[Test][Retry(2)]
			public void Given_SitusAddress_is_not_in_the_ignore_list__Should_populate_SitusAddress()
			{
				var input = new OneOffEnterprisePropertyAccount();
				var expectedValue = new Address{Street = "Bob"};
				input.SetSitusAddress(expectedValue, InformationSource.MVBA);
				var result = input.MapTo<EnterprisePropertyAccount>();
				var value = result.GetSitusAddress();
				value.ShouldBeEqualTo(expectedValue);
			}
			[Test][Retry(2)]
			public void Given_SitusAddress_is_in_the_ignore_list__Should_not_populate_SitusAddress()
			{
				var input = new OneOffEnterprisePropertyAccount();
				var expectedValue = new Address{Street = "Bob"};
				input.SetSitusAddress(expectedValue, InformationSource.MVBA);

				var result = input.MapTo<Infrastructure.Messaging.DataloadAccountFilterTests.TestObject>(x => x.SitusAddress);

				var value = result.SitusAddress;
				value.ShouldBeNull();
			}
			[Test][Retry(2)]
			public void Given_SuitCauseNumber_is_not_in_the_ignore_list_and_source_has_both_Mvba_and_Client_SuitCauseNumber__Should_populate_both()
			{
				var input = new OneOffEnterprisePropertyAccount();
				const string mvbaExpectedValue = "abc";
				const string clientExpectedValue = "def";
				input.SetSuitCauseNumber(mvbaExpectedValue, InformationSource.MVBA);
				input.SetSuitCauseNumber(clientExpectedValue, InformationSource.TaxOffice);
				var result = input.MapTo<EnterprisePropertyAccount>();
				result.MvbaSuitCauseNumber.ShouldBeEqualTo(mvbaExpectedValue);
				result.ClientSuitCauseNumber.ShouldBeEqualTo(clientExpectedValue);
				var value = result.GetSuitCauseNumber();
				value.ShouldBeEqualTo(mvbaExpectedValue);
			}

			[Test][Retry(2)]
			public void Given_SuitCauseNumber_is_not_in_the_ignore_list__Should_populate_SuitCauseNumber()
			{
				var input = new OneOffEnterprisePropertyAccount();
				const string expectedValue = "abc";
				input.SetSuitCauseNumber(expectedValue, InformationSource.MVBA);
				var result = input.MapTo<EnterprisePropertyAccount>();
				var value = result.GetSuitCauseNumber();
				value.ShouldBeEqualTo(expectedValue);
			}
			[Test][Retry(2)]
			public void Given_SuitCauseNumber_is_in_the_ignore_list__Should_not_populate_SuitCauseNumber()
			{
				var input = new OneOffEnterprisePropertyAccount();
				const string expectedValue = "abc";
				input.SetSuitCauseNumber(expectedValue, InformationSource.MVBA);

				var result = input.MapTo<Infrastructure.Messaging.DataloadAccountFilterTests.TestObject>(x => x.SuitCauseNumber);

				var value = result.SuitCauseNumber;
				value.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_to_GetHashCode
		{
			[Test][Retry(2)]
			public void
				Property_account_with_only_MvbaBankruptcyCaseNumber__should_not_be_same_as_property_account_with_only_ClientBankruptcyCaseNumber()
			{
				var mvba = new OneOffEnterprisePropertyAccount();
				const string value = "aaa";
				mvba.SetBankruptcyCaseNumber(value, InformationSource.MVBA);

				var client = new OneOffEnterprisePropertyAccount();
				client.SetBankruptcyCaseNumber(value, InformationSource.TaxOffice);

				mvba.GetHashCode().ShouldNotBeEqualTo(client.GetHashCode());
			}

			[Test][Retry(2)]
			public void
				Property_account_with_only_MvbaBankruptcyCaseNumber__should_not_be_same_as_property_account_with_both_Mvba_and_Client_BankruptcyCaseNumber()
			{
				var mvba = new OneOffEnterprisePropertyAccount();
				const string value = "aaa";
				mvba.SetBankruptcyCaseNumber(value, InformationSource.MVBA);

				var both = new OneOffEnterprisePropertyAccount();
				both.SetBankruptcyCaseNumber(value, InformationSource.TaxOffice);
				both.SetBankruptcyCaseNumber(value, InformationSource.MVBA);

				mvba.GetHashCode().ShouldNotBeEqualTo(both.GetHashCode());
			}

			[Test][Retry(2)]
			public void
				Property_account_with_only_MvbaJudgmentDate__should_not_be_same_as_property_account_with_only_ClientJudgmentDate()
			{
				var mvba = new OneOffEnterprisePropertyAccount();
				var value = new DateTime(2018, 2, 2);
				mvba.SetJudgmentDate(value, InformationSource.MVBA);

				var client = new OneOffEnterprisePropertyAccount();
				client.SetJudgmentDate(value, InformationSource.TaxOffice);

				mvba.GetHashCode().ShouldNotBeEqualTo(client.GetHashCode());
			}

			[Test][Retry(2)]
			public void
				Property_account_with_only_MvbaJudgmentDate__should_not_be_same_as_property_account_with_both_Mvba_and_Client_JudgmentDate()
			{
				var mvba = new OneOffEnterprisePropertyAccount();
				var value = new DateTime(2018, 2, 2);
				mvba.SetJudgmentDate(value, InformationSource.MVBA);

				var both = new OneOffEnterprisePropertyAccount();
				both.SetJudgmentDate(value, InformationSource.TaxOffice);
				both.SetJudgmentDate(value, InformationSource.MVBA);

				mvba.GetHashCode().ShouldNotBeEqualTo(both.GetHashCode());
			}

			[Test][Retry(2)]
			public void
				Property_account_with_only_MvbaSitusAddress__should_not_be_same_as_property_account_with_only_ClientSitusAddress()
			{
				var mvba = new OneOffEnterprisePropertyAccount();
				var value = new Address { Street = "700 Jeffrey Way", City = "Round Rock", State = "Texas" };
				mvba.SetSitusAddress(value, InformationSource.MVBA);

				var client = new OneOffEnterprisePropertyAccount();
				client.SetSitusAddress(value, InformationSource.TaxOffice);

				mvba.GetHashCode().ShouldNotBeEqualTo(client.GetHashCode());
			}

			[Test][Retry(2)]
			public void
				Property_account_with_only_MvbaSitusAddress__should_not_be_same_as_property_account_with_both_Mvba_and_Client_SitusAddress()
			{
				var mvba = new OneOffEnterprisePropertyAccount();
				var value = new Address { Street = "700 Jeffrey way", City = "Round Rock", State = "Texas"};
				mvba.SetSitusAddress(value, InformationSource.MVBA);

				var both = new OneOffEnterprisePropertyAccount();
				both.SetSitusAddress(value, InformationSource.TaxOffice);
				both.SetSitusAddress(value, InformationSource.MVBA);

				mvba.GetHashCode().ShouldNotBeEqualTo(both.GetHashCode());
			}

			[Test][Retry(2)]
			public void
				Property_account_with_only_MvbaSuitCauseNumber__should_not_be_same_as_property_account_with_only_ClientSuitCauseNumber()
			{
				var mvba = new OneOffEnterprisePropertyAccount();
				const string value = "aaa";
				mvba.SetSuitCauseNumber(value, InformationSource.MVBA);

				var client = new OneOffEnterprisePropertyAccount();
				client.SetSuitCauseNumber(value, InformationSource.TaxOffice);

				mvba.GetHashCode().ShouldNotBeEqualTo(client.GetHashCode());
			}

			[Test][Retry(2)]
			public void
				Property_account_with_only_MvbaSuitCauseNumber__should_not_be_same_as_property_account_with_both_Mvba_and_Client_SuitCauseNumber()
			{
				var mvba = new OneOffEnterprisePropertyAccount();
				const string value = "aaa";
				mvba.SetSuitCauseNumber(value, InformationSource.MVBA);

				var both = new OneOffEnterprisePropertyAccount();
				both.SetSuitCauseNumber(value, InformationSource.TaxOffice);
				both.SetSuitCauseNumber(value, InformationSource.MVBA);

				mvba.GetHashCode().ShouldNotBeEqualTo(both.GetHashCode());
			}
		}

		[TestFixture]
		public class When_asked_to_set_SetBankruptcyCaseNumber
		{
			private const string ClientValue = "aaa";
			private const string NullValue = null;
			private const string MvbaValue = "old";

			private static OneOffEnterprisePropertyAccount Create()
			{
				return new OneOffEnterprisePropertyAccount();
			}
			
			private static string SetNonNullMvbaValue(ICanChangeMvbaAndClientFields propertyAccount, string newMvbaValue = MvbaValue)
			{
				var source = InformationSource.MVBA;
				propertyAccount.SetBankruptcyCaseNumber(newMvbaValue, source);
				return newMvbaValue;
			}

			private static void SetNullMvbaValue(ICanChangeMvbaAndClientFields propertyAccount)
			{
				var source = InformationSource.MVBA;
				propertyAccount.SetBankruptcyCaseNumber(NullValue, source);
			}

			private static string SetNonNullClientValue(ICanChangeMvbaAndClientFields propertyAccount, string newClientValue = ClientValue)
			{
				var source = InformationSource.TaxOffice;
				propertyAccount.SetBankruptcyCaseNumber(newClientValue, source);
				return newClientValue;
			}

			private static void SetNullClientValue(ICanChangeMvbaAndClientFields propertyAccount)
			{
				var source = InformationSource.TaxOffice;
				propertyAccount.SetBankruptcyCaseNumber(NullValue, source);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue__Should_set_the_value_in_the_correct_field_and_the_source_to_MVBA()
			{
				var propertyAccount = Create();
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				propertyAccount.MvbaBankruptcyCaseNumber.ShouldBeEqualTo(mvbaValue);
				propertyAccount.BankruptcyInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientBankruptcyCaseNumber.ShouldBeNull();
				propertyAccount.GetBankruptcyCaseNumber().ShouldBeEqualTo(mvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNullMvbaValue__Should_set_the_MVBA_value_field_to_NULL_and_the_source_to_MVBA()
			{
				var propertyAccount = Create();
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaBankruptcyCaseNumber.ShouldBeNull();
				propertyAccount.BankruptcyInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientBankruptcyCaseNumber.ShouldBeNull();
				propertyAccount.GetBankruptcyCaseNumber().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_the_source_to_TaxOffice()
			{
				var propertyAccount = Create();
				var clientValue = SetNonNullClientValue(propertyAccount);
				propertyAccount.ClientBankruptcyCaseNumber.ShouldBeEqualTo(clientValue);
				propertyAccount.BankruptcyInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaBankruptcyCaseNumber.ShouldBeNull();
				propertyAccount.GetBankruptcyCaseNumber().ShouldBeEqualTo(clientValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNullClientValue__Should_set_the_MVBA_value_field_to_NULL_and_the_source_to_TaxOffice()
			{
				var propertyAccount = Create();
				SetNullClientValue(propertyAccount);
				propertyAccount.ClientBankruptcyCaseNumber.ShouldBeNull();
				propertyAccount.BankruptcyInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaBankruptcyCaseNumber.ShouldBeNull();
				propertyAccount.GetBankruptcyCaseNumber().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNonNullMvbaValue__Should_set_the_value_in_the_correct_field_and_the_source_to_MVBA()
			{
				var propertyAccount = Create();
				var clientValue = SetNonNullClientValue(propertyAccount);
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				propertyAccount.MvbaBankruptcyCaseNumber.ShouldBeEqualTo(mvbaValue);
				propertyAccount.BankruptcyInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientBankruptcyCaseNumber.ShouldBeEqualTo(clientValue);
				propertyAccount.GetBankruptcyCaseNumber().ShouldBeEqualTo(mvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNullMvbaValue__Should_set_the_value_in_the_correct_field_and_change_the_source_to_MVBA()
			{
				var propertyAccount = Create();
				var clientValue = SetNonNullClientValue(propertyAccount);
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaBankruptcyCaseNumber.ShouldBeNull();
				propertyAccount.BankruptcyInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientBankruptcyCaseNumber.ShouldBeEqualTo(clientValue);
				propertyAccount.GetBankruptcyCaseNumber().ShouldBeNull();
			}


			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_TaxOffice()
			{
				var propertyAccount = Create();
				SetNonNullClientValue(propertyAccount);
				var newClientValue = SetNonNullClientValue(propertyAccount, "bob");
				propertyAccount.ClientBankruptcyCaseNumber.ShouldBeEqualTo(newClientValue);
				propertyAccount.BankruptcyInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaBankruptcyCaseNumber.ShouldBeNull();
				propertyAccount.GetBankruptcyCaseNumber().ShouldBeEqualTo(newClientValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNullClientValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_TaxOffice()
			{
				var propertyAccount = Create();
				SetNonNullClientValue(propertyAccount);
				SetNullClientValue(propertyAccount);
				propertyAccount.ClientBankruptcyCaseNumber.ShouldBeNull();
				propertyAccount.BankruptcyInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaBankruptcyCaseNumber.ShouldBeNull();
				propertyAccount.GetBankruptcyCaseNumber().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNonNullMvbaValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = Create();
				SetNonNullMvbaValue(propertyAccount);
				var newMvbaValue = SetNonNullMvbaValue(propertyAccount, "bob");
				propertyAccount.MvbaBankruptcyCaseNumber.ShouldBeEqualTo(newMvbaValue);
				propertyAccount.BankruptcyInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientBankruptcyCaseNumber.ShouldBeNull();
				propertyAccount.GetBankruptcyCaseNumber().ShouldBeEqualTo(newMvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNullMvbaValue__Should_set_the_MVBA_value_field_to_NULL_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = Create();
				SetNonNullMvbaValue(propertyAccount);
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaBankruptcyCaseNumber.ShouldBeNull();
				propertyAccount.BankruptcyInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientBankruptcyCaseNumber.ShouldBeNull();
				propertyAccount.GetBankruptcyCaseNumber().ShouldBeNull();
			}


			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_MVBA()
			{
				// b/c we prefer our data to theirs
				var propertyAccount = Create();
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				var newClientValue = SetNonNullClientValue(propertyAccount);
				propertyAccount.ClientBankruptcyCaseNumber.ShouldBeEqualTo(newClientValue);
				propertyAccount.BankruptcyInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.MvbaBankruptcyCaseNumber.ShouldBeEqualTo(mvbaValue);
				propertyAccount.GetBankruptcyCaseNumber().ShouldBeEqualTo(mvbaValue); // b/c we prefer our data
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNullClientValue__Should_set_the_TaxOffice_value_field_to_NULL_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = Create();
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				SetNullClientValue(propertyAccount);
				propertyAccount.ClientBankruptcyCaseNumber.ShouldBeNull();
				propertyAccount.BankruptcyInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.MvbaBankruptcyCaseNumber.ShouldBeEqualTo(mvbaValue);
				propertyAccount.GetBankruptcyCaseNumber().ShouldBeEqualTo(mvbaValue); // b/c we prefer our value
			}
		}

		[TestFixture]
		public class When_asked_to_set_SetJudgmentDate
		{
			private static readonly DateTime MvbaValue = new DateTime(2018, 2, 2);
			private static readonly DateTime ClientValue = new DateTime(2018, 1, 1);
			private static readonly DateTime? NullValue = null;

			private static OneOffEnterprisePropertyAccount Create()
			{
				return new OneOffEnterprisePropertyAccount();
			}

			private static DateTime SetNonNullMvbaValue(ICanChangeMvbaAndClientFields propertyAccount, DateTime? newMvbaValue = null)
			{
				if (newMvbaValue is null)
				{
					newMvbaValue = MvbaValue;
				}
				var source = InformationSource.MVBA;
				propertyAccount.SetJudgmentDate(newMvbaValue, source);
				return newMvbaValue.Value;
			}

			private static void SetNullMvbaValue(ICanChangeMvbaAndClientFields propertyAccount)
			{
				var source = InformationSource.MVBA;
				propertyAccount.SetJudgmentDate(NullValue, source);
			}

			private static DateTime SetNonNullClientValue(ICanChangeMvbaAndClientFields propertyAccount, DateTime? newClientValue = null)
			{
				if (newClientValue is null)
				{
					newClientValue = ClientValue;
				}
				var source = InformationSource.TaxOffice;
				propertyAccount.SetJudgmentDate(newClientValue, source);
				return newClientValue.Value;
			}

			private static void SetNullClientValue(ICanChangeMvbaAndClientFields propertyAccount)
			{
				var source = InformationSource.TaxOffice;
				propertyAccount.SetJudgmentDate(NullValue, source);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue__Should_mvba_value_should_be_set_and_source_as_MVBA()
			{
				var propertyAccount = Create();
				var newMvbaValue = SetNonNullMvbaValue(propertyAccount);
				propertyAccount.MvbaJudgmentDate.ShouldBeEqualTo(newMvbaValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientJudgmentDate.ShouldBeNull();
				propertyAccount.GetJudgmentDate().ShouldBeEqualTo(newMvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNullMvbaValue__Should_set_the_MVBA_value_field_to_NULL_and_the_source_to_MVBA()
			{
				var propertyAccount = Create();
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaJudgmentDate.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientJudgmentDate.ShouldBeNull();
				propertyAccount.GetJudgmentDate().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_the_source_to_TaxOffice()
			{
				var propertyAccount = Create();
				var newClientValue = SetNonNullClientValue(propertyAccount);
				propertyAccount.ClientJudgmentDate.ShouldBeEqualTo(newClientValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaJudgmentDate.ShouldBeNull();
				propertyAccount.GetJudgmentDate().ShouldBeEqualTo(newClientValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNullClientValue__Should_set_the_Client_value_field_to_NULL_and_the_source_to_TaxOffice()
			{
				var propertyAccount = Create();
				SetNullClientValue(propertyAccount);
				propertyAccount.ClientJudgmentDate.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaJudgmentDate.ShouldBeNull();
				propertyAccount.GetJudgmentDate().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNonNullMvbaValue__Should_set_the_value_in_the_correct_field_and_the_source_to_MVBA()
			{
				var propertyAccount = Create();
				var clientValue = SetNonNullClientValue(propertyAccount);
				var newMvbaValue = SetNonNullMvbaValue(propertyAccount);
				propertyAccount.MvbaJudgmentDate.ShouldBeEqualTo(newMvbaValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientJudgmentDate.ShouldBeEqualTo(clientValue);
				propertyAccount.GetJudgmentDate().ShouldBeEqualTo(newMvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNullMvbaValue__Should_set_the_value_in_the_correct_field_and_change_the_source_to_MVBA()
			{
				var propertyAccount = Create();
				var clientValue = SetNonNullClientValue(propertyAccount);
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaJudgmentDate.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientJudgmentDate.ShouldBeEqualTo(clientValue);
				propertyAccount.GetJudgmentDate().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_source_to_TaxOffice()
			{
				var propertyAccount = Create();
				SetNonNullClientValue(propertyAccount);
				var newClientValue = SetNonNullClientValue(propertyAccount, new DateTime(2018, 6, 18));
				propertyAccount.ClientJudgmentDate.ShouldBeEqualTo(newClientValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaJudgmentDate.ShouldBeNull();
				propertyAccount.GetJudgmentDate().ShouldBeEqualTo(newClientValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNullClientValue__Should_set_the_value_in_the_correct_field_and_source_to_TaxOffice()
			{
				var propertyAccount = Create();
				SetNonNullClientValue(propertyAccount);
				SetNullClientValue(propertyAccount);
				propertyAccount.ClientJudgmentDate.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaJudgmentDate.ShouldBeNull();
				propertyAccount.GetJudgmentDate().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNonNullMvbaValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = Create();
				SetNonNullMvbaValue(propertyAccount);
				var newMvbaValue = SetNonNullMvbaValue(propertyAccount, new DateTime(2018, 8, 16));
				propertyAccount.MvbaJudgmentDate.ShouldBeEqualTo(newMvbaValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientJudgmentDate.ShouldBeNull();
				propertyAccount.GetJudgmentDate().ShouldBeEqualTo(newMvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNullMvbaValue__Should_set_the_MVBA_value_field_to_NULL_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = Create();
				SetNonNullMvbaValue(propertyAccount);
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaJudgmentDate.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientJudgmentDate.ShouldBeNull();
				propertyAccount.GetJudgmentDate().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_MVBA()
			{
				// b/c we prefer our data to theirs
				var propertyAccount = Create();
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				var newClientValue = SetNonNullClientValue(propertyAccount);
				propertyAccount.ClientJudgmentDate.ShouldBeEqualTo(newClientValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.MvbaJudgmentDate.ShouldBeEqualTo(mvbaValue);
				propertyAccount.GetJudgmentDate().ShouldBeEqualTo(mvbaValue); // b/c we prefer our data
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNullClientValue__Should_set_the_TaxOffice_value_field_to_NULL_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = Create();
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				SetNullClientValue(propertyAccount);
				propertyAccount.ClientJudgmentDate.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.MvbaJudgmentDate.ShouldBeEqualTo(mvbaValue);
				propertyAccount.GetJudgmentDate().ShouldBeEqualTo(mvbaValue); // b/c we prefer our value
			}
		}

		[TestFixture]
		public class When_asked_to_set_SetLegalInfo
		{
            private static readonly LegalInfo NullValue = null;

			private static readonly LegalInfo MvbaValue = new LegalInfo
			{
				Acres = 243
			};
			
			private static OneOffEnterprisePropertyAccount Create()
			{
				return new OneOffEnterprisePropertyAccount();
			}
			
			private static LegalInfo SetNonNullMvbaValue(ICanChangeMvbaAndClientFields propertyAccount, [CanBeNull] LegalInfo newMvbaValue = null)
			{
				if (newMvbaValue is null)
				{
					newMvbaValue = MvbaValue;
				}
				propertyAccount.LegalInfo = newMvbaValue;
				return newMvbaValue;
			}

			private static void SetNullMvbaValue(ICanChangeMvbaAndClientFields propertyAccount)
			{
				propertyAccount.LegalInfo = NullValue;
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue__Should_set_the_value()
			{
				var propertyAccount = Create();
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				propertyAccount.LegalInfo.ShouldBeEqualTo(mvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNullMvbaValue__Should_set_the_value_to_NULL()
			{
				var propertyAccount = Create();
				SetNullMvbaValue(propertyAccount);
				propertyAccount.LegalInfo.ShouldBeNull();
			}
		}

		[TestFixture]
		public class When_asked_to_set_SetSitusAddress
		{
			private static readonly Address NullValue = null;
			private static readonly Address MvbaValue = new Address {Street = "700 Jeffrey Way", City = "Round Rock", State = "TX"};
			private static readonly Address ClientValue = new Address {Street = "100 Main St", City = "Round Rock", State = "TX"};
			
			private static OneOffEnterprisePropertyAccount Create()
			{
				return new OneOffEnterprisePropertyAccount();
			}

			private static Address SetNonNullMvbaValue(ICanChangeMvbaAndClientFields propertyAccount, [CanBeNull] Address newMvbaValue = null)
			{
				if (newMvbaValue is null)
				{
					newMvbaValue = MvbaValue;
				}
				var source = InformationSource.MVBA;
				propertyAccount.SetSitusAddress(newMvbaValue, source);
				propertyAccount.MvbaSitusAddress.AddressType.ShouldBeEqualTo(InformationSource.MvbaKey);
				newMvbaValue.AddressType = InformationSource.MvbaKey;
				return newMvbaValue;
			}

			private static void SetNullMvbaValue(ICanChangeMvbaAndClientFields propertyAccount)
			{
				var source = InformationSource.MVBA;
				propertyAccount.SetSitusAddress(NullValue, source);
			}

			private static Address SetNonNullClientValue(ICanChangeMvbaAndClientFields propertyAccount, [CanBeNull] Address newClientValue = null)
			{
				if (newClientValue is null)
				{
					newClientValue = ClientValue;
				}
				var source = InformationSource.TaxOffice;
				propertyAccount.SetSitusAddress(newClientValue, source);
				propertyAccount.ClientSitusAddress.AddressType.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				newClientValue.AddressType = InformationSource.TaxOfficeKey;
				return newClientValue;
			}

			private static void SetNullClientValue(ICanChangeMvbaAndClientFields propertyAccount)
			{
				var source = InformationSource.TaxOffice;
				propertyAccount.SetSitusAddress(NullValue, source);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue__Should_set_the_MVBA_value_field_and_the_source_to_MVBA()
			{
				var propertyAccount = Create();
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				propertyAccount.MvbaSitusAddress.ShouldBeEqualTo(mvbaValue);
				propertyAccount.SitusAddressSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientSitusAddress.ShouldBeNull();
				propertyAccount.GetSitusAddress().ShouldBeEqualTo(mvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNullMvbaValue__Should_set_the_MVBA_value_field_to_NULL_and_the_source_to_MVBA()
			{
				var propertyAccount = Create();
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaSitusAddress.ShouldBeNull();
				propertyAccount.SitusAddressSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientSitusAddress.ShouldBeNull();
				propertyAccount.GetSitusAddress().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_the_source_to_TaxOffice()
			{
				var propertyAccount = Create();
				var clientValue = SetNonNullClientValue(propertyAccount);
				propertyAccount.ClientSitusAddress.ShouldBeEqualTo(clientValue);
				propertyAccount.SitusAddressSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaSitusAddress.ShouldBeNull();
				propertyAccount.GetSitusAddress().ShouldBeEqualTo(clientValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNullClientValue__Should_set_the_MVBA_value_field_to_NULL()
			{
				var propertyAccount = Create();
				SetNullClientValue(propertyAccount);
				propertyAccount.ClientSitusAddress.ShouldBeNull();
				propertyAccount.SitusAddressSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaSitusAddress.ShouldBeNull();
				propertyAccount.GetSitusAddress().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNonNullMvbaValue__Should_set_the_value_in_the_correct_field_and_the_source_to_MVBA()
			{
				var propertyAccount = Create();
				var clientValue = SetNonNullClientValue(propertyAccount);
				var newMvbaValue = SetNonNullMvbaValue(propertyAccount);
				propertyAccount.MvbaSitusAddress.ShouldBeEqualTo(newMvbaValue);
				propertyAccount.SitusAddressSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientSitusAddress.ShouldBeEqualTo(clientValue);
				propertyAccount.GetSitusAddress().ShouldBeEqualTo(newMvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNullMvbaValue_Should_set_the_value_in_the_correct_field_and_change_the_source_to_MVBA()
			{
				var propertyAccount = Create();
				var clientValue = SetNonNullClientValue(propertyAccount);
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaSitusAddress.ShouldBeNull();
				propertyAccount.SitusAddressSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientSitusAddress.ShouldBeEqualTo(clientValue);
				propertyAccount.GetSitusAddress().ShouldBeNull();
			}


			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_TaxOffice()
			{
				var propertyAccount = Create();
				SetNonNullClientValue(propertyAccount);
				var newClientValue = SetNonNullClientValue(propertyAccount, new Address{Street ="34 Wallaby Way"});
				propertyAccount.ClientSitusAddress.ShouldBeEqualTo(newClientValue);
				propertyAccount.SitusAddressSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaSitusAddress.ShouldBeNull();
				propertyAccount.GetSitusAddress().ShouldBeEqualTo(newClientValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNullClientValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_TaxOffice()
			{
				var propertyAccount = Create();
				SetNonNullClientValue(propertyAccount);
				SetNullClientValue(propertyAccount);
				propertyAccount.MvbaSitusAddress.ShouldBeNull();
				propertyAccount.SitusAddressSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.ClientSitusAddress.ShouldBeNull();
				propertyAccount.GetSitusAddress().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNonNullMvbaValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = Create();
				SetNonNullMvbaValue(propertyAccount);
				var newMvbaValue = SetNonNullMvbaValue(propertyAccount, new Address{Street ="34 Wallaby Way"});
				propertyAccount.MvbaSitusAddress.ShouldBeEqualTo(newMvbaValue);
				propertyAccount.SitusAddressSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientSitusAddress.ShouldBeNull();
				propertyAccount.GetSitusAddress().ShouldBeEqualTo(newMvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNullMvbaValue__Should_set_the_MVBA_value_field_to_NULL_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = Create();
				SetNonNullMvbaValue(propertyAccount);
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaSitusAddress.ShouldBeNull();
				propertyAccount.SitusAddressSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientSitusAddress.ShouldBeNull();
				propertyAccount.GetSitusAddress().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_MVBA()
			{
				// b/c we prefer our data to theirs
				var propertyAccount = Create();
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				var clientValue = SetNonNullClientValue(propertyAccount);
				propertyAccount.ClientSitusAddress.ShouldBeEqualTo(clientValue);
				propertyAccount.SitusAddressSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.MvbaSitusAddress.ShouldBeEqualTo(mvbaValue);
				propertyAccount.GetSitusAddress().ShouldBeEqualTo(mvbaValue); // b/c we prefer our data
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNullClientValue__Should_set_the_TaxOffice_value_field_to_NULL_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = Create();
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				SetNullClientValue(propertyAccount);
				propertyAccount.ClientSitusAddress.ShouldBeNull();
				propertyAccount.SitusAddressSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.MvbaSitusAddress.ShouldBeEqualTo(mvbaValue);
				propertyAccount.GetSitusAddress().ShouldBeEqualTo(mvbaValue); // b/c we prefer our value
			}
		}

		[TestFixture]
		public class When_asked_to_set_SetSuitCauseNumber
		{
			private const string ClientValue = "aaa";
			private const string NullValue = null;
			private const string MvbaValue = "old";
			
			private static OneOffEnterprisePropertyAccount Create()
			{
				return new OneOffEnterprisePropertyAccount();
			}

			private static string SetNonNullMvbaValue(ICanChangeMvbaAndClientFields propertyAccount, string newMvbaValue = MvbaValue)
			{
				var source = InformationSource.MVBA;
				propertyAccount.SetSuitCauseNumber(newMvbaValue, source);
				return newMvbaValue;
			}

			private static void SetNullMvbaValue(ICanChangeMvbaAndClientFields propertyAccount)
			{
				var source = InformationSource.MVBA;
				propertyAccount.SetSuitCauseNumber(NullValue, source);
			}

			private static string SetNonNullClientValue(ICanChangeMvbaAndClientFields propertyAccount, string newClientValue = ClientValue)
			{
				var source = InformationSource.TaxOffice;
				propertyAccount.SetSuitCauseNumber(newClientValue, source);
				return newClientValue;
			}

			private static void SetNullClientValue(ICanChangeMvbaAndClientFields propertyAccount)
			{
				var source = InformationSource.TaxOffice;
				propertyAccount.SetSuitCauseNumber(NullValue, source);
			}
			
			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue__Should_set_the_value_in_the_correct_field_and_the_source_to_MVBA()
			{
				var propertyAccount = Create();
				var newMvbaValue = SetNonNullMvbaValue(propertyAccount);
				propertyAccount.MvbaSuitCauseNumber.ShouldBeEqualTo(newMvbaValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientSuitCauseNumber.ShouldBeNull();
				propertyAccount.GetSuitCauseNumber().ShouldBeEqualTo(newMvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNullMvbaValue__Should_set_the_MVBA_value_field_to_NULL_and_the_source_to_MVBA()
			{
				var propertyAccount = Create();
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaSuitCauseNumber.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientSuitCauseNumber.ShouldBeNull();
				propertyAccount.GetSuitCauseNumber().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_the_source_to_TaxOffice()
			{
				var propertyAccount = Create();
				var newClientValue = SetNonNullClientValue(propertyAccount);
				propertyAccount.ClientSuitCauseNumber.ShouldBeEqualTo(newClientValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaSuitCauseNumber.ShouldBeNull();
				propertyAccount.GetSuitCauseNumber().ShouldBeEqualTo(newClientValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNullClientValue__Should_set_the_MVBA_value_field_to_NULL_and_the_source_to_TaxOffice()
			{
				var propertyAccount = Create();
				SetNullClientValue(propertyAccount);
				propertyAccount.ClientSuitCauseNumber.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaSuitCauseNumber.ShouldBeNull();
				propertyAccount.GetSuitCauseNumber().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNonNullMvbaValue__Should_set_the_value_in_the_correct_field_and_change_the_source_to_MVBA()
			{
				var propertyAccount = Create();
				var clientValue = SetNonNullClientValue(propertyAccount);
				var newMvbaValue = SetNonNullMvbaValue(propertyAccount);
				propertyAccount.MvbaSuitCauseNumber.ShouldBeEqualTo(newMvbaValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientSuitCauseNumber.ShouldBeEqualTo(clientValue);
				propertyAccount.GetSuitCauseNumber().ShouldBeEqualTo(newMvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNullMvbaValue__Should_set_the_value_in_the_correct_field_and_change_the_source_to_MVBA()
			{
				var propertyAccount = Create();
				var clientValue = SetNonNullClientValue(propertyAccount);
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaSuitCauseNumber.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientSuitCauseNumber.ShouldBeEqualTo(clientValue);
				propertyAccount.GetSuitCauseNumber().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_TaxOffice()
			{
				var propertyAccount = Create();
				SetNonNullClientValue(propertyAccount);
				var newClientValue = SetNonNullClientValue(propertyAccount, "bob");
				propertyAccount.ClientSuitCauseNumber.ShouldBeEqualTo(newClientValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaSuitCauseNumber.ShouldBeNull();
				propertyAccount.GetSuitCauseNumber().ShouldBeEqualTo(newClientValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNullClientValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_TaxOffice()
			{
				var propertyAccount = Create();
				SetNonNullClientValue(propertyAccount);
				SetNullClientValue(propertyAccount);
				propertyAccount.ClientSuitCauseNumber.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaSuitCauseNumber.ShouldBeNull();
				propertyAccount.GetSuitCauseNumber().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNonNullMvbaValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = Create();
				SetNonNullMvbaValue(propertyAccount);
				var newMvbaValue = SetNonNullMvbaValue(propertyAccount, "bob");
				propertyAccount.MvbaSuitCauseNumber.ShouldBeEqualTo(newMvbaValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientSuitCauseNumber.ShouldBeNull();
				propertyAccount.GetSuitCauseNumber().ShouldBeEqualTo(newMvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNullMvbaValue__Should_set_the_MVBA_value_field_to_NULL_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = Create();
				var clientValue = SetNonNullClientValue(propertyAccount);
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaSuitCauseNumber.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientSuitCauseNumber.ShouldBeEqualTo(clientValue);
				propertyAccount.GetSuitCauseNumber().ShouldBeNull();
			}


			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_MVBA()
			{
				// b/c we prefer our data to theirs
				var propertyAccount = Create();
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				var newClientValue = SetNonNullClientValue(propertyAccount);
				propertyAccount.ClientSuitCauseNumber.ShouldBeEqualTo(newClientValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.MvbaSuitCauseNumber.ShouldBeEqualTo(mvbaValue);
				propertyAccount.GetSuitCauseNumber().ShouldBeEqualTo(mvbaValue); // b/c we prefer our data
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNullClientValue__Should_set_the_TaxOffice_value_field_to_NULL_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = Create();
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				SetNullClientValue(propertyAccount);
				propertyAccount.ClientSuitCauseNumber.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.MvbaSuitCauseNumber.ShouldBeEqualTo(mvbaValue);
				propertyAccount.GetSuitCauseNumber().ShouldBeEqualTo(mvbaValue); // b/c we prefer our value
			}
		}
	}
}
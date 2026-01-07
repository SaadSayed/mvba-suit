using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

namespace SuitSystem.Tests.Core.Common.Messaging.SuitSystem.Messages
{
	[UsedImplicitly]
	public class PropertyAccountTests
	{
        private class TestBankruptcyPropertyAccount
		{
			public string LegalDescription { get; set; }
		}

        private class TestEnterprisePropertyAccount : ICanChangeMvbaAndClientFields
		{
            private List<PropertyAccountHistory> _history;
            private List<PropertyAccountHold> _holds;
            private Owner _taxRollOwner;
            public int? ClientJudgmentFromYear { get; set; }
			public int? ClientJudgmentToYear { get; set; }
            public string EnterprisePropertyAccountId { get; set; }
            public string AccountNumber { get; set; }
            public LegalInfo LegalInfo { get; set; }
			public int? MvbaJudgmentFromYear { get; set; }
			public int? MvbaJudgmentToYear { get; set; }
            public string Comments
            {
                get
                {
                    if (History.Count == 0)
                    {
                        return "";
                    }

                    var historyOrderedByCreateDateDescending = History
                        .Where(x => !x.DeletedDate.HasValue)
                        .OrderByDescending(y => y.CreateDate)
                        .ToList();
                    var comment = historyOrderedByCreateDateDescending.FirstOrDefault(y => y.TypeCode == PropertyAccountHistoryType.Comment.Description);
                    return comment?.Description;
                }
            }
            public List<PropertyAccountHistory> History
            {
                get => _history ?? (_history = new List<PropertyAccountHistory>());
                set => _history = value;
            }
            public List<PropertyAccountHold> Holds
            {
                get => _holds ?? (_holds = new List<PropertyAccountHold>());
                set => _holds = value;
            }
            public Owner MvbaOwner { get; set; }

			public void SetBankruptcyCaseNumber(string bankruptcyCaseNumber,
				InformationSource bankruptcyCaseNumberSource)
			{
				MvbaBankruptcyCaseNumber = bankruptcyCaseNumber;
			}

			public void SetBankruptcyCaseNumber(string bankruptcyCaseNumber, string bankruptcyCaseNumberSource)
			{
				MvbaBankruptcyCaseNumber = bankruptcyCaseNumber;
			}

			public void SetJudgmentDate(DateTime? judgmentDate, InformationSource suitInformationSource)
			{
				MvbaJudgmentDate = judgmentDate;
			}

			public void SetJudgmentDate(DateTime? judgmentDate, string suitInformationSource)
			{
				MvbaJudgmentDate = judgmentDate;
			}

			public void SetSitusAddress(Address situsAddress, InformationSource situsAddressSource)
			{
				MvbaSitusAddress = situsAddress;
			}

			public void SetSitusAddress(Address situsAddress, string situsAddressSource)
			{
				MvbaSitusAddress = situsAddress;
			}

			public void SetSuitCauseNumber(string suitCauseNumber, InformationSource suitCauseNumberSource)
			{
				MvbaSuitCauseNumber = suitCauseNumber;
			}

			public void SetSuitCauseNumber(string suitCauseNumber, string suitCauseNumberSource)
			{
				MvbaSuitCauseNumber = suitCauseNumber;
			}

            public Owner TaxRollOwner
            {
                get => _taxRollOwner ?? (_taxRollOwner = new Owner());
                set => _taxRollOwner = value;
            }
            public string BankruptcyInformationSource { get; private set; }

			public string ClientBankruptcyCaseNumber { get; set; }
			public DateTime? ClientJudgmentDate { get; set; }
			public Address ClientSitusAddress { get; set; }
			public string ClientSuitCauseNumber { get; set; }

			public string LegalInfoSource { get; private set; }
			public string MvbaBankruptcyCaseNumber { get; set; }
			public DateTime? MvbaJudgmentDate { get; set; }
			public string SitusAddressSource { get; private set; }

			public Address MvbaSitusAddress { get; set; }
			public string MvbaSuitCauseNumber { get; set; }
			public string SuitInformationSource { get; private set; }

			public string GetBankruptcyCaseNumber()
			{
				return MvbaBankruptcyCaseNumber ?? ClientBankruptcyCaseNumber;
			}

			public DateTime? GetJudgmentDate()
			{
				return MvbaJudgmentDate ?? ClientJudgmentDate;
			}

			public int? GetJudgmentFromYear()
			{
				return MvbaJudgmentFromYear ?? ClientJudgmentFromYear;
			}

			public int? GetJudgmentToYear()
			{
				return MvbaJudgmentToYear ?? ClientJudgmentToYear;
			}

			public Address GetSitusAddress()
			{
				return MvbaSitusAddress ?? ClientSitusAddress;
			}

			public string GetSuitCauseNumber()
			{
				return MvbaSuitCauseNumber ?? ClientSuitCauseNumber;
			}
		}

        private class TestPropertyAccountRow
		{
			// public string BankruptcyCaseNumber { get; set; }
			// public DateTime? JudgmentDate { get; set; }
			public LegalInfo LegalInfo { get; set; }
			// public Address SitusAddress { get; set; }
			// public string SuitCauseNumber { get; set; }
		}

		[TestFixture]
		public class When_asked_to_create_an_enterprise_property_account_id
		{
			[SetUp]
			public void BeforeEachTest()
			{
				_propertyAccount = new PropertyAccount();
			}

			private string _jurisdictionKey;
			private string _accountNumber;
			private string _enterpriseAccountId;
			private PropertyAccount _propertyAccount;

			private void A_null_jurisdiction_key()
			{
				_jurisdictionKey = null;
			}

			private void An_alpha_numeric_jurisdiction_key()
			{
				_jurisdictionKey = "L019C2";
			}

			private void An_alpha_numeric_account_number()
			{
				_accountNumber = "06180013301";
			}

			private void Jurisdiction_key_with_dashes_and_underscores()
			{
				_jurisdictionKey = "L0-19_C2";
			}

			private void Account_number_with_dashes_and_underscores()
			{
				_accountNumber = "0618-00,1-33_01";
			}

			private void A_null_account_number()
			{
				_accountNumber = null;
			}

			private void Asked_to_create_an_enterprise_propertyAccount_id()
			{
				_enterpriseAccountId =
					PropertyAccount.TryCreateEnterprisePropertyAccountId(_jurisdictionKey, _accountNumber);
			}

			private void Return_null()
			{
				_enterpriseAccountId.ShouldBeNull();
			}

			private void Return_valid_enterprise_id()
			{
				_enterpriseAccountId.ShouldBeEqualTo("L019C2_06180013301");
			}

			[Test][Retry(2)]
			public void
				Given_a_jurisdictionKey_with_alpha_numeric_characters__Should_return_valid_enterprise_id_without_any_characters_stripped()
			{
				Test.Given(_propertyAccount)
					.When(Asked_to_create_an_enterprise_propertyAccount_id)
					.With(An_alpha_numeric_jurisdiction_key)
					.With(An_alpha_numeric_account_number)
					.Should(Return_valid_enterprise_id)
					.Verify();
			}

			[Test][Retry(2)]
			public void
				Given_a_jurisdictionKey_with_non_alpha_numeric_characters__Should_return_valid_enterprise_id_with_non_alpha_numeric_characters_stripped()
			{
				Test.Given(_propertyAccount)
					.When(Asked_to_create_an_enterprise_propertyAccount_id)
					.With(Jurisdiction_key_with_dashes_and_underscores)
					.With(An_alpha_numeric_account_number)
					.Should(Return_valid_enterprise_id)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_account_number__Should_return_null()
			{
				Test.Given(_propertyAccount)
					.When(Asked_to_create_an_enterprise_propertyAccount_id)
					.With(A_null_account_number)
					.Should(Return_null)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_jurisdiction_key__Should_return_null()
			{
				Test.Given(_propertyAccount)
					.When(Asked_to_create_an_enterprise_propertyAccount_id)
					.With(A_null_jurisdiction_key)
					.Should(Return_null)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_a_null_jurisdiction_key_and_null_account_number__Should_return_null()
			{
				Test.Given(_propertyAccount)
					.When(Asked_to_create_an_enterprise_propertyAccount_id)
					.With(A_null_jurisdiction_key)
					.With(A_null_account_number)
					.Should(Return_null)
					.Verify();
			}

			[Test][Retry(2)]
			public void
				Given_an_account_number_with_non_alpha_numeric_characters__Should_return_valid_enterprise_id_with_non_alpha_numeric_characters_stripped()
			{
				Test.Given(_propertyAccount)
					.When(Asked_to_create_an_enterprise_propertyAccount_id)
					.With(An_alpha_numeric_jurisdiction_key)
					.With(Account_number_with_dashes_and_underscores)
					.Should(Return_valid_enterprise_id)
					.Verify();
			}

			[Test][Retry(2)]
			public void
				Given_jurisdiction_key_and_account_number_with_non_alpha_numeric_characters__Should_return_valid_enterprise_id_with_non_alpha_numeric_characters_stripped()
			{
				Test.Given(_propertyAccount)
					.When(Asked_to_create_an_enterprise_propertyAccount_id)
					.With(Jurisdiction_key_with_dashes_and_underscores)
					.With(Account_number_with_dashes_and_underscores)
					.Should(Return_valid_enterprise_id)
					.Verify();
			}
		}

		[TestFixture]
		public class When_asked_to_GetHashCode
		{
			[Test][Retry(2)]
			public void
				Property_account_with_only_MvbaBankruptcyCaseNumber__should_not_be_same_as_property_account_with_both_Mvba_and_Client_BankruptcyCaseNumber()
			{
				var mvba = new PropertyAccount();
				const string value = "aaa";
				mvba.SetBankruptcyCaseNumber(value, InformationSource.MVBA);

				var both = new PropertyAccount();
				both.SetBankruptcyCaseNumber(value, InformationSource.TaxOffice);
				both.SetBankruptcyCaseNumber(value, InformationSource.MVBA);

				mvba.GetHashCode().ShouldNotBeEqualTo(both.GetHashCode());
			}

			[Test][Retry(2)]
			public void
				Property_account_with_only_MvbaBankruptcyCaseNumber__should_not_be_same_as_property_account_with_only_ClientBankruptcyCaseNumber()
			{
				var mvba = new PropertyAccount();
				const string value = "aaa";
				mvba.SetBankruptcyCaseNumber(value, InformationSource.MVBA);

				var client = new PropertyAccount();
				client.SetBankruptcyCaseNumber(value, InformationSource.TaxOffice);

				mvba.GetHashCode().ShouldNotBeEqualTo(client.GetHashCode());
			}

			[Test][Retry(2)]
			public void
				Property_account_with_only_MvbaJudgmentDate__should_not_be_same_as_property_account_with_both_Mvba_and_Client_JudgmentDate()
			{
				var mvba = new PropertyAccount();
				var value = new DateTime(2018, 2, 2);
				mvba.SetJudgmentDate(value, InformationSource.MVBA);

				var both = new PropertyAccount();
				both.SetJudgmentDate(value, InformationSource.TaxOffice);
				both.SetJudgmentDate(value, InformationSource.MVBA);

				mvba.GetHashCode().ShouldNotBeEqualTo(both.GetHashCode());
			}

			[Test][Retry(2)]
			public void
				Property_account_with_only_MvbaJudgmentDate__should_not_be_same_as_property_account_with_only_ClientJudgmentDate()
			{
				var mvba = new PropertyAccount();
				var value = new DateTime(2018, 2, 2);
				mvba.SetJudgmentDate(value, InformationSource.MVBA);

				var client = new PropertyAccount();
				client.SetJudgmentDate(value, InformationSource.TaxOffice);

				mvba.GetHashCode().ShouldNotBeEqualTo(client.GetHashCode());
			}

			[Test][Retry(2)]
			public void
				Property_account_with_only_MvbaSitusAddress__should_not_be_same_as_property_account_with_both_Mvba_and_Client_SitusAddress()
			{
				var mvba = new PropertyAccount();
				var value = new Address {Street = "700 Jeffrey way", City = "Round Rock", State = "Texas"};
				mvba.SetSitusAddress(value, InformationSource.MVBA);

				var both = new PropertyAccount();
				both.SetSitusAddress(value, InformationSource.TaxOffice);
				both.SetSitusAddress(value, InformationSource.MVBA);

				mvba.GetHashCode().ShouldNotBeEqualTo(both.GetHashCode());
			}

			[Test][Retry(2)]
			public void
				Property_account_with_only_MvbaSitusAddress__should_not_be_same_as_property_account_with_only_ClientSitusAddress()
			{
				var mvba = new PropertyAccount();
				var address = new Address {Street = "700 Jeffrey Way", City = "Round Rock", State = "Texas"};
				mvba.SetSitusAddress(address, InformationSource.MVBA);

				var client = new PropertyAccount();
				client.SetSitusAddress(address, InformationSource.TaxOffice);
				mvba.GetHashCode().ShouldNotBeEqualTo(client.GetHashCode());
			}

			[Test][Retry(2)]
			public void
				Property_account_with_only_MvbaSuitCauseNumber__should_not_be_same_as_property_account_with_both_Mvba_and_Client_SuitCauseNumber()
			{
				var mvba = new PropertyAccount();
				const string value = "aaa";
				mvba.SetSuitCauseNumber(value, InformationSource.MVBA);

				var both = new PropertyAccount();
				both.SetSuitCauseNumber(value, InformationSource.TaxOffice);
				both.SetSuitCauseNumber(value, InformationSource.MVBA);

				mvba.GetHashCode().ShouldNotBeEqualTo(both.GetHashCode());
			}

			[Test][Retry(2)]
			public void
				Property_account_with_only_MvbaSuitCauseNumber__should_not_be_same_as_property_account_with_only_ClientSuitCauseNumber()
			{
				var mvba = new PropertyAccount();
				const string value = "aaa";
				mvba.SetSuitCauseNumber(value, InformationSource.MVBA);

				var client = new PropertyAccount();
				client.SetSuitCauseNumber(value, InformationSource.TaxOffice);

				mvba.GetHashCode().ShouldNotBeEqualTo(client.GetHashCode());
			}
		}

		[TestFixture]
		public class When_asked_to_MapTo_an_object_that_does_not_implement_ICanChangeMvbaAndClientFields
		{
			[Test][Retry(2)]
			public void Given_LegalDescription_is_in_the_ignore_list__Should_not_populate_LegalDescription()
			{
				var input = new PropertyAccount();
				const string expectedValue = "abc";
				input.LegalDescription = expectedValue;
				var result = input.MapTo<TestBankruptcyPropertyAccount>(x => x.LegalDescription);
				var value = result.LegalDescription;
				value.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_LegalDescription_is_not_in_the_ignore_list__Should_populate_LegalDescription()
			{
				var input = new PropertyAccount();
				const string expectedValue = "abc";
				input.LegalDescription = expectedValue;
				var result = input.MapTo<TestBankruptcyPropertyAccount>();
				var value = result.LegalDescription;
				value.ShouldBeEqualTo(expectedValue);
			}
		}

		[TestFixture]
		public class
			When_asked_to_MapTo_and_object_that_does_not_implement_ICanChangeMvbaAndClientFields_but_has_LegalInfo
		{
			[Test][Retry(2)]
			public void Given_LegalInfo_is_in_the_ignore_list__Should_not_populate_LegalInfo()
			{
				var input = new PropertyAccount {MvbaOwner = new Owner {Address = new Address()}};
				var expectedValue = new LegalInfo {Acres = 7};
				input.LegalInfo = expectedValue;
				var result = input.MapTo<TestPropertyAccountRow>(x => x.LegalInfo);
				var value = result.LegalInfo;
				value.ShouldBeNull();
			}

			[Test][Retry(2)]
			public void Given_LegalInfo_is_not_in_the_ignore_list__Should_populate_LegalInfo()
			{
				var input = new PropertyAccount {MvbaOwner = new Owner {Address = new Address()}};
				var expectedValue = new LegalInfo {Acres = 7};
				input.LegalInfo = expectedValue;
				var result = input.MapTo<TestPropertyAccountRow>();
				var value = result.LegalInfo;
				value.ShouldBeEqualTo(expectedValue);
			}
		}


		[TestFixture]
		public class When_asked_to_MapTo_and_object_that_implements_ICanChangeMvbaAndClientFields
		{
			[Test][Retry(2)]
			public void Given_BankruptcyCaseNumber_is_not_in_the_ignore_list__Should_populate_BankruptcyCaseNumber()
			{
				var input = new PropertyAccount();
				const string expectedValue = "abc";
				input.SetBankruptcyCaseNumber(expectedValue, InformationSource.MVBA);
				var result = input.MapTo<TestEnterprisePropertyAccount>();
				var value = result.GetBankruptcyCaseNumber();
				value.ShouldBeEqualTo(expectedValue);
			}

			[Test][Retry(2)]
			public void
				Given_BankruptcyCaseNumber_is_not_in_the_ignore_list_and_source_has_both_Mvba_and_Client_BankruptcyCaseNumber__Should_populate_both()
			{
				var input = new PropertyAccount();
				const string mvbaExpectedValue = "abc";
				const string clientExpectedValue = "def";
				input.SetBankruptcyCaseNumber(mvbaExpectedValue, InformationSource.MVBA);
				input.SetBankruptcyCaseNumber(clientExpectedValue, InformationSource.TaxOffice);
				var result = input.MapTo<TestEnterprisePropertyAccount>();
				result.MvbaBankruptcyCaseNumber.ShouldBeEqualTo(mvbaExpectedValue);
				result.ClientBankruptcyCaseNumber.ShouldBeEqualTo(clientExpectedValue);
				var value = result.GetBankruptcyCaseNumber();
				value.ShouldBeEqualTo(mvbaExpectedValue);
			}

			[Test][Retry(2)]
			public void Given_JudgmentDate_is_not_in_the_ignore_list__Should_populate_JudgmentDate()
			{
				var input = new PropertyAccount();
				var expectedValue = new DateTime(2018, 4, 25);
				input.SetJudgmentDate(expectedValue, InformationSource.MVBA);
				var result = input.MapTo<TestEnterprisePropertyAccount>();
				var value = result.GetJudgmentDate();
				value.ShouldBeEqualTo(expectedValue);
			}

			[Test][Retry(2)]
			public void
				Given_JudgmentDate_is_not_in_the_ignore_list_and_source_has_both_Mvba_and_Client_JudgmentDate__Should_populate_both()
			{
				var input = new PropertyAccount();
				var mvbaExpectedValue = new DateTime(2018, 4, 25);
				var clientExpectedValue = new DateTime(2018, 4, 1);
				input.SetJudgmentDate(mvbaExpectedValue, InformationSource.MVBA);
				input.SetJudgmentDate(clientExpectedValue, InformationSource.TaxOffice);
				var result = input.MapTo<TestEnterprisePropertyAccount>();
				result.MvbaJudgmentDate.ShouldBeEqualTo(mvbaExpectedValue);
				result.ClientJudgmentDate.ShouldBeEqualTo(clientExpectedValue);
				var value = result.GetJudgmentDate();
				value.ShouldBeEqualTo(mvbaExpectedValue);
			}

			[Test][Retry(2)]
			public void Given_JudgmentFromYear_is_not_in_the_ignore_list__Should_populate_JudgmentFromYear()
			{
				var input = new PropertyAccount();
				const int expectedValue = 2018;
				input.SetJudgmentFromYear(expectedValue, InformationSource.MVBA);
				var result = input.MapTo<TestEnterprisePropertyAccount>();
				var value = result.GetJudgmentFromYear();
				value.ShouldBeEqualTo(expectedValue);
			}

			[Test][Retry(2)]
			public void
				Given_JudgmentFromYear_is_not_in_the_ignore_list_and_source_has_both_Mvba_and_Client_JudgmentFromYear__Should_populate_both()
			{
				var input = new PropertyAccount();
				const int mvbaExpectedValue = 2018;
				const int clientExpectedValue = 2017;
				input.SetJudgmentFromYear(mvbaExpectedValue, InformationSource.MVBA);
				input.SetJudgmentFromYear(clientExpectedValue, InformationSource.TaxOffice);
				var result = input.MapTo<TestEnterprisePropertyAccount>();
				result.MvbaJudgmentFromYear.ShouldBeEqualTo(mvbaExpectedValue);
				result.ClientJudgmentFromYear.ShouldBeEqualTo(clientExpectedValue);
				var value = result.GetJudgmentFromYear();
				value.ShouldBeEqualTo(mvbaExpectedValue);
			}

			[Test][Retry(2)]
			public void Given_JudgmentToYear_is_not_in_the_ignore_list__Should_populate_JudgmentToYear()
			{
				var input = new PropertyAccount();
				const int expectedValue = 2018;
				input.SetJudgmentToYear(expectedValue, InformationSource.MVBA);
				var result = input.MapTo<TestEnterprisePropertyAccount>();
				var value = result.GetJudgmentToYear();
				value.ShouldBeEqualTo(expectedValue);
			}

			[Test][Retry(2)]
			public void
				Given_JudgmentToYear_is_not_in_the_ignore_list_and_source_has_both_Mvba_and_Client_JudgmentToYear__Should_populate_both()
			{
				var input = new PropertyAccount();
				const int mvbaExpectedValue = 2018;
				const int clientExpectedValue = 2017;
				input.SetJudgmentToYear(mvbaExpectedValue, InformationSource.MVBA);
				input.SetJudgmentToYear(clientExpectedValue, InformationSource.TaxOffice);
				var result = input.MapTo<TestEnterprisePropertyAccount>();
				result.MvbaJudgmentToYear.ShouldBeEqualTo(mvbaExpectedValue);
				result.ClientJudgmentToYear.ShouldBeEqualTo(clientExpectedValue);
				var value = result.GetJudgmentToYear();
				value.ShouldBeEqualTo(mvbaExpectedValue);
			}

			[Test][Retry(2)]
			public void Given_LegalInfo_is_not_in_the_ignore_list__Should_populate_LegalInfo()
			{
				var input = new PropertyAccount();
				var expectedValue = new LegalInfo {Acres = 7};
				input.LegalInfo = expectedValue;
				var result = input.MapTo<TestEnterprisePropertyAccount>();
				var value = result.LegalInfo;
				value.ShouldBeEqualTo(expectedValue);
			}

			[Test][Retry(2)]
			public void Given_SitusAddress_is_not_in_the_ignore_list__Should_populate_SitusAddress()
			{
				var input = new PropertyAccount();
				var expectedValue = new Address {Street = "Bob"};
				input.SetSitusAddress(expectedValue, InformationSource.MVBA);
				var result = input.MapTo<TestEnterprisePropertyAccount>();
				var value = result.GetSitusAddress();
				expectedValue.AddressType = AddressType.MVBA.Key;
				value.ShouldBeEqualTo(expectedValue);
			}

			[Test][Retry(2)]
			public void
				Given_SitusAddress_is_not_in_the_ignore_list_and_source_has_both_Mvba_and_Client_SitusAddress__Should_populate_both()
			{
				var input = new PropertyAccount();
				var mvbaExpectedValue = new Address {Street = "abc"};
				var clientExpectedValue = new Address {Street = "def"};
				input.SetSitusAddress(mvbaExpectedValue, InformationSource.MVBA);
				input.SetSitusAddress(clientExpectedValue, InformationSource.TaxOffice);
				var result = input.MapTo<TestEnterprisePropertyAccount>();
				mvbaExpectedValue.AddressType = AddressType.MVBA.Key;
				result.MvbaSitusAddress.ShouldBeEqualTo(mvbaExpectedValue);
				clientExpectedValue.AddressType = AddressType.TaxOffice.Key;
				result.ClientSitusAddress.ShouldBeEqualTo(clientExpectedValue);
				var value = result.GetSitusAddress();
				value.ShouldBeEqualTo(mvbaExpectedValue);
			}

			[Test][Retry(2)]
			public void
				Given_SuitCauseNumber_is_not_in_the_ignore_list_and_source_has_both_Mvba_and_Client_SuitCauseNumber__Should_populate_both()
			{
				var input = new PropertyAccount();
				const string mvbaExpectedValue = "abc";
				const string clientExpectedValue = "def";
				input.SetSuitCauseNumber(mvbaExpectedValue, InformationSource.MVBA);
				input.SetSuitCauseNumber(clientExpectedValue, InformationSource.TaxOffice);
				var result = input.MapTo<TestEnterprisePropertyAccount>();
				result.MvbaSuitCauseNumber.ShouldBeEqualTo(mvbaExpectedValue);
				result.ClientSuitCauseNumber.ShouldBeEqualTo(clientExpectedValue);
				var value = result.GetSuitCauseNumber();
				value.ShouldBeEqualTo(mvbaExpectedValue);
			}
		}

		[TestFixture]
		public class When_asked_to_set_SetBankruptcyCaseNumber
		{
			private const string ClientValue = "aaa";
			private const string NullValue = null;
			private const string MvbaValue = "old";

			private static PropertyAccount Create()
			{
				return new PropertyAccount();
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

			private static PropertyAccount Create()
			{
				return new PropertyAccount();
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
		public class When_asked_to_set_SetJudgmentFromYear
		{
			private const int ClientValue = 121;
			private const int MvbaValue = 243;
			private static readonly int? NullValue = null;

			private static int SetNonNullMvbaValue(PropertyAccount propertyAccount, int newMvbaValue = MvbaValue)
			{
				var source = InformationSource.MVBA;
				propertyAccount.SetJudgmentFromYear(newMvbaValue, source);
				return newMvbaValue;
			}

			private static void SetNullMvbaValue(PropertyAccount propertyAccount)
			{
				var source = InformationSource.MVBA;
				propertyAccount.SetJudgmentFromYear(NullValue, source);
			}

			private static int SetNonNullClientValue(PropertyAccount propertyAccount, int newClientValue = ClientValue)
			{
				var source = InformationSource.TaxOffice;
				propertyAccount.SetJudgmentFromYear(newClientValue, source);
				return newClientValue;
			}

			private static void SetNullClientValue(PropertyAccount propertyAccount)
			{
				var source = InformationSource.TaxOffice;
				propertyAccount.SetJudgmentFromYear(NullValue, source);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue__Should_set_the_value_in_the_correct_field_and_the_source_to_MVBA()
			{
				var propertyAccount = new PropertyAccount();
				var newMvbaValue = SetNonNullMvbaValue(propertyAccount);
				propertyAccount.MvbaJudgmentFromYear.ShouldBeEqualTo(newMvbaValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientJudgmentFromYear.ShouldBeNull();
				propertyAccount.GetJudgmentFromYear().ShouldBeEqualTo(newMvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNullMvbaValue__Should_set_the_MVBA_value_field_to_NULL_and_the_source_to_MVBA()
			{
				var propertyAccount = new PropertyAccount();
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaJudgmentFromYear.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientJudgmentFromYear.ShouldBeNull();
				propertyAccount.GetJudgmentFromYear().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_the_source_to_TaxOffice()
			{
				var propertyAccount = new PropertyAccount();
				var clientValue = SetNonNullClientValue(propertyAccount);
				propertyAccount.ClientJudgmentFromYear.ShouldBeEqualTo(clientValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaJudgmentFromYear.ShouldBeNull();
				propertyAccount.GetJudgmentFromYear().ShouldBeEqualTo(clientValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNullClientValue__Should_set_the_Client_value_field_to_NULL_and_the_source_to_TaxOffice()
			{
				var propertyAccount = new PropertyAccount();
				SetNullClientValue(propertyAccount);
				propertyAccount.ClientJudgmentFromYear.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaJudgmentFromYear.ShouldBeNull();
				propertyAccount.GetJudgmentFromYear().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNonNullMvbaValue__Should_set_the_value_in_the_correct_field_and_the_source_to_MVBA()
			{
				var propertyAccount = new PropertyAccount();
				var clientValue = SetNonNullClientValue(propertyAccount);
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				propertyAccount.MvbaJudgmentFromYear.ShouldBeEqualTo(mvbaValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientJudgmentFromYear.ShouldBeEqualTo(clientValue);
				propertyAccount.GetJudgmentFromYear().ShouldBeEqualTo(mvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNullMvbaValue__Should_set_the_value_in_the_correct_field_and_change_the_source_to_MVBA()
			{
				var propertyAccount = new PropertyAccount();
				var clientValue = SetNonNullClientValue(propertyAccount);
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaJudgmentFromYear.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey); // b/c we prefer our value
				propertyAccount.ClientJudgmentFromYear.ShouldBeEqualTo(clientValue);
				propertyAccount.GetJudgmentFromYear().ShouldBeNull();
			}


			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_TaxOffice()
			{
				var propertyAccount = new PropertyAccount();
				SetNonNullClientValue(propertyAccount);
				var newClientValue = SetNonNullClientValue(propertyAccount, 800);
				propertyAccount.ClientJudgmentFromYear.ShouldBeEqualTo(newClientValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaJudgmentFromYear.ShouldBeNull();
				propertyAccount.GetJudgmentFromYear().ShouldBeEqualTo(newClientValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNullClientValue__Should_set_the_value_in_the_correct_field_and_leave_source_as_TaxOffice()
			{
				var propertyAccount = new PropertyAccount();
				SetNonNullClientValue(propertyAccount);
				SetNullClientValue(propertyAccount);
				propertyAccount.ClientJudgmentFromYear.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaJudgmentFromYear.ShouldBeNull();
				propertyAccount.GetJudgmentFromYear().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNonNullMvbaValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = new PropertyAccount();
				SetNonNullMvbaValue(propertyAccount);
				var newMvbaValue = SetNonNullMvbaValue(propertyAccount, 800);
				propertyAccount.MvbaJudgmentFromYear.ShouldBeEqualTo(newMvbaValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientJudgmentFromYear.ShouldBeNull();
				propertyAccount.GetJudgmentFromYear().ShouldBeEqualTo(newMvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNullMvbaValue__Should_set_the_MVBA_value_field_to_NULL_and_leave_source_as_MVBA()
			{
				var propertyAccount = new PropertyAccount();
				SetNonNullMvbaValue(propertyAccount);
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaJudgmentFromYear.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientJudgmentFromYear.ShouldBeNull();
				propertyAccount.GetJudgmentFromYear().ShouldBeNull();
			}


			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_MVBA()
			{
				// b/c we prefer our data to theirs
				var propertyAccount = new PropertyAccount();
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				var newClientValue = SetNonNullClientValue(propertyAccount);
				propertyAccount.ClientJudgmentFromYear.ShouldBeEqualTo(newClientValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.MvbaJudgmentFromYear.ShouldBeEqualTo(mvbaValue);
				propertyAccount.GetJudgmentFromYear().ShouldBeEqualTo(mvbaValue); // b/c we prefer our data
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNullClientValue__Should_set_the_TaxOffice_value_field_to_NULL_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = new PropertyAccount();
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				SetNullClientValue(propertyAccount);
				propertyAccount.ClientJudgmentFromYear.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.MvbaJudgmentFromYear.ShouldBeEqualTo(mvbaValue);
				propertyAccount.GetJudgmentFromYear().ShouldBeEqualTo(mvbaValue); // b/c we prefer our value
			}
		}

		[TestFixture]
		public class When_asked_to_set_SetJudgmentToYear
		{
			private const int ClientValue = 121;
			private const int MvbaValue = 243;
			private static readonly int? NullValue = null;

			private static int SetNonNullMvbaValue(PropertyAccount propertyAccount, int newMvbaValue = MvbaValue)
			{
				var source = InformationSource.MVBA;
				propertyAccount.SetJudgmentToYear(newMvbaValue, source);
				return newMvbaValue;
			}

			private static void SetNullMvbaValue(PropertyAccount propertyAccount)
			{
				var source = InformationSource.MVBA;
				propertyAccount.SetJudgmentToYear(NullValue, source);
			}

			private static int SetNonNullClientValue(PropertyAccount propertyAccount, int newClientValue = ClientValue)
			{
				var source = InformationSource.TaxOffice;
				propertyAccount.SetJudgmentToYear(newClientValue, source);
				return newClientValue;
			}

			private static void SetNullClientValue(PropertyAccount propertyAccount)
			{
				var source = InformationSource.TaxOffice;
				propertyAccount.SetJudgmentToYear(NullValue, source);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue__Should_set_the_value_in_the_correct_field_and_the_source_to_MVBA()
			{
				var propertyAccount = new PropertyAccount();
				var newMvbaValue = SetNonNullMvbaValue(propertyAccount);
				propertyAccount.MvbaJudgmentToYear.ShouldBeEqualTo(newMvbaValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientJudgmentToYear.ShouldBeNull();
				propertyAccount.GetJudgmentToYear().ShouldBeEqualTo(newMvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNullMvbaValue__Should_set_the_MVBA_value_field_to_NULL_and_the_source_to_MVBA()
			{
				var propertyAccount = new PropertyAccount();
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaJudgmentToYear.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientJudgmentToYear.ShouldBeNull();
				propertyAccount.GetJudgmentToYear().ShouldBeNull();
			}


			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_the_source_to_TaxOffice()
			{
				var propertyAccount = new PropertyAccount();
				var newClientValue = SetNonNullClientValue(propertyAccount);
				propertyAccount.ClientJudgmentToYear.ShouldBeEqualTo(newClientValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaJudgmentToYear.ShouldBeNull();
				propertyAccount.GetJudgmentToYear().ShouldBeEqualTo(newClientValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNullClientValue__Should_set_the_MVBA_value_field_to_NULL_and_the_source_to_TaxOffice()
			{
				var propertyAccount = new PropertyAccount();
				SetNullClientValue(propertyAccount);
				propertyAccount.ClientJudgmentToYear.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaJudgmentToYear.ShouldBeNull();
				propertyAccount.GetJudgmentToYear().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNonNullMvbaValue__Should_set_the_value_in_the_correct_field_and_the_source_to_MVBA()
			{
				var propertyAccount = new PropertyAccount();
				var clientValue = SetNonNullClientValue(propertyAccount);
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				propertyAccount.MvbaJudgmentToYear.ShouldBeEqualTo(mvbaValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource
					.MvbaKey); // b/c we prefer our data
				propertyAccount.ClientJudgmentToYear.ShouldBeEqualTo(clientValue);
				propertyAccount.GetJudgmentToYear().ShouldBeEqualTo(mvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNullMvbaValue__Should_set_the_value_in_the_correct_field_and_change_the_source_to_MVBA()
			{
				var propertyAccount = new PropertyAccount();
				var clientValue = SetNonNullClientValue(propertyAccount);
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaJudgmentToYear.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource
					.MvbaKey); // b/c we prefer our data
				propertyAccount.ClientJudgmentToYear.ShouldBeEqualTo(clientValue);
				propertyAccount.GetJudgmentToYear().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_TaxOffice()
			{
				var propertyAccount = new PropertyAccount();
				SetNonNullClientValue(propertyAccount);
				var newClientValue = SetNonNullClientValue(propertyAccount, 800);
				propertyAccount.ClientJudgmentToYear.ShouldBeEqualTo(newClientValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaJudgmentToYear.ShouldBeNull();
				propertyAccount.GetJudgmentToYear().ShouldBeEqualTo(newClientValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullClientValue_then_SetNullClientValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_TaxOffice()
			{
				var propertyAccount = new PropertyAccount();
				SetNonNullClientValue(propertyAccount);
				SetNullClientValue(propertyAccount);
				propertyAccount.ClientJudgmentToYear.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.TaxOfficeKey);
				propertyAccount.MvbaJudgmentToYear.ShouldBeNull();
				propertyAccount.GetJudgmentToYear().ShouldBeNull();
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNonNullMvbaValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = new PropertyAccount();
				SetNonNullMvbaValue(propertyAccount);
				var newMvbaValue = SetNonNullMvbaValue(propertyAccount, 800);
				propertyAccount.MvbaJudgmentToYear.ShouldBeEqualTo(newMvbaValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.ClientJudgmentToYear.ShouldBeNull();
				propertyAccount.GetJudgmentToYear().ShouldBeEqualTo(newMvbaValue);
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNullMvbaValue__Should_set_the_MVBA_value_field_to_NULL_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = new PropertyAccount();
				SetNonNullMvbaValue(propertyAccount);
				SetNullMvbaValue(propertyAccount);
				propertyAccount.MvbaJudgmentToYear.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey); // b/c MVBA is sticky
				propertyAccount.ClientJudgmentToYear.ShouldBeNull();
				propertyAccount.GetJudgmentToYear().ShouldBeNull();
			}


			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNonNullClientValue__Should_set_the_value_in_the_correct_field_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = new PropertyAccount();
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				var clientValue = SetNonNullClientValue(propertyAccount);
				propertyAccount.ClientJudgmentToYear.ShouldBeEqualTo(clientValue);
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource
					.MvbaKey); // b/c we prefer our data
				propertyAccount.MvbaJudgmentToYear.ShouldBeEqualTo(mvbaValue);
				propertyAccount.GetJudgmentToYear().ShouldBeEqualTo(mvbaValue); // b/c we prefer our data
			}

			[Test][Retry(2)]
			public void
				Given_SetNonNullMvbaValue_then_SetNullClientValue__Should_set_the_TaxOffice_value_field_to_NULL_and_leave_the_source_as_MVBA()
			{
				var propertyAccount = new PropertyAccount();
				var mvbaValue = SetNonNullMvbaValue(propertyAccount);
				SetNullClientValue(propertyAccount);
				propertyAccount.ClientJudgmentToYear.ShouldBeNull();
				propertyAccount.SuitInformationSource.ShouldBeEqualTo(InformationSource.MvbaKey);
				propertyAccount.MvbaJudgmentToYear.ShouldBeEqualTo(mvbaValue);
				propertyAccount.GetJudgmentToYear().ShouldBeEqualTo(mvbaValue); // b/c we prefer our value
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
			
			private static PropertyAccount Create()
			{
				return new PropertyAccount();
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
			
			private static PropertyAccount Create()
			{
				return new PropertyAccount();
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
			
			private static PropertyAccount Create()
			{
				return new PropertyAccount();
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
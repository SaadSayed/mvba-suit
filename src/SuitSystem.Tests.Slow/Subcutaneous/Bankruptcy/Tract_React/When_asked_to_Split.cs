using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Tract_React
{
    [TestFixture]
    public class When_asked_to_Split : SubcutaneousIntegrationTestBase
    {
        private const string PropertyAccountLegalDescription = "Joe's Tools";
        private BankruptcyTract _tract;
        private BankruptcyCase _case;
        private SplitBankruptcyTractsReact.Request _model;
        private Jurisdiction _jurisdiction;
        private BankruptcyPropertyAccount _propertyAccount1;
        private BankruptcyPropertyAccount _propertyAccount2;

        protected override void Before_Each_Test()
        {
            _tract = GetBankruptcyTract();
            _model = new SplitBankruptcyTractsReact.Request
            {
                Id = _tract.Id.ToString()
            };
            _jurisdiction = NewTestObject.Jurisdiction();
        }

        [Test][Retry(2)]
        public void Given_an_inactive_bankruptcy_tract__should_return_an_error_alert__should_return_an_error_alert()
        {
            Given_an_inactive_tract();
            SubcutaneousBankruptcyTractsReactControllerWrapper.Split(_model, "The Tract is inactive. It cannot be split.", false);
        }

        [Test][Retry(2)]
        public void Given_empty_list_of_bankruptcy_property_account_ids__should_return_an_error_alert()
        {
            Given_an_empty_list_of_bankruptcyPropertyAccountIds();
            SubcutaneousBankruptcyTractsReactControllerWrapper.Split(_model, "No Property Accounts selected to split.", false);
        }

        [Test][Retry(2)]
        public void Given_bankruptcy_tract_with_only_one_bankruptcy_property_account__should_return_an_error_alert()
        {
            Given_a_BankruptcyTract_with_only_one_property_account();
            SubcutaneousBankruptcyTractsReactControllerWrapper.Split(_model, "There is only one Property Account. There is no need to split it.", false);
        }

        [Test][Retry(2)]
        public void Given_a_bankruptcy_tract_with_two_property_accounts_with_same_account_number__should_return_an_error_alert()
        {
            Given_duplicate_account_numbers();
            SubcutaneousBankruptcyTractsReactControllerWrapper.Split(_model, "Cannot split Property Accounts with the same Account Number A1234 into separate Tracts.", false);
        }

        [Test][Retry(2)]
        public void Given_valid_bankruptcy_tract_with_two_property_accounts__should_split_the_tracts()
        {
            Given_a_valid_list_of_bankruptcyPropertyAccountIds();
            var splitResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Split(_model);
            Should_split_the_bankruptcy_tract_into_two_tracts();
            splitResult.ShouldNotBeNull();
        }

        private void Should_split_the_bankruptcy_tract_into_two_tracts()
        {
            _case.BankruptcyTracts.Count.ShouldBeEqualTo(2);
            _case.BankruptcyTracts.Select(x => x.AccountNumber).Any(x => x == _propertyAccount1.AccountNumber).ShouldBeTrue();
            _case.BankruptcyTracts.Select(x => x.AccountNumber).Any(x => x == _propertyAccount2.AccountNumber).ShouldBeTrue();
            _propertyAccount1.BankruptcyTract.AccountNumber.ShouldNotBeEqualTo(_propertyAccount2.AccountNumber);
        }

        private void Given_a_BankruptcyTract_with_only_one_property_account()
        {
            var bankruptcyPropertyAccount = GetBankruptcyPropertyAccount1();
            _tract.BankruptcyPropertyAccounts.Add(bankruptcyPropertyAccount);
            Repository.Save(bankruptcyPropertyAccount);
            _model.ItemIds = new List<string>
            {
                bankruptcyPropertyAccount.Id.ToString()
            };
        }

        private void Given_an_inactive_tract()
        {
            _tract.Inactive = true;
            Repository.Save(_tract);
            _model.ItemIds = new List<string>();
        }

        private void Given_an_empty_list_of_bankruptcyPropertyAccountIds()
        {
            _model.ItemIds = new List<string>();
        }

        private static BankruptcyTract GetBankruptcyTract()
        {
            var tract = new BankruptcyTract
            {
                AccountNumber = "A1234/A2345",
                LegalDescription = PropertyAccountLegalDescription,
                DisplayOrderNumber = 2
            };

            Repository.Save(tract);
            return tract;
        }

        private BankruptcyPropertyAccount GetBankruptcyPropertyAccount1()
        {
            var bankruptcyPropertyAccount = new BankruptcyPropertyAccount
            {
                AccountNumber = "A1234",
                LegalDescription = "LD1",
                Jurisdiction = _jurisdiction
            };
            _tract.BankruptcyPropertyAccounts.Add(bankruptcyPropertyAccount);
            Repository.Save(bankruptcyPropertyAccount);
            return bankruptcyPropertyAccount;
        }

        private BankruptcyPropertyAccount GetBankruptcyPropertyAccount2()
        {
            var bankruptcyPropertyAccount = new BankruptcyPropertyAccount
            {
                AccountNumber = "A2345",
                LegalDescription = "LD2",
                Jurisdiction = _jurisdiction
            };
            _tract.BankruptcyPropertyAccounts.Add(bankruptcyPropertyAccount);
            Repository.Save(bankruptcyPropertyAccount);
            return bankruptcyPropertyAccount;
        }

        private void Given_a_valid_list_of_bankruptcyPropertyAccountIds()
        {
            _case = new BankruptcyCase
            {
                CaseNumber = "abc123",
                ChapterType = ChapterType.Chapter11,
                Court = NewTestObject.BankruptcyCourt(),
                DateFiled = new DateTime(2013, 1, 11)
            };

            Repository.Save(_case);
            _case.BankruptcyTracts.Add(_tract);
            Repository.Save(_case);

            _propertyAccount1 = GetBankruptcyPropertyAccount1();
            _propertyAccount2 = GetBankruptcyPropertyAccount2();
            _model.ItemIds = new List<string>
            {
                _propertyAccount1.Id.ToString(),
                _propertyAccount2.Id.ToString()
            };
        }

        private void Given_duplicate_account_numbers()
        {
            _propertyAccount1 = GetBankruptcyPropertyAccount1();
            _propertyAccount2 = new BankruptcyPropertyAccount
            {
                AccountNumber = "A1234",
                LegalDescription = "LD1",
                Jurisdiction = NewTestObject.Jurisdiction()
            };
            _tract.BankruptcyPropertyAccounts.Add(_propertyAccount2);
            Repository.Save(_propertyAccount2);
            _model.ItemIds = new List<string>
            {
                _propertyAccount1.Id.ToString()
            };
        }
    }
}
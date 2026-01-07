using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Tract_Angular
{
    [TestFixture]
    public class When_asked_to_Split : SubcutaneousIntegrationTestBase
    {
        private const string PropertyAccountLegalDescription = "Joe's Tools";
        private BankruptcyTract _tract;
        private BankruptcyCase _case;
        private Alert _result;
        private SplitBankruptcyTractAngular _bankruptcyTractService;
        private SplitBankruptcyTractsAngular.Request _model;
        private Jurisdiction _jurisdiction;
        private BankruptcyPropertyAccount _propertyAccount1;
        private BankruptcyPropertyAccount _propertyAccount2;

        protected override void Before_Each_Test()
        {
            _bankruptcyTractService = IoCUtility.GetInstance<SplitBankruptcyTractAngular>();
            _tract = GetBankruptcyTract();
            _model = new SplitBankruptcyTractsAngular.Request
            {
                Id = _tract.Id.ToString()
            };
            _jurisdiction = NewTestObject.Jurisdiction();
        }

        [Test][Retry(2)]
        public void Given_an_inactive_bankruptcy_tract()
        {
            Inactive_tract();
            SubcutaneousBankruptcyTractControllerWrapper.Split(_model, "Bankruptcy Tract is inactive.", false);
        }

        [Test][Retry(2)]
        public void Given_empty_list_of_bankruptcy_property_account_ids()
        {
            Empty_list_of_bankruptcyPropertyAccountIds();
            SubcutaneousBankruptcyTractControllerWrapper.Split(_model, "No Property Accounts selected to split", false);
        }

        [Test][Retry(2)]
        public void Given_bankruptcy_tract_with_only_one_bankruptcy_property_account()
        {
            BankruptcyTract_with_only_one_property_account();
            SubcutaneousBankruptcyTractControllerWrapper.Split(_model, "There is only one property account. There is no need to split it.", false);
        }

        [Test][Retry(2)]
        public void Given_a_bankruptcy_tract_with_two_property_accounts_with_same_account_number()
        {
            Duplicate_account_numbers();
            SubcutaneousBankruptcyTractControllerWrapper.Split(_model, "Cannot split Account Number A1234 into separate tracts", false);
        }

        [Test][Retry(2)]
        public void Given_valid_bankruptcy_tract_with_two_property_accounts()
        {
            Test.Given(_bankruptcyTractService)
                .When(Asked_to_split_bankruptcy_tract)
                .With(Valid_list_of_bankruptcyPropertyAccountIds)
                .Should(Split_the_bankruptcy_tract_into_two_tracts)
                .Should(Return_success_notification)
                .Verify();
        }

        private void Split_the_bankruptcy_tract_into_two_tracts()
        {
            _case.BankruptcyTracts.Count.ShouldBeEqualTo(2);
            _case.BankruptcyTracts.Select(x => x.AccountNumber).Any(x => x == _propertyAccount1.AccountNumber).ShouldBeTrue();
            _case.BankruptcyTracts.Select(x => x.AccountNumber).Any(x => x == _propertyAccount2.AccountNumber).ShouldBeTrue();
            _propertyAccount1.BankruptcyTract.AccountNumber.ShouldNotBeEqualTo(_propertyAccount2.AccountNumber);
        }

        private void BankruptcyTract_with_only_one_property_account()
        {
            var bankruptcyPropertyAccount = GetBankruptcyPropertyAccount1();
            _tract.BankruptcyPropertyAccounts.Add(bankruptcyPropertyAccount);
            Repository.Save(bankruptcyPropertyAccount);
            _model.ItemIds = new List<string>
            {
                bankruptcyPropertyAccount.Id.ToString()
            };
        }

        private void Asked_to_split_bankruptcy_tract()
        {
            _result = SubcutaneousBankruptcyTractControllerWrapper.Split(_model).Alert;
        }

        private void Inactive_tract()
        {
            _tract.Inactive = true;
            Repository.Save(_tract);
            _model.ItemIds = new List<string>();
        }

        private void Empty_list_of_bankruptcyPropertyAccountIds()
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

        private void Return_success_notification()
        {
            _result.IsSuccess().ShouldBeTrue(_result.ToString());
        }

        private void Valid_list_of_bankruptcyPropertyAccountIds()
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

        private void Duplicate_account_numbers()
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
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
    public class When_asked_to_Merge : SubcutaneousIntegrationTestBase
    {
        private const string PropertyAccountLegalDescription = "Joe's Tools";
        private BankruptcyCase _case;
        private MergeBankruptcyTractsReact.Request _model;

        protected override void Before_Each_Test()
        {
            _case = GetCase();
            _model = new MergeBankruptcyTractsReact.Request
            {
                Id = _case.Id.ToString()
            };
        }

        [Test][Retry(2)]
        public void Given_empty_list_of_bankruptcy_property_account_ids__should_return_an_error_alert()
        {
            Empty_list_of_bankruptcyPropertyAccountIds();
            SubcutaneousBankruptcyTractsReactControllerWrapper.Merge(_model, "No Property Accounts to merge", false);
        }

        [Test][Retry(2)]
        public void Given_bankruptcy_property_account_ids_of_one_bankruptcy_tract__should_return_an_error_alert()
        {
            One_tract_with_multiple_property_accounts();
            SubcutaneousBankruptcyTractsReactControllerWrapper.Merge(_model, "Cannot Merge property accounts within the same bankruptcy tract.", false);
        }

        [Test][Retry(2)]
        public void Given_bankruptcy_property_account_ids_with_duplicate_account_numbers_in_existing_bankruptcy_tracts__should_return_an_error_alert()
        {
            Duplicate_account_numbers_in_tracts();
            SubcutaneousBankruptcyTractsReactControllerWrapper.Merge(_model, "Bankruptcy Tract cannot be merged. Newly formed bankruptcy tract would have duplicate Account Numbers: A1/A2", false);
        }

        [Test][Retry(2)]
        public void Given_a_bankruptcy_tract_with_two_property_accounts_with_same_account_number__should_return_an_error_alert()
        {
            Duplicate_account_numbers_within_bankruptcy_tract();
            SubcutaneousBankruptcyTractsReactControllerWrapper.Merge(_model, "Cannot split Account Number A2 into multiple tracts", false);
        }

        [Test][Retry(2)]
        public void Given_two_bankruptcy_tracts_one_with_two_property_accounts_and_the_other_with_one_property_account()
        {
            Given_two_tracts_one_two_accounts_and_the_other_with_one();
            var mergeResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Merge(_model);
            mergeResult.ShouldNotBeNull();
            Should_return_two_bankruptcy_tracts();
        }

        [Test][Retry(2)]
        public void Given_a_bankruptcy_tract_with_two_property_accounts_with_same_account_number_ignoring_leading_zeroes__should_return_an_error_alert()
        {
            Duplicate_account_numbers_with_leading_zeroes_within_tract();
            SubcutaneousBankruptcyTractsReactControllerWrapper.Merge(_model, "Cannot split Account Number A2 into multiple tracts", false);
        }

        [Test][Retry(2)]
        public void Given_valid_bankruptcy_property_account_ids_have_selected_legal_description()
        {
            Given_a_valid_list_of_bankruptcyPropertyAccountIds();
            With_selected_PropertyDescription();
            var mergeResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Merge(_model);
            mergeResult.ShouldNotBeNull();
            Should_add_newly_merged_tracts_to_case();
            Should_set_selected_PropertyDescription();
            Should_not_affect_the_disabled_tracts();
            Should_renumber_disabled_tracts_to_the_end();
        }

        private void Should_add_newly_merged_tracts_to_case()
        {
            var resultAccountNumbers = _case.ActiveTracts.Select(x => x.AccountNumber).ToList();
            resultAccountNumbers.Count.ShouldBeEqualTo(1);
            resultAccountNumbers.FirstOrDefault().ShouldBeEqualTo("A1/A2/A3/A4");
        }

        private void One_tract_with_multiple_property_accounts()
        {
            var tract1 = GetBankruptcyTract1();
            tract1.AccountNumber = "A1/A2";
            _case.BankruptcyTracts.Add(tract1);
            Repository.Save(tract1);

            var bankruptcyPropertyAccounts = new List<BankruptcyPropertyAccount>
                                         {
                                             BankruptcyPropertyAccount("A1", PropertyAccountLegalDescription, "AN1", tract1),
                                             BankruptcyPropertyAccount("A2", "L2", "AN2", tract1)
                                         };

            _model.Id = _case.Id.ToString();
            _model.ItemIds = bankruptcyPropertyAccounts.Select(x => x.Id.ToString()).ToList();
        }

        private void Duplicate_account_numbers_in_tracts()
        {
            var tract2 = GetBankruptcyTract2();
            tract2.AccountNumber = "A1";
            tract2.Inactive = true;
            _case.BankruptcyTracts.Add(tract2);
            Repository.Save(tract2);

            var tract1 = GetBankruptcyTract1();
            tract1.AccountNumber = "A1/A2";
            _case.BankruptcyTracts.Add(tract1);
            Repository.Save(tract1);

            var tract3 = GetBankruptcyTract1();
            tract3.AccountNumber = "A1/A2";
            _case.BankruptcyTracts.Add(tract3);
            Repository.Save(tract3);

            var bankruptcyPropertyAccounts = new List<BankruptcyPropertyAccount>
                                         {
                                             BankruptcyPropertyAccount("A1", PropertyAccountLegalDescription, "AN1", tract1),
                                             BankruptcyPropertyAccount("A2", "L2", "AN2", tract1),
                                             BankruptcyPropertyAccount("A1", "L3", "AN3", tract2)
                                         };

            _model.Id = _case.Id.ToString();
            _model.ItemIds = bankruptcyPropertyAccounts.Select(x => x.Id.ToString()).ToList();
        }

        private void Duplicate_account_numbers_within_bankruptcy_tract()
        {
            var tract2 = GetBankruptcyTract2();
            tract2.AccountNumber = "A1";
            tract2.Inactive = true;
            _case.BankruptcyTracts.Add(tract2);
            Repository.Save(tract2);

            var tract1 = GetBankruptcyTract1();
            tract1.AccountNumber = "A2/A3";
            _case.BankruptcyTracts.Add(tract1);
            Repository.Save(tract1);

            var bankruptcyPropertyAccount1 = BankruptcyPropertyAccount("A1", PropertyAccountLegalDescription, "AN1", tract1);
            var bankruptcyPropertyAccount2 = BankruptcyPropertyAccount("A2", "L2", "AN2", tract2);
            BankruptcyPropertyAccount("A2", "L3", "AN3", tract2);

            _model.Id = _case.Id.ToString();
            _model.ItemIds = new List<string>
                {
                    bankruptcyPropertyAccount1.Id.ToString(),
                    bankruptcyPropertyAccount2.Id.ToString()
                };
        }

        private void Given_two_tracts_one_two_accounts_and_the_other_with_one()
        {
            _case.BankruptcyTracts.Clear();
            Repository.Save(_case);

            var tract1 = GetBankruptcyTract1();
            tract1.AccountNumber = "A1";
            _case.BankruptcyTracts.Add(tract1);
            Repository.Save(tract1);

            var tract2 = GetBankruptcyTract2();
            tract2.AccountNumber = "A2/A3";
            tract2.Inactive = true;
            _case.BankruptcyTracts.Add(tract2);
            Repository.Save(tract2);


            var bankruptcyPropertyAccount1 = BankruptcyPropertyAccount("A1", PropertyAccountLegalDescription, "AN1", tract1);
            var bankruptcyPropertyAccount2 = BankruptcyPropertyAccount("A2", "L2", "AN2", tract2);
            BankruptcyPropertyAccount("A3", "L3", "AN3", tract2);

            _model.Id = _case.Id.ToString();
            _model.ItemIds = new List<string>
                {
                    bankruptcyPropertyAccount1.Id.ToString(),
                    bankruptcyPropertyAccount2.Id.ToString()
                };
        }

        private void Duplicate_account_numbers_with_leading_zeroes_within_tract()
        {
            var tract2 = GetBankruptcyTract2();
            tract2.AccountNumber = "A1";
            tract2.Inactive = true;
            _case.BankruptcyTracts.Add(tract2);
            Repository.Save(tract2);

            var tract1 = GetBankruptcyTract1();
            tract1.AccountNumber = "A2/A3";
            _case.BankruptcyTracts.Add(tract1);
            Repository.Save(tract1);

            var bankruptcyPropertyAccount1 = BankruptcyPropertyAccount("A1", PropertyAccountLegalDescription, "AN1", tract1);
            var bankruptcyPropertyAccount2 = BankruptcyPropertyAccount("A2", "L2", "AN2", tract2);
            BankruptcyPropertyAccount("000A2", "L3", "AN3", tract2);

            _model.Id = _case.Id.ToString();
            _model.ItemIds = new List<string>
                {
                    bankruptcyPropertyAccount1.Id.ToString(),
                    bankruptcyPropertyAccount2.Id.ToString()
                };
        }

        private void Empty_list_of_bankruptcyPropertyAccountIds()
        {
            _model.ItemIds = new List<string>();
        }

        private static BankruptcyCase GetCase()
        {
            var @case = new BankruptcyCase
            {
                CaseNumber = "abc123",
                ChapterType = ChapterType.Chapter11,
                Court = NewTestObject.BankruptcyCourt(),
                DateFiled = new DateTime(2013, 1, 11)
            };
            Repository.Save(@case);
            @case.BankruptcyTracts.Add(new BankruptcyTract
            {
                AccountNumber = "disabled",
                Inactive = true,
                DisplayOrderNumber = 1
            });

            var caseEvent = new BankruptcyCaseEvent
            {
                BankruptcyCase = @case,
                CreateDate = new DateTime(2014, 5, 21),
                CreatedBy = new User(),
                Details = "this is a comment",
                Event = BankruptcyCaseEventType.Comment,
                EventDate = new DateTime(2014, 5, 21)
            };
            Repository.Save(caseEvent);
            @case.BankruptcyCaseHistory.Add(caseEvent);

            return @case;
        }

        private static BankruptcyTract GetBankruptcyTract1()
        {
            return new BankruptcyTract
            {
                AccountNumber = "A1/A2"
            };
        }

        private static BankruptcyTract GetBankruptcyTract2()
        {
            return new BankruptcyTract
            {
                AccountNumber = "A3/A4"
            };
        }

        private void Should_set_selected_PropertyDescription()
        {
            var tract = _case.ActiveTracts.FirstOrDefault();
            tract?.LegalDescription.ShouldBeEqualTo(_model.PropertyDescription);
        }

        private void Should_not_affect_the_disabled_tracts()
        {
            _case.InactiveTracts.Count.ShouldBeEqualTo(1);
        }

        private void Should_renumber_disabled_tracts_to_the_end()
        {
            var maxActiveTractDisplayOrderNumber = _case.BankruptcyTracts.Where(x => !x.Inactive).Max(x => x.DisplayOrderNumber);
            _case.BankruptcyTracts.Where(x => x.Inactive).All(x => x.DisplayOrderNumber > maxActiveTractDisplayOrderNumber).ShouldBeTrue();
        }

        private void Should_return_two_bankruptcy_tracts()
        {
            _case.BankruptcyTracts.Count.ShouldBeEqualTo(2);
            _case.BankruptcyTracts.Select(x => x.AccountNumber).ShouldContainAllInOrder(new[] { "A3", "A1/A2" });
        }

        private static BankruptcyPropertyAccount BankruptcyPropertyAccount(string accountNumber, string legalDescription, string assessedName, BankruptcyTract tract)
        {
            var tractPropertyAccount = NewTestObject.BankruptcyPropertyAccount(
                x => x.AccountNumber = accountNumber,
                x => x.LegalDescription = legalDescription,
                x => x.AssessedName = assessedName,
                x => x.BankruptcyTract = tract);
            Repository.Save(tractPropertyAccount);

            return tractPropertyAccount;
        }

        private void With_selected_PropertyDescription()
        {
            _model.PropertyDescription = "Legal Description "+Guid.NewGuid();
        }

        private void Given_a_valid_list_of_bankruptcyPropertyAccountIds()
        {
            _case = GetCase();

            var tract1 = GetBankruptcyTract1();
            _case.BankruptcyTracts.Add(tract1);
            Repository.Save(tract1);

            var tract2 = GetBankruptcyTract2();
            _case.BankruptcyTracts.Add(tract2);
            Repository.Save(tract2);

            var bankruptcyPropertyAccounts = new List<BankruptcyPropertyAccount>
                                         {
                                             BankruptcyPropertyAccount("A1", PropertyAccountLegalDescription, "AN1", tract1),
                                             BankruptcyPropertyAccount("A2", "L2", "AN2", tract1),
                                             BankruptcyPropertyAccount("A3", "L3", "AN3", tract2),
                                             BankruptcyPropertyAccount("A4", "L4", "AN4", tract2)
                                         };

            _model.Id = _case.Id.ToString();
            _model.ItemIds = bankruptcyPropertyAccounts.Select(x => x.Id.ToString()).ToList();
        }
    }
}
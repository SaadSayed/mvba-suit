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
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Tract_Angular
{
    [TestFixture]
    public class When_asked_to_Merge : SubcutaneousIntegrationTestBase
    {
        private const string PropertyAccountLegalDescription = "Joe's Tools";
        private BankruptcyCase _case;
        private Alert _result;
        private MergeBankruptcyTractsAngular _bankruptcyTractAngularService;
        private MergeTractsModel _model;

        protected override void Before_Each_Test()
        {
            _bankruptcyTractAngularService = IoCUtility.GetInstance<MergeBankruptcyTractsAngular>();
            _case = GetCase();
            _model = new MergeTractsModel
            {
                Id = _case.Id,
            };
        }

        [Test][Retry(2)]
        public void Given_empty_list_of_bankruptcy_property_account_ids()
        {
            Empty_list_of_bankruptcyPropertyAccountIds();
            SubcutaneousBankruptcyTractControllerWrapper.Merge(_model, "No Property Accounts to merge", false);
        }

        [Test][Retry(2)]
        public void Given_bankruptcy_property_account_ids_of_one_bankruptcy_tract()
        {
            One_tract_with_multiple_property_accounts();
            SubcutaneousBankruptcyTractControllerWrapper.Merge(_model, "Cannot Merge property accounts within the same bankruptcy tract.", false);
        }

        [Test][Retry(2)]
        public void Given_bankruptcy_property_account_ids_with_duplicate_account_numbers_in_existing_bankruptcy_tracts()
        {
            Duplicate_account_numbers_in_tracts();
            SubcutaneousBankruptcyTractControllerWrapper.Merge(_model, "Bankruptcy Tract cannot be merged. Newly formed bankruptcy tract would have duplicate Account Numbers: A1/A2", false);
        }

        [Test][Retry(2)]
        public void Given_a_bankruptcy_tract_with_two_property_accounts_with_same_account_number()
        {
            Duplicate_account_numbers_within_bankruptcy_tract();
            SubcutaneousBankruptcyTractControllerWrapper.Merge(_model, "Cannot split Account Number A2 into multiple tracts", false);
        }

        [Test][Retry(2)]
        public void Given_two_bankruptcy_tracts_one_with_two_property_accounts_and_the_other_with_one_property_account()
        {
            Test.Given(_bankruptcyTractAngularService)
                .When(Asked_to_merge_bankruptcy_tracts)
                .With(Two_tracts_one_two_accounts_and_the_other_with_one)
                .Should(Return_success_notification)
                .Should(Return_two_bankruptcy_tracts)
                .Verify();
        }

        [Test][Retry(2)]
        public void Given_a_bankruptcy_tract_with_two_property_accounts_with_same_account_number_ignoring_leading_zeroes()
        {
            Duplicate_account_numbers_with_leading_zeroes_within_tract();
            SubcutaneousBankruptcyTractControllerWrapper.Merge(_model, "Cannot split Account Number A2 into multiple tracts", false);
        }

        [Test][Retry(2)]
        public void Given_valid_bankruptcy_property_account_ids_have_selected_legal_description()
        {
            Test.Given(_bankruptcyTractAngularService)
                .When(Asked_to_merge_bankruptcy_tracts)
                .With(Valid_list_of_bankruptcyPropertyAccountIds)
                .With(With_selected_legal_description)
                .Should(Add_newly_merged_tracts_to_case)
                .Should(Return_success_notification)
                .Should(set_selected_legal_description)
                .Should(Not_affect_the_disabled_tracts)
                .Should(Renumber_disabled_tracts_to_the_end)
                .Verify();
        }

        private void Add_newly_merged_tracts_to_case()
        {
            var resultAccountNumbers = _case.ActiveTracts.Select(x => x.AccountNumber).ToList();
            resultAccountNumbers.Count.ShouldBeEqualTo(1);
            resultAccountNumbers.FirstOrDefault().ShouldBeEqualTo("A1/A2/A3/A4");
        }

        private void Asked_to_merge_bankruptcy_tracts()
        {
            _result = SubcutaneousBankruptcyTractControllerWrapper.Merge(_model).Alert;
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

            _model.Id = _case.Id;
            _model.ItemIds = bankruptcyPropertyAccounts.Select(x => x.Id).ToList();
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

            _model.Id = _case.Id;
            _model.ItemIds = bankruptcyPropertyAccounts.Select(x => x.Id).ToList();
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

            _model.Id = _case.Id;
            _model.ItemIds = new List<int>
                {
                    bankruptcyPropertyAccount1.Id,
                    bankruptcyPropertyAccount2.Id
                };
        }

        private void Two_tracts_one_two_accounts_and_the_other_with_one()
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

            _model.Id = _case.Id;
            _model.ItemIds = new List<int>
                {
                    bankruptcyPropertyAccount1.Id,
                    bankruptcyPropertyAccount2.Id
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

            _model.Id = _case.Id;
            _model.ItemIds = new List<int>
                {
                    bankruptcyPropertyAccount1.Id,
                    bankruptcyPropertyAccount2.Id
                };
        }

        private void Empty_list_of_bankruptcyPropertyAccountIds()
        {
            _model.ItemIds = new List<int>();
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

        private void set_selected_legal_description()
        {
            var tract = _case.ActiveTracts.FirstOrDefault();
            tract?.LegalDescription.ShouldBeEqualTo(_model.LegalDescription.SelectedValue?.Key);
        }

        private void Not_affect_the_disabled_tracts()
        {
            _case.InactiveTracts.Count.ShouldBeEqualTo(1);
        }

        private void Renumber_disabled_tracts_to_the_end()
        {
            var maxActiveTractDisplayOrderNumber = _case.BankruptcyTracts.Where(x => !x.Inactive).Max(x => x.DisplayOrderNumber);
            _case.BankruptcyTracts.Where(x => x.Inactive).All(x => x.DisplayOrderNumber > maxActiveTractDisplayOrderNumber).ShouldBeTrue();
        }

        private void Return_two_bankruptcy_tracts()
        {
            _case.BankruptcyTracts.Count.ShouldBeEqualTo(2);
            _case.BankruptcyTracts.Select(x => x.AccountNumber).ShouldContainAllInOrder(new[] { "A3", "A1/A2" });
        }

        private void Return_success_notification()
        {
            _result.IsSuccess().ShouldBeTrue(_result.ToString());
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

        private void With_selected_legal_description()
        {
            _model.LegalDescription.SelectedValue = SelectOptionsForTractsMergeAngular.GetLegalDescriptionItem(new Tract{LegalDescription = "Legal Description"});
        }

        private void Valid_list_of_bankruptcyPropertyAccountIds()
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

            _model.Id = _case.Id;
            _model.ItemIds = bankruptcyPropertyAccounts.Select(x => x.Id).ToList();
        }
    }
}
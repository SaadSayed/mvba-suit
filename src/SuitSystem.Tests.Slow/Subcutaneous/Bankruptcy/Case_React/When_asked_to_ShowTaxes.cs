using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core.PacerData;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_React
{
    [TestFixture]
    public class When_asked_to_ShowTaxes : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }

        [Test][Retry(2)]
        public void Given_invalid_Id__Should_return_error_alert()
        {
            SubcutaneousBankruptcyCaseReactControllerWrapper.ShowTaxes("1000000", "Unable to find Bankruptcy Case with id '1000000'.", false, 404);
        }

        public static string CreateBankruptcy()
        {
            TestObjects.GetOrCreateBankruptcyCourt(State.Texas, "Northern", null, "Amarillo"); // PacerDataFileNames.BonnieWhite

            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var caseNumber = new Random().Next(1111111, 9999999).ToString();
            model.CaseNumber = caseNumber;

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model); // implicit
            return saveResult.Id;
        }

        [Test][Retry(2)]
        public void Given_Bankruptcy_without_tracts__should_succeed()
        {
            var bankruptcyId = CreateBankruptcy();
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.ShowTaxes(bankruptcyId);
            result.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_Bankruptcy_without_tracts__should_set_TaxesLastChecked()
        {
            var bankruptcyId = CreateBankruptcy();
            SubcutaneousBankruptcyCaseReactControllerWrapper.ShowTaxes(bankruptcyId); // causes the update

            var bankruptcyCase = IoCUtility.GetInstance<IMediator>().GetBankruptcyCase(bankruptcyId.ToInt32());
            bankruptcyCase.TaxesLastChecked.HasValue.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_Bankruptcy_with_tracts_but_without_property_accounts__should_succeed()
        {
            var bankruptcyId = CreateBankruptcy();
            var tractResult = AddTract(bankruptcyId);

            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.ShowTaxes(bankruptcyId);
            result.ShouldNotBeNull();
            result.Tracts.Count.ShouldBeEqualTo(1);
            var tract = result.Tracts.First();
            tract.Id.ShouldBeEqualTo(tractResult.Id);
        }

        public static BankruptcyTractReactModel AddTract(string bankruptcyId)
        {
            var newTractModel = new CreateBankruptcyTractReact.Request();
            Tract_React.Common.SetRequiredFields(newTractModel, bankruptcyId);
            var tractResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(newTractModel);
            return tractResult;
        }

        [Test][Retry(2)]
        public void Given_Bankruptcy_with_tracts_and_property_accounts_but_without_tax_records__should_succeed()
        {
            var bankruptcyId = CreateBankruptcy();
            var tractResult = AddTract(bankruptcyId);
            var propertyAccountReactModel = AddPropertyAccount(tractResult);

            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.ShowTaxes(bankruptcyId);
            result.ShouldNotBeNull();
            result.Tracts.Count.ShouldBeEqualTo(1);
            var tract = result.Tracts.First();
            tract.PropertyAccounts.Count.ShouldBeEqualTo(1);
            var propertyAccount = tract.PropertyAccounts.First();
            propertyAccount.Id.ShouldBeEqualTo(propertyAccountReactModel.Id);
        }

        public static BankruptcyPropertyAccountReactModel AddPropertyAccount(BankruptcyTractReactModel tractResult)
        {
            var newPropertyAccount = new CreateBankruptcyPropertyAccountReact.Request();
            PropertyAccounts_React.Common.SetRequiredFields(newPropertyAccount, tractResult);
            var propertyAccountResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(newPropertyAccount);
            return propertyAccountResult;
        }

        [Test][Retry(2)]
        public void Given_Bankruptcy_with_tax_records_but_not_linked_to_an_Enterprise_Property_Account__should_succeed()
        {
            var bankruptcyId = CreateBankruptcy();
            var tractResult = AddTract(bankruptcyId);
            var propertyAccountResult = AddPropertyAccount(tractResult);

            AddTaxRecord(propertyAccountResult);

            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.ShowTaxes(bankruptcyId);
            result.ShouldNotBeNull();
        }

        public static BankruptcyPropertyAccountReactModel AddTaxRecord(BankruptcyPropertyAccountReactModel propertyAccountResult)
        {
            var subjurisdiction = TestObjects.AnySubjurisdiction;
            var delinquencyDate = new DateTime(2011, 8, 29);
            const int taxYear = 2009;
            const decimal baseTax = 121.50m;

            var taxRecord = new RequestAddTaxRecordModel
            {
                SubjurisdictionKey = subjurisdiction.Key,
                TaxYear = taxYear.ToString(),
                BaseTax = baseTax.ToString(),
                DelinquencyDate = delinquencyDate.ToIso8601String(),
                IsEstimate = false
            };
            var request = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request
            {
                PropertyAccountId = propertyAccountResult.Id,
                TaxRecords = new List<RequestAddTaxRecordModel>
                {
                    taxRecord
                }
            };
            return SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(request);
        }

        [Test][Retry(2)]
        public void Given_Bankruptcy_with_tax_records_that_are_linked_to_an_Enterprise_Property_Account__should_succeed()
        {
            var bankruptcyId = CreateBankruptcy();
            var tractResult = AddTract(bankruptcyId);
            var propertyAccountResult = AddPropertyAccount(tractResult);

            AddTaxRecord(propertyAccountResult);

            var propertyAccount = IoCUtility.GetInstance<IMediator>().GetBankruptcyPropertyAccount(propertyAccountResult.Id.ToInt32());
            propertyAccount.EnterprisePropertyAccountId = "Foo"; // pretend property account is linked to client records
            
            var result = SubcutaneousBankruptcyCaseReactControllerWrapper.ShowTaxes(bankruptcyId);
            result.ShouldNotBeNull();
            result.BankruptcyCaseId.ShouldBeEqualTo(bankruptcyId);
            result.Tracts.ShouldNotBeNull();
        }
    }
}
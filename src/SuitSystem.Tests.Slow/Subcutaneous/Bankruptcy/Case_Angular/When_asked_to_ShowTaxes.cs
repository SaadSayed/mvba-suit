using System;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Tests.Core.PacerData;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_Angular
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
            SubcutaneousBankruptcyCaseControllerWrapper.ShowTaxes("1000000", "Unable to find Bankruptcy Case with id '1000000'.", false, 404);
        }

        private static string CreateBankruptcy()
        {
            TestObjects.GetOrCreateBankruptcyCourt(State.Texas, "Northern", null, "Amarillo"); // PacerDataFileNames.BonnieWhite

            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var caseNumber = new Random().Next(1111111, 9999999).ToString();
            model.CaseNumber = caseNumber;

            var saveResult = SubcutaneousBankruptcyCaseControllerWrapper.Save(model); // implicit
            return saveResult.Id;
        }

        [Test][Retry(2)]
        public void Given_Bankruptcy_without_tracts__should_set_CanUpdateTaxes_to_false()
        {
            var bankruptcyId = CreateBankruptcy();
            var result = SubcutaneousBankruptcyCaseControllerWrapper.ShowTaxes(bankruptcyId);
            result.ShouldNotBeNull();
            result.CanUpdateTaxes.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_Bankruptcy_without_tracts__should_set_TaxesLastChecked()
        {
            var bankruptcyId = CreateBankruptcy();
            SubcutaneousBankruptcyCaseControllerWrapper.ShowTaxes(bankruptcyId); // causes the update

            var bankruptcyCase = IoCUtility.GetInstance<IMediator>().GetBankruptcyCase(bankruptcyId.ToInt32());
            bankruptcyCase.TaxesLastChecked.HasValue.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_Bankruptcy_with_tracts_but_without_property_accounts__should_set_CanUpdateTaxes_to_false()
        {
            var bankruptcyId = CreateBankruptcy();
            AddTract(bankruptcyId);

            var result = SubcutaneousBankruptcyCaseControllerWrapper.ShowTaxes(bankruptcyId);
            result.ShouldNotBeNull();
            result.CanUpdateTaxes.ShouldBeFalse();
        }

        private static BankruptcyTractAngularModel AddTract(string bankruptcyId)
        {
            var newTractModel = SubcutaneousBankruptcyTractControllerWrapper.New(bankruptcyId);
            Tract_Angular.Common.SetRequiredFields(newTractModel, bankruptcyId);
            var tractResult = SubcutaneousBankruptcyTractControllerWrapper.Save(newTractModel);
            return tractResult;
        }

        [Test][Retry(2)]
        public void Given_Bankruptcy_with_tracts_and_property_accounts_but_without_tax_records__should_set_CanUpdateTaxes_to_false()
        {
            var bankruptcyId = CreateBankruptcy();
            var tractResult = AddTract(bankruptcyId);
            AddPropertyAccount(tractResult);

            var result = SubcutaneousBankruptcyCaseControllerWrapper.ShowTaxes(bankruptcyId);
            result.ShouldNotBeNull();
            result.CanUpdateTaxes.ShouldBeFalse();
        }

        private static BankruptcyPropertyAccountAngularModel AddPropertyAccount(BankruptcyTractAngularModel tractResult)
        {
            var newPropertyAccount = SubcutaneousBankruptcyPropertyAccountControllerWrapper.New(tractResult.Id);
            PropertyAccounts_Angular.Common.SetRequiredFields(newPropertyAccount, tractResult);
            var propertyAccountResult = SubcutaneousBankruptcyPropertyAccountControllerWrapper.Save(newPropertyAccount);
            return propertyAccountResult;
        }

        [Test][Retry(2)]
        public void Given_Bankruptcy_with_tax_records_but_not_linked_to_an_Enterprise_Property_Account__should_set_CanUpdateTaxes_to_false()
        {
            var bankruptcyId = CreateBankruptcy();
            var tractResult = AddTract(bankruptcyId);
            var propertyAccountResult = AddPropertyAccount(tractResult);

            AddTaxRecord(propertyAccountResult);

            var result = SubcutaneousBankruptcyCaseControllerWrapper.ShowTaxes(bankruptcyId);
            result.ShouldNotBeNull();
            result.CanUpdateTaxes.ShouldBeFalse();
        }

        private static void AddTaxRecord(BankruptcyPropertyAccountAngularModel propertyAccountResult)
        {
            var subjurisdiction = TestObjects.AnySubjurisdiction;
            var delinquencyDate = new DateTime(2011, 8, 29);
            const int taxYear = 2009;
            const decimal baseTax = 121.50m;

            var taxRecord = new TaxRecordAngularModel
            {
                SubjurisdictionId = subjurisdiction.Id,
                TaxYear = taxYear,
                BaseTax = baseTax,
                DelinquencyDate = delinquencyDate,
                IsEstimate = false
            };
            propertyAccountResult.AddTaxRecords.Add(taxRecord);
            SubcutaneousBankruptcyPropertyAccountControllerWrapper.Update(propertyAccountResult);
        }

        [Test][Retry(2)]
        public void Given_Bankruptcy_with_tax_records_that_are_linked_to_an_Enterprise_Property_Account__should_set_CanUpdateTaxes_to_true()
        {
            var bankruptcyId = CreateBankruptcy();
            var tractResult = AddTract(bankruptcyId);
            var propertyAccountResult = AddPropertyAccount(tractResult);

            AddTaxRecord(propertyAccountResult);

            var propertyAccount = IoCUtility.GetInstance<IMediator>().GetBankruptcyPropertyAccount(propertyAccountResult.Id.ToInt32());
            propertyAccount.EnterprisePropertyAccountId = "Foo"; // pretend property account is linked to client records
            
            var result = SubcutaneousBankruptcyCaseControllerWrapper.ShowTaxes(bankruptcyId);
            result.ShouldNotBeNull();
            result.CanUpdateTaxes.ShouldBeTrue();
        }
    }
}
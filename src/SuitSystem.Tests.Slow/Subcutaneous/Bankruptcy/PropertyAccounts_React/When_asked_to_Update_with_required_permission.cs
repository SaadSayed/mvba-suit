using System;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_React
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private EnterprisePropertyAccount _account;

        protected override void Before_First_Test()
        {
            base.Before_First_Test();
            _account = Common.GetRandomEnterprisePropertyAccount();
        }

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyPropertyAccountsReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var createModel = new UpdateBankruptcyPropertyAccountReact.Request();

            var model = createModel.MapToRequest<BankruptcyPropertyAccountReactModel>();
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(model, expectSuccess: false);
        }

        private void SetEnterprisePropertyAccountId(IHaveCreateBankruptcyPropertyAccountFields model)
        {
            model.EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId;
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_AccountNumber__should_return_an_error_alert()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            createModel.AccountNumber = "";

            var model = createModel.MapToRequest<BankruptcyPropertyAccountReactModel>();

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_PropertyTypeKey__should_use_the_default()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            createResult.PropertyType = new KeyAndDescriptionReactModel("", "");
            var updateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult);
            var propertyAccountType = PropertyAccountType.GetDefault();
            updateResult.PropertyType.Key.ShouldBeEqualTo(propertyAccountType.Key);
            updateResult.PropertyType.Description.ShouldBeEqualTo(propertyAccountType.Description);
        }
        
        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_JurisdictionKey__should_return_an_error_alert()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            createResult.Jurisdiction = new KeyAndDescriptionReactModel("", "");
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_JurisdictionKey__should_return_an_error_alert()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            createResult.Jurisdiction = new KeyAndDescriptionReactModel("6x", "");
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult); // implicit
        }

        [Test][Retry(2)]
        public void Given_AccountNumber_longer_than_maximum__should_return_an_error_alert()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            createResult.AccountNumber = new string('x', BankruptcyPropertyAccountMap.AccountNumberMaxLength + 1);
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_GeoNumber_longer_than_maximum__should_return_an_error_alert()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            createResult.GeoNumber = new string('x', BankruptcyPropertyAccountMap.GeoNumberMaxLength + 1);
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_AccountNumber_only_contains_spaces__should_return_an_error_alert()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            createResult.AccountNumber = " ";
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            var updateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult);
            updateResult.Id.ShouldNotBeNullOrEmpty();
            updateResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_AccountNumber_that_is_unique_on_the_case__should_populate_the_value_in_the_result()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            var updateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult);
            updateResult.AccountNumber.ShouldBeEqualTo(createModel.AccountNumber);
        }

        [Test][Retry(2)]
        public void Given_AccountNumber_that_exists_in_another_tract_on_the_case__should_return_an_error_result()
        {
            var createModel1 = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel1);
            SetEnterprisePropertyAccountId(createModel1);

            var createResult1 = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel1);

            var createModel2 = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel2);

            // move tract2 to the same case as tract1
            var mediator = IoCUtility.GetInstance<IMediator>();
            var bankruptcyTract1 = mediator.GetBankruptcyTract(createResult1.TractId);
            var bankruptcyTract2 = mediator.GetBankruptcyTract(createModel2.TractId);
            bankruptcyTract2.BankruptcyCase.BankruptcyTracts.Remove(bankruptcyTract2); // remove tract from old case
            bankruptcyTract2.BankruptcyCase = bankruptcyTract1.BankruptcyCase; // put both tracts on the same case

            // add the new property account
            var createResult2 = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel2);

            // try update its account number to that of property account 1 - which is on a different tract
            createResult2.AccountNumber = createModel1.AccountNumber;

            // should fail because property accounts with the same account number must be on the same tract - https://github.com/mvbalaw/mvba-suit/issues/813
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult2, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_PropertyTypeKey__should_return_an_error_alert()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            createResult.PropertyType = new KeyAndDescriptionReactModel(Guid.NewGuid().ToString(), "");
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult, expectSuccess: false);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_TractId()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            var updateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult);
            updateResult.TractId.ShouldBeEqualTo(createModel.TractId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsActive()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            var updateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult);
            updateResult.IsActive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_GeoNumber()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            createResult.GeoNumber = "kl";
            var updateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult);
            updateResult.GeoNumber.ShouldBeEqualTo(createResult.GeoNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ShowMois()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(createModel.JurisdictionKey);
            var expectMois = jurisdiction.BaseTaxType == BaseTaxType.Mois;

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            var updateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult);
            updateResult.ShowMOIS.ShouldBeEqualTo(expectMois);

            jurisdiction.BaseTaxType = expectMois ? BaseTaxType.Total : BaseTaxType.Mois;
            expectMois = jurisdiction.BaseTaxType == BaseTaxType.Mois;
            updateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult);
            updateResult.ShowMOIS.ShouldBeEqualTo(expectMois);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyDescription_from_EnterprisePropertyAccount()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            var updateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult);
            updateResult.PropertyDescription.ShouldBeEqualTo(_account.LegalDescription);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_EnterprisePropertyAccountId()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            var updateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult);
            updateResult.EnterprisePropertyAccountId.ShouldBeEqualTo(_account.EnterprisePropertyAccountId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JurisdictionKey()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            var updateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult);
            
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(createModel.JurisdictionKey);
            updateResult.Jurisdiction.Key.ShouldBeEqualTo(createModel.JurisdictionKey);
            updateResult.Jurisdiction.Description.ShouldBeEqualTo(jurisdiction.ContractSortName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxRecords_from_EnterprisePropertyAccount()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            var updateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult);
            updateResult.TaxRecords.ShouldNotBeNull();
            var nonTotalTaxRecords = updateResult.TaxRecords.Where(x => !x.IsSubTotal && !x.IsTotal).ToList();
            nonTotalTaxRecords.Count.ShouldBeEqualTo(_account.TaxRecords.Count, createModel.EnterprisePropertyAccountId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsTractActive()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            var updateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult);
            updateResult.IsTractActive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SitusAddress_from_EnterprisePropertyAccount()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            SetEnterprisePropertyAccountId(createModel);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            var updateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Update(createResult);
            updateResult.SitusAddress.ShouldBeEqualToAddress(_account.ClientSitusAddress);
        }

    }
}
using System;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_React
{
    [TestFixture]
    public class When_asked_to_Create_with_EnterprisePropertyAccountId_with_required_permission : SubcutaneousIntegrationTestBase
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
            var model = new CreateBankruptcyPropertyAccountReact.Request();

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode:404);
        }

        private void SetEnterprisePropertyAccountId(IHaveCreateBankruptcyPropertyAccountFields model)
        {
            _account.EnterprisePropertyAccountId.ShouldNotBeNullOrEmpty();
            model.EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId;
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_AccountNumber__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            model.AccountNumber = "";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_PropertyTypeKey__should_use_the_default()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            model.PropertyTypeKey = "";

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var propertyAccountType = PropertyAccountType.GetDefault();
            createResult.PropertyType.Key.ShouldBeEqualTo(propertyAccountType.Key);
            createResult.PropertyType.Description.ShouldBeEqualTo(propertyAccountType.Description);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_TractId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            model.TractId = "";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_TractId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            model.TractId = "6x";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_JurisdictionKey__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            model.JurisdictionKey = "";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_JurisdictionKey__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            model.JurisdictionKey = "6x";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_AccountNumber_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            model.AccountNumber = new string('x', BankruptcyPropertyAccountMap.AccountNumberMaxLength + 1);

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_GeoNumber_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            model.GeoNumber = new string('x', BankruptcyPropertyAccountMap.GeoNumberMaxLength + 1);

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_AccountNumber_only_contains_spaces__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            model.AccountNumber = " ";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_AccountNumber__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.AccountNumber.ShouldBeEqualTo(model.AccountNumber);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_PropertyTypeKey__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            model.PropertyTypeKey = Guid.NewGuid().ToString();

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess:false);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_TractId()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.TractId.ShouldBeEqualTo(model.TractId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsActive()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.IsActive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_GeoNumber()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            model.GeoNumber = "kl";

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.GeoNumber.ShouldBeEqualTo(model.GeoNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ShowMois()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(model.JurisdictionKey);
            var expected = jurisdiction.BaseTaxType == BaseTaxType.Mois;

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.ShowMOIS.ShouldBeEqualTo(expected);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyDescription_from_EnterprisePropertyAccount()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.PropertyDescription.ShouldBeEqualTo(_account.LegalDescription);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_EnterprisePropertyAccountId()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.EnterprisePropertyAccountId.ShouldBeEqualTo(_account.EnterprisePropertyAccountId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JurisdictionKey()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.Jurisdiction.Key.ShouldBeEqualTo(model.JurisdictionKey);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(model.JurisdictionKey);
            createResult.Jurisdiction.Description.ShouldBeEqualTo(jurisdiction.ContractSortName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxRecords_from_EnterprisePropertyAccount()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var nonTotalTaxRecords = createResult.TaxRecords.Where(x => !x.IsSubTotal && !x.IsTotal).ToList();
            nonTotalTaxRecords.Count.ShouldBeEqualTo(_account.TaxRecords.Count, model.EnterprisePropertyAccountId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsTractActive()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.IsTractActive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SitusAddress_from_EnterprisePropertyAccount()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.SitusAddress.ShouldBeEqualToAddress(_account.ClientSitusAddress);
        }

        [Test][Retry(2)]
        public void Given_the_Case_already_has_a_PropertyAccount_with_the_same_Jurisdiction_and_AccountNumber__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess:false);
        }

    }
}

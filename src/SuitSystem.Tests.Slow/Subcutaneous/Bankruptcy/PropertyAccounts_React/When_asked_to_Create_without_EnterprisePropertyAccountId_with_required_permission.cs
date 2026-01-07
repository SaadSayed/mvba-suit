using System;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;


namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_React
{
    [TestFixture]
    public class When_asked_to_Create_without_EnterprisePropertyAccountId_with_required_permission : SubcutaneousIntegrationTestBase
    {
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

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_AccountNumber__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            model.AccountNumber = "";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_PropertyTypeKey__should_populate_the_default_in_the_result()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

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

            model.TractId = "";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_TractId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            model.TractId = "6x";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_JurisdictionKey__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            model.JurisdictionKey = "";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_JurisdictionKey__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            model.JurisdictionKey = "6x";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_AccountNumber_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            model.AccountNumber = new string('x', BankruptcyPropertyAccountMap.AccountNumberMaxLength + 1);

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_GeoNumber_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            model.GeoNumber = new string('x', BankruptcyPropertyAccountMap.GeoNumberMaxLength + 1);

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_AccountNumber_only_contains_spaces__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            model.AccountNumber = " ";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_AccountNumber__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.AccountNumber.ShouldBeEqualTo(model.AccountNumber);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_PropertyTypeKey__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            model.PropertyTypeKey = Guid.NewGuid().ToString();

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess:false);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_TractId()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.TractId.ShouldBeEqualTo(model.TractId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsActive()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.IsActive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_GeoNumber()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            model.GeoNumber = "kl";

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.GeoNumber.ShouldBeEqualTo(model.GeoNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ShowMois()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(model.JurisdictionKey);
            var expected = jurisdiction.BaseTaxType == BaseTaxType.Mois;

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.ShowMOIS.ShouldBeEqualTo(expected);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyDescription()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.PropertyDescription.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_EnterprisePropertyAccountId()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.EnterprisePropertyAccountId.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JurisdictionKey()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(model.JurisdictionKey);
            createResult.Jurisdiction.Key.ShouldBeEqualTo(model.JurisdictionKey);
            createResult.Jurisdiction.Description.ShouldBeEqualTo(jurisdiction.ContractSortName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxRecords()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.TaxRecords.Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsTractActive()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.IsTractActive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SitusAddress()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            createResult.SitusAddress.ShouldBeEqualToAddress(new ReactUsAddressModel());
        }

        [Test][Retry(2)]
        public void Given_the_Case_already_has_an_active_PropertyAccount_with_the_same_AccountNumber_and_Jurisdiction__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_the_Case_already_has_an_active_PropertyAccount_with_the_same_AccountNumber_but_different_Jurisdiction_in_a_different_Tract__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);

            var mediator = IoCUtility.GetInstance<IMediator>();
            var bankruptcyTract1 = mediator.GetBankruptcyTract(createResult.TractId);

            var model2 = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model2);
            var bankruptcyTract2 = mediator.GetBankruptcyTract(model2.TractId);
            var tractResultBefore = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(bankruptcyTract2.Id.ToString());
            bankruptcyTract2.BankruptcyCase.BankruptcyTracts.Remove(bankruptcyTract2); // remove tract from old case
            bankruptcyTract2.BankruptcyCase = bankruptcyTract1.BankruptcyCase; // both tracts on same case
            model2.AccountNumber = model.AccountNumber; // same account number
            model2.JurisdictionKey = TestObjects.GetOrCreateJurisdiction(model.JurisdictionKey + "9").Key; // different jurisdictions

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model2, expectSuccess: false);

            // and should not add the property account
            var tractResultAfter = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(bankruptcyTract2.Id.ToString());
            tractResultAfter.PropertyAccounts.Count.ShouldBeEqualTo(tractResultBefore.PropertyAccounts.Count);
        }

        [Test][Retry(2)]
        public void Given_the_Case_already_has_an_inactive_PropertyAccount_with_the_same_AccountNumber_and_Jurisdiction__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.SetIsActive(new ChangeBankruptcyPropertyAccountIsActive.Request
            {
                Id = createResult.Id,
                IsActive = false
            });

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model, expectSuccess: false);
        }

    }
}

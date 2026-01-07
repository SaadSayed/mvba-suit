using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Tract_React
{
    [TestFixture]
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private EnterprisePropertyAccount _account;

        protected override void Before_First_Test()
        {
            base.Before_First_Test();
            _account = PropertyAccounts_React.Common.GetRandomEnterprisePropertyAccount();
        }
        
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyTractsReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();

            SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_AccountNumber__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            model.AccountNumber = "";

            SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_PropertyType__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            model.PropertyTypeKey = "";

            SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            model.BankruptcyCaseId = "";

            SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            model.BankruptcyCaseId = "6";

            SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_AccountNumber_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            model.AccountNumber = new string('x', BankruptcyTractMap.AccountNumberMaxLength + 1);

            SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_AssessedName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            model.AssessedName = new string('x', BankruptcyTractMap.AssessedNameMaxLength + 1);

            SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_PropertyDescription_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            model.PropertyDescription = new string('x', BankruptcyTractMap.LegalDescriptionMaxLength + 1);

            SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_AccountNumber_only_contains_spaces__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            model.AccountNumber = " ";

            SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_SitusAddress__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            model.SitusAddress = new RequestUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                StateKey = State.Texas.Key,
                ZipCode = "78665",
                ZipPlus = "1231"
            };

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            createResult.SitusAddress.ShouldBeEqualToAddress(model.SitusAddress);
        }


        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_AccountNumber__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            createResult.AccountNumber.ShouldBeEqualTo(model.AccountNumber);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_PropertyTypeKey__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            model.PropertyTypeKey = PropertyAccountType.Real.Key + "x";

            SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model, expectSuccess:false);
        }


        [Test][Retry(2)]
        public void Given_a_valid_PropertyTypeKey__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            model.PropertyTypeKey = PropertyAccountType.Oil.Key;

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            createResult.PropertyType.Key.ShouldBeEqualTo(model.PropertyTypeKey);
            createResult.PropertyType.Description.ShouldBeEqualTo(PropertyAccountType.Oil.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            createResult.BankruptcyCaseId.ShouldBeEqualTo(model.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AssessedName()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            model.AssessedName = Guid.NewGuid().ToString();

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            createResult.AssessedName.ShouldBeEqualTo(model.AssessedName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyDescription()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            model.PropertyDescription = Guid.NewGuid().ToString();

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            createResult.PropertyDescription.ShouldBeEqualTo(model.PropertyDescription);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DisplayOrderNumber()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            createResult.DisplayOrderNumber.ShouldBeEqualTo(1.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsActive()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            createResult.IsActive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyAccounts()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            createResult.PropertyAccounts.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyClaims()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            createResult.BankruptcyClaims.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BaseTax()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            createResult.BaseTax.ShouldBeEqualTo(0m.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TotalTax()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            createResult.TotalTax.ShouldBeEqualTo(0m.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DateOfLastClaim()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            createResult.DateOfLastClaim.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_YearsDue()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            createResult.YearsDue.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Jurisdictions()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            createResult.Jurisdictions.ShouldNotBeNull();
            createResult.Jurisdictions.Count.ShouldBeEqualTo(0);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_HasClaims()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            createResult.HasClaims.ShouldBeFalse(); // initially no claims
        }

        [Test][Retry(2)]
        public void Given_an_EnterprisePropertyAccountId_and_the_Case_already_has_a_PropertyAccount_with_the_same_AccountNumber__should_return_an_error_alert()
        {
            var propertyAccountCreateRequest = new CreateBankruptcyPropertyAccountReact.Request();
            PropertyAccounts_React.Common.SetRequiredFields(propertyAccountCreateRequest);
            propertyAccountCreateRequest.AccountNumber = _account.AccountNumber;
            propertyAccountCreateRequest.EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId;

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(propertyAccountCreateRequest);

            var tractId = propertyAccountCreateRequest.TractId;
            var tractResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(tractId);
            var bankruptcyCaseId = tractResult.BankruptcyCaseId;

            { // tract
                var model = new CreateBankruptcyTractReact.Request();
                Common.SetRequiredFields(model, bankruptcyCaseId);
                model.EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId;

                SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model, expectSuccess:false);
            }
        }
    }
}

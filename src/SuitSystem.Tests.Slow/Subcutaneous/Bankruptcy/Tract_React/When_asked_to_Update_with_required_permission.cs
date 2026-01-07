using System;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Tract_React
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyTractsReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyTractsReactControllerWrapper.Update(new BankruptcyTractReactModel(), expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_AccountNumber__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            createResult.AccountNumber = "";

            SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_PropertyType__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            createResult.PropertyType = new KeyAndDescriptionReactModel("", "");

            SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult, expectSuccess: false);
        }
        
        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult); // implicit
        }

        [Test][Retry(2)]
        public void Given_AccountNumber_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            createResult.AccountNumber = new string('x', BankruptcyTractMap.AccountNumberMaxLength + 1);

            SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_AssessedName_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            createResult.AssessedName = new string('x', BankruptcyTractMap.AssessedNameMaxLength + 1);

            SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_PropertyDescription_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            createResult.PropertyDescription = new string('x', BankruptcyTractMap.LegalDescriptionMaxLength + 1);

            SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_AccountNumber_only_contains_spaces__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            createResult.AccountNumber = " ";

            SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_SitusAddress__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            createResult.SitusAddress = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                State = new KeyAndDescriptionReactModel(State.Texas),
                ZipCode = "78665",
                ZipPlus = "1231"
            };

            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.SitusAddress.ShouldBeEqualToAddress(createResult.SitusAddress);
        }

        [Test][Retry(2)]
        public void Given_SitusAddress_with_Unknown_state__should_set_State_to_empty_string_in_the_result()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            createResult.SitusAddress = new ReactUsAddressModel
            {
                CareOf = "Bob",
                Street = "700 jeffrey way",
                City = "Round rock",
                State = new KeyAndDescriptionReactModel(State.Unknown),
                ZipCode = "78665",
                ZipPlus = "1231"
            };

            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.SitusAddress.State.Key.ShouldBeEqualTo("");
        }


        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.Id.ShouldNotBeNullOrEmpty();
            updateResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_AccountNumber__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.AccountNumber.ShouldBeEqualTo(createResult.AccountNumber);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_PropertyTypeKey__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            createResult.PropertyType = new KeyAndDescriptionReactModel(PropertyAccountType.Real.Key + "x", PropertyAccountType.Real.Key + "x");

            SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_a_valid_PropertyTypeKey__should_populate_the_value_in_the_result()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            createResult.PropertyType = new KeyAndDescriptionReactModel(PropertyAccountType.Oil);
            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.PropertyType.Key.ShouldBeEqualTo(createResult.PropertyType.Key);
            updateResult.PropertyType.Description.ShouldBeEqualTo(createResult.PropertyType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyCaseId()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.BankruptcyCaseId.ShouldBeEqualTo(createResult.BankruptcyCaseId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AssessedName()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            createResult.AssessedName = Guid.NewGuid().ToString();

            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.AssessedName.ShouldBeEqualTo(createResult.AssessedName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyDescription()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            createResult.PropertyDescription = Guid.NewGuid().ToString();
            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.PropertyDescription.ShouldBeEqualTo(createResult.PropertyDescription);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_DisplayOrderNumber()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            createResult.DisplayOrderNumber = 7.ToString();

            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.DisplayOrderNumber.ShouldBeEqualTo(7.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsActive()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.IsActive.ShouldBeTrue();
        }


        [Test][Retry(2)]
        public void Given_success_and_the_Tract_is_inactive__should_set_IsActive_to_false()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            var tract = IoCUtility.GetInstance<IMediator>().GetBankruptcyTract(createResult.Id);
            tract.Inactive = true;
            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.IsActive.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success_and_the_Tract_is_active__should_set_IsActive_to_true()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            var tract = IoCUtility.GetInstance<IMediator>().GetBankruptcyTract(createResult.Id);
            tract.Inactive = false;
            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.IsActive.ShouldBeTrue();
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyAccounts()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.PropertyAccounts.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_BankruptcyClaims()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.BankruptcyClaims.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_another_Tract_with_same_AccountNumber_exists__should_return_error_alert()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var originalAccountNumber = model.AccountNumber;
            SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            model.AccountNumber = Guid.NewGuid().ToString();
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            createResult.AccountNumber = originalAccountNumber; // change account number
            SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult, expectSuccess:false);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_BaseTax()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.BaseTax.ShouldBeEqualTo("0");
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_TotalTax()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.TotalTax.ShouldBeEqualTo("0");
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_DateOfLastClaim()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.DateOfLastClaim.ShouldBeEqualTo("");
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_YearsDue()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.YearsDue.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Jurisdictions()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);

            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.Jurisdictions.ShouldNotBeNull();
            updateResult.Jurisdictions.Count.ShouldBeEqualTo(0);
        }


        [Test]
        [Retry(2)]
        public void Given_success__should_populate_HasClaims()
        {
            var model = new CreateBankruptcyTractReact.Request();
            Common.SetRequiredFields(model);
            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(model);
            var updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.HasClaims.ShouldBeFalse();  // ----------- false case

            // now add a claim and check it again
            var createPropertyAccountModel = new CreateBankruptcyPropertyAccountReact.Request();
            PropertyAccounts_React.Common.SetRequiredFields(createPropertyAccountModel, createResult);
            var createPropertyAccountResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createPropertyAccountModel); // implicit

            var propertyAccountId = createPropertyAccountResult.Id;
            var mediator = IoCUtility.GetInstance<IMediator>();
            var bankruptcyPropertyAccount = mediator.GetBankruptcyPropertyAccount(propertyAccountId);
            var bankruptcy = bankruptcyPropertyAccount.BankruptcyTract.BankruptcyCase;

            var claimantModel = new CreateMultipleBankruptcyClaimantsReact.Request();
            Claimants.Common.SetRequiredFields(claimantModel, bankruptcyCaseId: createResult.BankruptcyCaseId);

            var createClaimantResult = SubcutaneousBankruptcyClaimantsReactControllerWrapper.CreateMultiple(claimantModel); // implicit
            var claimant = mediator.GetClaimant(createClaimantResult[0].Id);

            var bankruptcyClaim = new BankruptcyClaim
            {
                BankruptcyPropertyAccount = bankruptcyPropertyAccount,
                BaseTax = 3,
                EstimatedYears = "2019",
                YearsDue = "2019",
                Claimant = claimant,
                BankruptcyCaseEvent = bankruptcy.BankruptcyCaseHistory.First()
            };
            mediator.SaveToSqlServer(bankruptcyClaim);
            bankruptcyPropertyAccount.AddBankruptcyClaim(bankruptcyClaim);
            updateResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Update(createResult);
            updateResult.HasClaims.ShouldBeTrue();  // ----------- true case
        }

    }
}
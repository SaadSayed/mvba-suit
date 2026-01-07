using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Controllers.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_React
{
    [TestFixture]
    public class When_asked_to_CreateMultiple_with_required_permission : SubcutaneousIntegrationTestBase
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

        private void SetRequiredFields(CreateBankruptcyPropertyAccountsFromEnterprisePropertyAccountsReact.Request model)
        {
            model.EnterprisePropertyAccountIds = new[]{_account.EnterprisePropertyAccountId};
            var tractModel = new CreateBankruptcyTractReact.Request();
            Tract_React.Common.SetRequiredFields(tractModel);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Create(tractModel); // implicit
            model.BankruptcyTractId = createResult.Id;
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountsFromEnterprisePropertyAccountsReact.Request();

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateMultiple(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_EnterprisePropertyAccountIds__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            model.EnterprisePropertyAccountIds = new List<string>();

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateMultiple(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_BankruptcyTractId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            model.BankruptcyTractId = "";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateMultiple(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_BankruptcyTractId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            model.BankruptcyTractId = "6";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateMultiple(model, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CreateBankruptcyPropertyAccountsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateMultiple(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SitusAddress()
        {
            var model = new CreateBankruptcyPropertyAccountsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateMultiple(model);
            var tract = createResult.First();
            tract.SitusAddress.ShouldBeEqualToAddress(_account.GetSitusAddress());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AccountNumber()
        {
            var model = new CreateBankruptcyPropertyAccountsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateMultiple(model);
            var tract = createResult.First();
            tract.AccountNumber.ShouldBeEqualTo(_account.AccountNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyType()
        {
            var model = new CreateBankruptcyPropertyAccountsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateMultiple(model);
            var propertyAccountReactModel = createResult.First();
            propertyAccountReactModel.PropertyType.Key.ShouldBeEqualTo(_account.PropertyType);
            propertyAccountReactModel.PropertyType.Description.ShouldBeEqualTo(PropertyAccountType.GetFor(_account.PropertyType).Description);
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyDescription()
        {
            var model = new CreateBankruptcyPropertyAccountsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateMultiple(model);
            var propertyAccountReactModel = createResult.First();
            propertyAccountReactModel.PropertyDescription.ShouldBeEqualTo(_account.LegalDescription);
        }
        
        [Test][Retry(2)]
        public void Given_another_Tract_exists_on_the_Bankruptcy_Case_with_the_same_EnterprisePropertyAccountId__should_return_an_error_alert()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            createModel.EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId;
            createModel.AccountNumber = _account.AccountNumber;
            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel); // implicit

            var model = new CreateBankruptcyPropertyAccountsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);
            model.BankruptcyTractId = createResult.TractId;

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateMultiple(model, expectSuccess:false);
        }

    }
}
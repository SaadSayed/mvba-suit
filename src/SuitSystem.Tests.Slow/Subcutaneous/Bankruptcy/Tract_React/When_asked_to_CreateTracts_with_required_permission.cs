using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Tract_React
{
    [TestFixture]
    public class When_asked_to_CreateTracts_with_required_permission : SubcutaneousIntegrationTestBase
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

        private void SetRequiredFields(CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request model)
        {
            model.EnterprisePropertyAccountIds = new[]{_account.EnterprisePropertyAccountId};
            var bankruptcyCase = Case_Angular.Common.CreateBankruptcyCase();
            model.BankruptcyCaseId = bankruptcyCase.Id.ToString();
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request();

            SubcutaneousBankruptcyTractsReactControllerWrapper.CreateTracts(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_EnterprisePropertyAccountIds__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            model.EnterprisePropertyAccountIds = new List<string>();

            SubcutaneousBankruptcyTractsReactControllerWrapper.CreateTracts(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            model.BankruptcyCaseId = "";

            SubcutaneousBankruptcyTractsReactControllerWrapper.CreateTracts(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_BankruptcyCaseId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            model.BankruptcyCaseId = "6";

            SubcutaneousBankruptcyTractsReactControllerWrapper.CreateTracts(model, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            SubcutaneousBankruptcyTractsReactControllerWrapper.CreateTracts(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SitusAddress()
        {
            var model = new CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.CreateTracts(model);
            var tract = createResult.First();
            tract.SitusAddress.ShouldBeEqualToAddress(_account.GetSitusAddress());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AccountNumber()
        {
            var model = new CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.CreateTracts(model);
            var tract = createResult.First();
            tract.AccountNumber.ShouldBeEqualTo(_account.AccountNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyType()
        {
            var model = new CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.CreateTracts(model);
            var tract = createResult.First();
            tract.PropertyType.Key.ShouldBeEqualTo(_account.PropertyType);
            tract.PropertyType.Description.ShouldBeEqualTo(PropertyAccountType.GetFor(_account.PropertyType).Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AssessedName()
        {
            var model = new CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.CreateTracts(model);
            var tract = createResult.First();
            // ReSharper disable once PossibleNullReferenceException
            tract.AssessedName.ShouldBeEqualTo(_account.CurrentOwner.Name);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyDescription()
        {
            var model = new CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.CreateTracts(model);
            var tract = createResult.First();
            tract.PropertyDescription.ShouldBeEqualTo(_account.LegalDescription);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyAccounts()
        {
            var model = new CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.CreateTracts(model);
            var tract = createResult.First();
            tract.PropertyAccounts.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Jurisdictions()
        {
            var model = new CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyTractsReactControllerWrapper.CreateTracts(model);
            var tract = createResult.First();
            tract.Jurisdictions.ShouldNotBeNull();
            tract.Jurisdictions.Count.ShouldBeEqualTo(1);
            var jurisdiction = tract.Jurisdictions.First();
            jurisdiction.Key.ShouldBeEqualTo(_account.JurisdictionKey);
        }

        [Test][Retry(2)]
        public void Given_another_Tract_exists_on_the_Bankruptcy_Case_with_the_same_EnterprisePropertyAccountId__should_return_an_error_alert()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            PropertyAccounts_React.Common.SetRequiredFields(createModel);
            createModel.EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId;
            createModel.AccountNumber = _account.AccountNumber;
            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel); // implicit
            var getResult = SubcutaneousBankruptcyTractsReactControllerWrapper.Get(createResult.TractId);

            var model = new CreateBankruptcyTractsFromEnterprisePropertyAccountsReact.Request();
            SetRequiredFields(model);
            model.BankruptcyCaseId = getResult.BankruptcyCaseId;

            SubcutaneousBankruptcyTractsReactControllerWrapper.CreateTracts(model, expectSuccess:false);
        }

    }
}
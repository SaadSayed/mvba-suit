using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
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
    public class When_asked_to_CalculateTaxes : SubcutaneousIntegrationTestBase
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

        private void SetRequiredFields(CalculateBankruptcyPropertyAccountTaxesReact.Request model)
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            createModel.EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId;
            createModel.AccountNumber = _account.AccountNumber;
            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);

            model.PropertyAccountId = createResult.Id;
            model.TaxCalculationMonth = "2";
            model.TaxCalculationYear = "2025";
        }

        [Test][Retry(2)]
        public void Given_default_request__should_return_an_error_alert()
        {
            var model = new CalculateBankruptcyPropertyAccountTaxesReact.Request();

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_invalid_PropertyAccountId__should_return_an_error_alert()
        {
            var model = new CalculateBankruptcyPropertyAccountTaxesReact.Request();
            SetRequiredFields(model);

            model.PropertyAccountId = "x";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model, expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_invalid_TaxCalculationMonth__should_return_an_error_alert()
        {
            var model = new CalculateBankruptcyPropertyAccountTaxesReact.Request();
            SetRequiredFields(model);

            model.TaxCalculationMonth = "x";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_invalid_TaxCalculationYear__should_return_an_error_alert()
        {
            var model = new CalculateBankruptcyPropertyAccountTaxesReact.Request();
            SetRequiredFields(model);

            model.TaxCalculationYear = "x";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyTypeKey()
        {
            var model = new CalculateBankruptcyPropertyAccountTaxesReact.Request();
            SetRequiredFields(model);

            var calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            var propertyAccountType = PropertyAccountType.GetDefault();
            calculateResult.PropertyType.Key.ShouldBeEqualTo(propertyAccountType.Key);
            calculateResult.PropertyType.Description.ShouldBeEqualTo(propertyAccountType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CalculateBankruptcyPropertyAccountTaxesReact.Request();
            SetRequiredFields(model);

            var calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            calculateResult.Id.ShouldNotBeNullOrEmpty();
            calculateResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AccountNumber()
        {
            var model = new CalculateBankruptcyPropertyAccountTaxesReact.Request();
            SetRequiredFields(model);

            var calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            calculateResult.AccountNumber.ShouldBeEqualTo(_account.AccountNumber);
        }

        
        [Test][Retry(2)]
        public void Given_success__should_populate_TractId()
        {
            var model = new CalculateBankruptcyPropertyAccountTaxesReact.Request();
            SetRequiredFields(model);

            var propertyAccount = IoCUtility.GetInstance<IMediator>().GetBankruptcyPropertyAccount(model.PropertyAccountId);

            var calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            calculateResult.TractId.ShouldBeEqualTo(propertyAccount.BankruptcyTract.Id.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsActive()
        {
            var model = new CalculateBankruptcyPropertyAccountTaxesReact.Request();
            SetRequiredFields(model);

            var calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            calculateResult.IsActive.ShouldBeTrue();

            var propertyAccount = IoCUtility.GetInstance<IMediator>().GetBankruptcyPropertyAccount(model.PropertyAccountId);
            propertyAccount.Inactive = true;

            calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            calculateResult.IsActive.ShouldBeFalse();

            propertyAccount.Inactive = false;
            propertyAccount.BankruptcyTract.Inactive = true;
            calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            calculateResult.IsActive.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_GeoNumber()
        {
            var model = new CalculateBankruptcyPropertyAccountTaxesReact.Request();
            SetRequiredFields(model);
            
            var calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            calculateResult.GeoNumber.ShouldBeEqualTo(_account.GeoNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ShowMois()
        {
            var model = new CalculateBankruptcyPropertyAccountTaxesReact.Request();
            SetRequiredFields(model);

            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(_account.JurisdictionKey);
            var expectMois = jurisdiction.BaseTaxType == BaseTaxType.Mois;

            var calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            calculateResult.ShowMOIS.ShouldBeEqualTo(expectMois);

            jurisdiction.BaseTaxType = expectMois ? BaseTaxType.Total : BaseTaxType.Mois;
            expectMois = jurisdiction.BaseTaxType == BaseTaxType.Mois;
            calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            calculateResult.ShowMOIS.ShouldBeEqualTo(expectMois);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyDescription()
        {
            var model = new CalculateBankruptcyPropertyAccountTaxesReact.Request();
            SetRequiredFields(model);

            var calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            calculateResult.PropertyDescription.ShouldBeEqualTo(_account.LegalDescription);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_EnterprisePropertyAccountId()
        {
            var model = new CalculateBankruptcyPropertyAccountTaxesReact.Request();
            SetRequiredFields(model);

            var calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            calculateResult.EnterprisePropertyAccountId.ShouldBeEqualTo(_account.EnterprisePropertyAccountId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JurisdictionKey()
        {
            var model = new CalculateBankruptcyPropertyAccountTaxesReact.Request();
            SetRequiredFields(model);

            var calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            calculateResult.Jurisdiction.Key.ShouldBeEqualTo(_account.JurisdictionKey);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(_account.JurisdictionKey);
            calculateResult.Jurisdiction.Description.ShouldBeEqualTo(jurisdiction.ContractSortName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxRecords()
        {
            var model = new CalculateBankruptcyPropertyAccountTaxesReact.Request();
            SetRequiredFields(model);

            var calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            calculateResult.TaxRecords.ShouldNotBeNull();
            var nonTotalTaxRecords = calculateResult.TaxRecords.Where(x => !x.IsSubTotal && !x.IsTotal).ToList();
            nonTotalTaxRecords.Count.ShouldBeEqualTo(_account.TaxRecords.Count, _account.EnterprisePropertyAccountId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsTractActive()
        {
            var model = new CalculateBankruptcyPropertyAccountTaxesReact.Request();
            SetRequiredFields(model);

            var calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            calculateResult.IsTractActive.ShouldBeTrue(); // account and tract not inactive

            var bankruptcyPropertyAccount = IoCUtility.GetInstance<IMediator>().GetBankruptcyPropertyAccount(model.PropertyAccountId);
            bankruptcyPropertyAccount.Inactive = true;
            calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            calculateResult.IsTractActive.ShouldBeTrue(); // account inactive, tract not inactive

            // also true if the tract is inactive
            bankruptcyPropertyAccount.Inactive = false;
            bankruptcyPropertyAccount.BankruptcyTract.Inactive = true;
            calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            calculateResult.IsTractActive.ShouldBeFalse(); // tract inactive, account not inactive
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SitusAddress()
        {
            var model = new CalculateBankruptcyPropertyAccountTaxesReact.Request();
            SetRequiredFields(model);

            var calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTaxes(model);
            calculateResult.SitusAddress.ShouldBeEqualToAddress(_account.ClientSitusAddress);
        }

    }
}
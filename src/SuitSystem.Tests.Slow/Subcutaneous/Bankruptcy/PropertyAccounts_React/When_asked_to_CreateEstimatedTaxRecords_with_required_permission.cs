using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_React
{
    [TestFixture]
    public class When_asked_to_CreateEstimatedTaxRecords_with_required_permission : SubcutaneousIntegrationTestBase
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
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyPropertyAccountsReactController>(c => c.CreateEstimatedTaxRecords(null));
        }

        private void SetRequiredFields(CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request model)
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            createModel.EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId;
            createModel.AccountNumber = _account.AccountNumber;
            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);

            model.PropertyAccountId = createResult.Id;

            var taxYears = createResult.TaxRecords.Select(x => x.TaxYear).Distinct().OrderByDescending(x=>x).ToList();
            var maxTaxYear = taxYears[0].GetYear();

            model.TaxYear = (1+ maxTaxYear).ToString();
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_PropertyAccountId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.PropertyAccountId = "";
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_PropertyAccountId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.PropertyAccountId = "tx";
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model, expectSuccess: false, expectedStatusCode: 404);
        }


        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_TaxYear__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.TaxYear = "";
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_TaxYear__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.TaxYear = "x";
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_TaxYear_for_which_there_are_no_prior_year_taxes__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.TaxYear = (2 + model.TaxYear.GetYear()).ToString();
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_TaxYear_for_which_taxes_already_exist__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.TaxYear = (model.TaxYear.GetYear() - 1).ToString();
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_make_the_change()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model);
            createResult.TaxRecords.ShouldNotBeNull();
            var expected = createResult.TaxRecords
                .Where(x=> !x.IsSubTotal)
                .Where(x=>x.TaxYear == model.TaxYear)
                .ToList();
            expected.Count.ShouldBeGreaterThan(0);

            var taxYear = model.TaxYear.GetYear();
            var bpa = IoCUtility.GetInstance<IMediator>().GetBankruptcyPropertyAccount(model.PropertyAccountId);
            var actual = bpa.BankruptcyTaxRecords.Where(x => x.TaxYear == taxYear).ToList();
            expected.Count.ShouldBeEqualTo(actual.Count);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AccountNumber()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model);
            createResult.AccountNumber.ShouldBeEqualTo(_account.AccountNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_GeoNumber()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model);
            createResult.GeoNumber.ShouldBeEqualTo(_account.GeoNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TractId()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model);
            var bpa = IoCUtility.GetInstance<IMediator>().GetBankruptcyPropertyAccount(model.PropertyAccountId);
            createResult.TractId.ShouldBeEqualTo(bpa.BankruptcyTract.Id.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsActive()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model);
            createResult.IsActive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ShowMois()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(_account.JurisdictionKey);
            var expectMois = jurisdiction.BaseTaxType == BaseTaxType.Mois;
            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model);
            createResult.ShowMOIS.ShouldBeEqualTo(expectMois);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyDescription()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model);
            createResult.PropertyDescription.ShouldBeEqualTo(_account.LegalDescription);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_EnterprisePropertyAccountId()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model);
            createResult.EnterprisePropertyAccountId.ShouldBeEqualTo(_account.EnterprisePropertyAccountId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JurisdictionKey()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model);
            createResult.Jurisdiction.Key.ShouldBeEqualTo(_account.JurisdictionKey);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(_account.JurisdictionKey);
            createResult.Jurisdiction.Description.ShouldBeEqualTo(jurisdiction.ContractSortName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsTractActive()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model);
            createResult.IsTractActive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyType()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model);
            createResult.PropertyType.ShouldNotBeNull();
            var propertyAccountType = PropertyAccountType.GetDefault();
            createResult.PropertyType.Key.ShouldBeEqualTo(propertyAccountType.Key);
            createResult.PropertyType.Description.ShouldBeEqualTo(propertyAccountType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SitusAddress()
        {
            var model = new CreateBankruptcyPropertyAccountEstimatedTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateEstimatedTaxRecords(model);
            createResult.SitusAddress.ShouldBeEqualToAddress(_account.ClientSitusAddress);
        }
    }
}
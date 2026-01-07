using System.Collections.Generic;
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
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_React
{
    [TestFixture]
    public class When_asked_to_CreateTaxRecords_with_required_permission : SubcutaneousIntegrationTestBase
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
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyPropertyAccountsReactController>(c => c.CreateTaxRecords(null));
        }

        private void SetRequiredFields(CreateBankruptcyPropertyAccountTaxRecordsReact.Request model)
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            createModel.EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId;
            createModel.AccountNumber = _account.AccountNumber;
            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);

            model.PropertyAccountId = createResult.Id;

            var taxYears = createResult.TaxRecords.Select(x => x.TaxYear).Distinct().OrderByDescending(x=>x).ToList();
            var subjurisdictions = createResult.TaxRecords.Select(x => x.Subjurisdiction).ToList();
            var maxTaxYear = taxYears[0].GetYear();

            model.TaxRecords.Add(new RequestAddTaxRecordModel
            {
                BaseTax = "121.5",
                DelinquencyDate = DateTimeExtensions.GetDelinquencyDate(1 + maxTaxYear).ToString(),
                IsEstimate = false,
                SubjurisdictionKey = subjurisdictions.First().Key,
                TaxYear = (1 + maxTaxYear).ToString()
            });
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_PropertyAccountId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.PropertyAccountId = "";
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_PropertyAccountId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.PropertyAccountId = "tx";
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model, expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_TaxRecords__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.TaxRecords = new List<RequestAddTaxRecordModel>();
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_TaxRecord_TaxYear__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.TaxRecords.First().TaxYear = "x";
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_TaxRecord_BaseTax__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.TaxRecords.First().BaseTax = "x";
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_all_TaxRecord_BaseTaxes_are_zero__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.TaxRecords.ForEach(x=>x.BaseTax = "0");
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_TaxRecord_SubjurisdictionId__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.TaxRecords.First().SubjurisdictionKey = "x";
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_TaxRecord_DelinquencyDate__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.TaxRecords.First().DelinquencyDate = "x";
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_TaxYear_for_which_taxes_already_exist__should_return_an_error_alert()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.TaxRecords.First().TaxYear = (model.TaxRecords.First().TaxYear.GetYear() - 1).ToString();
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_make_the_change()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model);
            createResult.TaxRecords.ShouldNotBeNull();
            var expected = createResult.TaxRecords
                .Where(x=> !x.IsSubTotal)
                .Where(x=>x.TaxYear == model.TaxRecords.First().TaxYear)
                .ToList();
            expected.Count.ShouldBeEqualTo(model.TaxRecords.Count);

            var taxYear = model.TaxRecords.First().TaxYear.GetYear();
            var bpa = IoCUtility.GetInstance<IMediator>().GetBankruptcyPropertyAccount(model.PropertyAccountId);
            var actual = bpa.BankruptcyTaxRecords.Where(x => x.TaxYear == taxYear).ToList();
            expected.Count.ShouldBeEqualTo(actual.Count);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AccountNumber()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model);
            createResult.AccountNumber.ShouldBeEqualTo(_account.AccountNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_GeoNumber()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model);
            createResult.GeoNumber.ShouldBeEqualTo(_account.GeoNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TractId()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model);
            var bpa = IoCUtility.GetInstance<IMediator>().GetBankruptcyPropertyAccount(model.PropertyAccountId);
            createResult.TractId.ShouldBeEqualTo(bpa.BankruptcyTract.Id.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsActive()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model);
            createResult.IsActive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ShowMois()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(_account.JurisdictionKey);
            var expectMois = jurisdiction.BaseTaxType == BaseTaxType.Mois;
            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model);
            createResult.ShowMOIS.ShouldBeEqualTo(expectMois);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyDescription()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model);
            createResult.PropertyDescription.ShouldBeEqualTo(_account.LegalDescription);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_EnterprisePropertyAccountId()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model);
            createResult.EnterprisePropertyAccountId.ShouldBeEqualTo(_account.EnterprisePropertyAccountId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JurisdictionKey()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(_account.JurisdictionKey);
            createResult.Jurisdiction.Key.ShouldBeEqualTo(_account.JurisdictionKey);
            createResult.Jurisdiction.Description.ShouldBeEqualTo(jurisdiction.ContractSortName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsTractActive()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model);
            createResult.IsTractActive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyTypeKey()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model);
            var propertyType = PropertyAccountType.GetDefault();
            createResult.PropertyType.Key.ShouldBeEqualTo(propertyType.Key);
            createResult.PropertyType.Description.ShouldBeEqualTo(propertyType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SitusAddress()
        {
            var model = new CreateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CreateTaxRecords(model);
            createResult.SitusAddress.ShouldBeEqualToAddress(_account.ClientSitusAddress);
        }
    }
}
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using MediatR;

using MvbaCore.Extensions;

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

using DateTimeExtensions = SuitSystem.Core.Extensions.DateTimeExtensions;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_React
{
    [TestFixture]
    public class When_asked_to_UpdateTaxRecords_with_required_permission : SubcutaneousIntegrationTestBase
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
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyPropertyAccountsReactController>(c => c.UpdateTaxRecords(null));
        }

        private void SetRequiredFields(UpdateBankruptcyPropertyAccountTaxRecordsReact.Request model)
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            createModel.EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId;
            createModel.AccountNumber = _account.AccountNumber;
            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);

            var taxRecord = createResult.TaxRecords.First();

            model.TaxRecords.Add(new RequestUpdateTaxRecordModel
            {
                BaseTax = "121.5",
                DelinquencyDate = DateTimeExtensions.GetDelinquencyDate(1 + taxRecord.TaxYear.GetYear()).ToString(),
                IsEstimate = true,
                Id = taxRecord.Id
            });
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model, expectSuccess:false);
        }
        
        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_TaxRecords__should_return_an_error_alert()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.TaxRecords = new List<RequestUpdateTaxRecordModel>();
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model, expectSuccess: false);
        }
        
        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_TaxRecord_BaseTax__should_return_an_error_alert()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.TaxRecords.First().BaseTax = "x";
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_TaxRecord_Id__should_return_an_error_alert()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.TaxRecords.First().Id = "x";
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model, expectSuccess: false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_all_TaxRecord_BaseTaxes_are_zero__should_return_an_error_alert()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.TaxRecords.ForEach(x=>x.BaseTax = "0");
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model, expectSuccess: false);
        }
        
        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_invalid_TaxRecord_DelinquencyDate__should_return_an_error_alert()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            model.TaxRecords.First().DelinquencyDate = "x";
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_make_the_change()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model);
            createResult.TaxRecords.ShouldNotBeNull();
            var requestTaxRecord = model.TaxRecords.First();

            var bankruptcyTaxRecord = IoCUtility.GetInstance<IMediator>().GetBankruptcyTaxRecord(requestTaxRecord.Id);
            bankruptcyTaxRecord.DelinquencyDate.ShouldBeEqualTo(DateTimeExtensions.GetDelinquencyDate(bankruptcyTaxRecord.TaxYear, requestTaxRecord.DelinquencyDate.TryGetDate()));

            var requestBaseTax = requestTaxRecord.BaseTax.GetDollarAmount();
            var baseTaxType = bankruptcyTaxRecord.BankruptcyPropertyAccount.Jurisdiction.BaseTaxType.OrDefault();
            if (baseTaxType == BaseTaxType.Mois)
            {
                bankruptcyTaxRecord.MaintenanceOperationsTax.ShouldBeEqualTo(requestBaseTax);
                bankruptcyTaxRecord.InterestSinkingTax.ShouldBeEqualTo(0m);
            }
            bankruptcyTaxRecord.BaseTax.ShouldBeEqualTo(requestBaseTax);
            bankruptcyTaxRecord.IsEstimate.ShouldBeEqualTo(requestTaxRecord.IsEstimate);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
            createResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AccountNumber()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model);
            createResult.AccountNumber.ShouldBeEqualTo(_account.AccountNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_GeoNumber()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model);
            createResult.GeoNumber.ShouldBeEqualTo(_account.GeoNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TractId()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model);
            var btr = IoCUtility.GetInstance<IMediator>().GetBankruptcyTaxRecord(model.TaxRecords.First().Id); 
            createResult.TractId.ShouldBeEqualTo(btr.BankruptcyPropertyAccount.BankruptcyTract.Id.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsActive()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model);
            createResult.IsActive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ShowMois()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(_account.JurisdictionKey);
            var expectMois = jurisdiction.BaseTaxType == BaseTaxType.Mois;
            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model);
            createResult.ShowMOIS.ShouldBeEqualTo(expectMois);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyDescription()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model);
            createResult.PropertyDescription.ShouldBeEqualTo(_account.LegalDescription);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_EnterprisePropertyAccountId()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model);
            createResult.EnterprisePropertyAccountId.ShouldBeEqualTo(_account.EnterprisePropertyAccountId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JurisdictionKey()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(_account.JurisdictionKey);
            createResult.Jurisdiction.Key.ShouldBeEqualTo(_account.JurisdictionKey);
            createResult.Jurisdiction.Description.ShouldBeEqualTo(jurisdiction.ContractSortName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsTractActive()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model);
            createResult.IsTractActive.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyTypeKey()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model);
            var propertyType = PropertyAccountType.GetDefault();
            createResult.PropertyType.Key.ShouldBeEqualTo(propertyType.Key);
            createResult.PropertyType.Description.ShouldBeEqualTo(propertyType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SitusAddress()
        {
            var model = new UpdateBankruptcyPropertyAccountTaxRecordsReact.Request();
            SetRequiredFields(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.UpdateTaxRecords(model);
            createResult.SitusAddress.ShouldBeEqualToAddress(_account.ClientSitusAddress);
        }
    }
}
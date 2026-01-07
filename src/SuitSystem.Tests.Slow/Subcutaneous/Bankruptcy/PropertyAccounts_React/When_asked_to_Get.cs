using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_React
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        private EnterprisePropertyAccount _account;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            _account = Common.GetRandomEnterprisePropertyAccount();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyPropertyAccountsReactController>(c => c.Create(null));
        }

        private void SetEnterprisePropertyAccountId(IHaveCreateBankruptcyPropertyAccountFields model)
        {
            model.EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId;
        }

        [Test][Retry(2)]
        public void Given_invalid_BankruptcyPropertyAccountId__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get("x", expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyTypeKey()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            var propertyAccountType = PropertyAccountType.GetDefault();
            getResult.PropertyType.Key.ShouldBeEqualTo(propertyAccountType.Key);
            getResult.PropertyType.Description.ShouldBeEqualTo(propertyAccountType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldNotBeNullOrEmpty();
            getResult.Id.Contains("/").ShouldBeFalse(); // not ravendb id
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AccountNumber()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            getResult.AccountNumber.ShouldBeEqualTo(model.AccountNumber);
        }

        
        [Test][Retry(2)]
        public void Given_success__should_populate_TractId()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            getResult.TractId.ShouldBeEqualTo(model.TractId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsActive()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            getResult.IsActive.ShouldBeTrue();

            var propertyAccount = IoCUtility.GetInstance<IMediator>().GetBankruptcyPropertyAccount(createResult.Id);
            propertyAccount.Inactive = true;

            getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            getResult.IsActive.ShouldBeFalse();

            propertyAccount.Inactive = false;
            propertyAccount.BankruptcyTract.Inactive = true;
            getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            getResult.IsActive.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_GeoNumber()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            model.GeoNumber = "kl";

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            getResult.GeoNumber.ShouldBeEqualTo(model.GeoNumber);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ShowMois()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(model.JurisdictionKey);
            var expectMois = jurisdiction.BaseTaxType == BaseTaxType.Mois;

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            getResult.ShowMOIS.ShouldBeEqualTo(expectMois);

            jurisdiction.BaseTaxType = expectMois ? BaseTaxType.Total : BaseTaxType.Mois;
            expectMois = jurisdiction.BaseTaxType == BaseTaxType.Mois;
            getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            getResult.ShowMOIS.ShouldBeEqualTo(expectMois);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_PropertyDescription()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            getResult.PropertyDescription.ShouldBeEqualTo(_account.LegalDescription);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_EnterprisePropertyAccountId()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            getResult.EnterprisePropertyAccountId.ShouldBeEqualTo(_account.EnterprisePropertyAccountId);

            // when the EnterprisePropertyAccountId is not in RavenDB - should return an empty string
            IoCUtility.GetInstance<IRavenDbSaveService>().Delete<EnterprisePropertyAccount>(createResult.EnterprisePropertyAccountId);
            getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            getResult.EnterprisePropertyAccountId.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_JurisdictionKey()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(model.JurisdictionKey);
            getResult.Jurisdiction.Key.ShouldBeEqualTo(model.JurisdictionKey);
            getResult.Jurisdiction.Description.ShouldBeEqualTo(jurisdiction.ContractSortName);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxRecords()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            getResult.TaxRecords.ShouldNotBeNull();
            var nonTotalTaxRecords = getResult.TaxRecords.Where(x => !x.IsSubTotal && !x.IsTotal).ToList();
            nonTotalTaxRecords.Count.ShouldBeEqualTo(_account.TaxRecords.Count, model.EnterprisePropertyAccountId);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_IsTractActive()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            getResult.IsTractActive.ShouldBeTrue();

            var tract = IoCUtility.GetInstance<IMediator>().GetBankruptcyTract(model.TractId);
            tract.Inactive = true;
            getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            getResult.IsTractActive.ShouldBeFalse();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SitusAddress()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            var getResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(createResult.Id);
            getResult.SitusAddress.ShouldBeEqualToAddress(_account.ClientSitusAddress);
        }

    }
}
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_React
{
    [TestFixture]
    public class When_asked_to_CalculateTotalDue_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private EnterprisePropertyAccount _account;
        private string _propertyAccountId;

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

        private string GetPropertyAccountId()
        {
            if (_propertyAccountId is null)
            {
                var createModel = new CreateBankruptcyPropertyAccountReact.Request();
                Common.SetRequiredFields(createModel);
                createModel.EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId;
                createModel.AccountNumber = _account.AccountNumber;
                var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
                _propertyAccountId = createResult.Id;
            }

            return _propertyAccountId;
        }

        private void PopulateRequiredFields(CalculateBankruptcyPropertyAccountTotalDueReact.Request model)
        {
            var propertyAccountId = GetPropertyAccountId();
            var getResultBefore = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(propertyAccountId);
            var taxRecord = getResultBefore.TaxRecords.First();
            taxRecord.Id.ShouldNotBeNullOrEmpty();
            taxRecord.Id.ShouldNotBeEqualTo("0");

            model.TaxRecordId = taxRecord.Id;
            model.BaseTax = taxRecord.BaseTax;
            model.TaxCalculationYear = "2025";
            model.TaxCalculationMonth = "2";
        }

        [Test][Retry(2)]
        public void Given_invalid_TaxRecordId__should_return_error_alert()
        {
            var model = new CalculateBankruptcyPropertyAccountTotalDueReact.Request();
            PopulateRequiredFields(model);

            model.TaxRecordId = "x";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTotalDue(model, expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_invalid_BaseTax__should_return_error_alert()
        {
            var model = new CalculateBankruptcyPropertyAccountTotalDueReact.Request();
            PopulateRequiredFields(model);

            model.BaseTax = "-.01";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTotalDue(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_invalid_TaxCalculationYear__should_return_error_alert()
        {
            var model = new CalculateBankruptcyPropertyAccountTotalDueReact.Request();
            PopulateRequiredFields(model);

            model.TaxCalculationYear = "1900";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTotalDue(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_invalid_TaxCalculationMonth__should_return_error_alert()
        {
            var model = new CalculateBankruptcyPropertyAccountTotalDueReact.Request();
            PopulateRequiredFields(model);

            model.TaxCalculationMonth = "13";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTotalDue(model, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_valid_TaxRecordId__should_populate_the_result()
        {
            var model = new CalculateBankruptcyPropertyAccountTotalDueReact.Request();
            PopulateRequiredFields(model);

            var calculateResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.CalculateTotalDue(model);
            calculateResult.TotalDue.GetDollarAmount().ShouldNotBeEqualTo(0m);
        }
    }
}
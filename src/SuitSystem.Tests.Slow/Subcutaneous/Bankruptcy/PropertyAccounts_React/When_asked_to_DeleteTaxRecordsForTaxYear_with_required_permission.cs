using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_React
{
    [TestFixture]
    public class When_asked_to_DeleteTaxRecordsForTaxYear_with_required_permission : SubcutaneousIntegrationTestBase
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
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyPropertyAccountsReactController>(c => c.DeleteTaxRecordsForTaxYear(null));
        }

        private string CreatePropertyAccount()
        {
            var createModel = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(createModel);
            createModel.EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId;
            createModel.AccountNumber = _account.AccountNumber;
            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(createModel);
            return createResult.Id;
        }

        private void SetRequiredFields(DeleteBankruptcyPropertyAccountTaxRecordsForTaxYearReact.Request model)
        {
            model.PropertyAccountId = CreatePropertyAccount();
            model.TaxYear = "2025";
        }

        [Test][Retry(2)]
        public void Given_invalid_PropertyAccountId__should_return_error_alert()
        {
            var model = new DeleteBankruptcyPropertyAccountTaxRecordsForTaxYearReact.Request();
            SetRequiredFields(model);

            model.PropertyAccountId = "x";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.DeleteTaxRecordsForTaxYear(model, expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_invalid_TaxYear__should_return_error_alert()
        {
            var model = new DeleteBankruptcyPropertyAccountTaxRecordsForTaxYearReact.Request();
            SetRequiredFields(model);

            model.TaxYear = "1900";

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.DeleteTaxRecordsForTaxYear(model, expectSuccess:false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_valid_info__should_make_the_change()
        {
            var model = new DeleteBankruptcyPropertyAccountTaxRecordsForTaxYearReact.Request();
            SetRequiredFields(model);

            var getResultBefore = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(model.PropertyAccountId);
            var taxRecordModel = getResultBefore.TaxRecords.First();
            model.TaxYear = taxRecordModel.TaxYear;

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.DeleteTaxRecordsForTaxYear(model);

            var getResultAfter = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(model.PropertyAccountId);
            getResultAfter.TaxRecords.Any().ShouldBeEqualTo(getResultBefore.TaxRecords.Any(x => x.TaxYear != model.TaxYear && !x.IsTotal));
            var match = getResultAfter.TaxRecords.FirstOrDefault(x => x.TaxYear == model.TaxYear);
            match.ShouldBeNull();
        }
    }
}
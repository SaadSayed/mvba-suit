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
    public class When_asked_to_DeleteAllTaxRecords_with_required_permission : SubcutaneousIntegrationTestBase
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
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyPropertyAccountsReactController>(c => c.DeleteAllTaxRecords(null));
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


        [Test][Retry(2)]
        public void Given_invalid_PropertyAccountId__should_return_error_alert()
        {
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.DeleteAllTaxRecords("x", expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_valid_info__should_make_the_change()
        {
            var propertyAccountId = CreatePropertyAccount();

            var getResultBefore = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(propertyAccountId);
            getResultBefore.TaxRecords.Any().ShouldBeTrue();

            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.DeleteAllTaxRecords(propertyAccountId);

            var getResultAfter = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Get(propertyAccountId);
            getResultAfter.TaxRecords.Any().ShouldBeFalse();
        }
    }
}
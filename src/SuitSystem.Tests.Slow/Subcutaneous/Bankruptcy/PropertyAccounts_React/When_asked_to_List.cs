using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.PropertyAccounts_React
{
    [TestFixture]
    public class When_asked_to_List : SubcutaneousIntegrationTestBase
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

        private BankruptcyPropertyAccountReactModel CreatePropertyAccount()
        {
            var model = new CreateBankruptcyPropertyAccountReact.Request();
            Common.SetRequiredFields(model);
            SetEnterprisePropertyAccountId(model);

            var createResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.Create(model);
            return createResult;
        }
        private void SetEnterprisePropertyAccountId(IHaveCreateBankruptcyPropertyAccountFields model)
        {
            model.EnterprisePropertyAccountId = _account.EnterprisePropertyAccountId;
        }

        [Test][Retry(2)]
        public void Given_empty_id__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.List("", expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_id_that_only_contains_spaces__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.List(" ", expectSuccess: false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_invalid_BankruptcyTractId__should_return_an_error_alert()
        {
            SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.List("6", expectSuccess: false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_valid_BankruptcyTractId_and_a_PropertyAccount_exists__should_return_it_in_the_list()
        {
            var createResult = CreatePropertyAccount();

            var listResult = SubcutaneousBankruptcyPropertyAccountsReactControllerWrapper.List(createResult.TractId);
            listResult.Any(x=>x.Id == createResult.Id).ShouldBeTrue();
        }
        
    }
}
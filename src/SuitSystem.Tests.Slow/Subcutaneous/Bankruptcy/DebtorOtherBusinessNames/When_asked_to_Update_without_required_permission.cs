using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.DebtorOtherBusinessNames
{
    [TestFixture]
    public class When_asked_to_Update_without_required_permission : SubcutaneousIntegrationTestBase
    {
        private DebtorOtherBusinessNamesReactModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyDebtorOtherBusinessNamesReactController>(c => c.Update(null));
            var model = new UpdateBankruptcyDebtorOtherBusinessNamesReact.Request();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Update(model);
        }

        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.BankruptcyDebtorOtherBusinessNamesReactController>(c => c.Update(null));

            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper.Update(new UpdateBankruptcyDebtorOtherBusinessNamesReact.Request{BankruptcyCaseId = _saved.BankruptcyCaseId}, expectSuccess:false));
        }
    }
}
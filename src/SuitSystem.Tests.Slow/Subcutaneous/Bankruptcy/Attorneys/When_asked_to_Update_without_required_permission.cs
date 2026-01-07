using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Attorneys
{
    [TestFixture]
    public class When_asked_to_Update_without_required_permission : SubcutaneousIntegrationTestBase
    {
        private BankruptcyAttorneyReactModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.BankruptcyAttorneysReactController>(c => c.Create(null));

            var model = new CreateBankruptcyAttorneyReact.Request();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousBankruptcyAttorneysReactControllerWrapper.Create(model);
        }

        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.BankruptcyAttorneysReactController>(c => c.Update(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousBankruptcyAttorneysReactControllerWrapper.Update(_saved));
        }
    }
}
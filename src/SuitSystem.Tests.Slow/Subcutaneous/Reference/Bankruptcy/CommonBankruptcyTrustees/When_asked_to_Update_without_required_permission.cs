using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.CommonBankruptcyTrustees
{
    [TestFixture]
    public class When_asked_to_Update_without_required_permission : SubcutaneousIntegrationTestBase
    {
        private CommonBankruptcyTrusteeModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonBankruptcyTrusteesController>(c => c.Create(null));
            var model = new CommonBankruptcyTrusteeModel();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousCommonBankruptcyTrusteesControllerWrapper.Create(model);
        }

        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.CommonBankruptcyTrusteesController>(c => c.Update(null));

            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousCommonBankruptcyTrusteesControllerWrapper.Update(_saved));
        }
    }
}
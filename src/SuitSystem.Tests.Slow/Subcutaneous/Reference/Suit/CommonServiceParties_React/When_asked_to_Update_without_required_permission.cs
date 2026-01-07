using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonServiceParties_React
{
    [TestFixture]
    public class When_asked_to_Update_without_required_permission : SubcutaneousIntegrationTestBase
    {
        private CommonServicePartyReactModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonServicePartiesReactController>(c => c.Create(null));
            var model = new CommonServicePartyReactModel();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousCommonServicePartiesReactControllerWrapper.Create(model);
        }

        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.CommonServicePartiesReactController>(c => c.Update(null));

            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousCommonServicePartiesReactControllerWrapper.Update(_saved, expectSuccess:false));
        }
    }
}
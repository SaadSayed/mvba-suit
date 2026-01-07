using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Users_React
{
    [TestFixture]
    public class When_asked_to_Clone_without_required_permission : SubcutaneousIntegrationTestBase
    {
        private UserReactModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersReactController>(c => c.Create(null));
            var model = new UserReactModel();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousUsersReactControllerWrapper.Create(model);
        }

        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.UsersReactController>(c => c.Clone(null));

            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousUsersReactControllerWrapper.Clone(_saved, expectSuccess:false));
        }
    }
}
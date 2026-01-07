using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Users_React
{
    [TestFixture]
    public class When_asked_to_RemoveAllUserImpersonatablePermissions_without_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.UsersReactController>(c => c.RemoveAllUserImpersonatablePermissions());
        }

        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions());
        }
    }
}
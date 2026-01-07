using NUnit.Framework;

using SuitSystem.Core.Service.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Users_React
{
    [TestFixture]
    public class When_asked_to_ChangeUserImpersonatedPermission_without_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.UsersReactController>(c => c.ChangeUserImpersonatedPermission(null));
        }

        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeBankruptcies);

            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName));
        }
    }
}
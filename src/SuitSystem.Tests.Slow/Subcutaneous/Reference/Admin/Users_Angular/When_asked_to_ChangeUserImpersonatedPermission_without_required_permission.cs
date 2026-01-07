using NUnit.Framework;

using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Users_Angular
{
    [TestFixture]
    public class When_asked_to_ChangeUserImpersonatedPermission_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            var model = new ChangeUserImpersonatedPermissionAngular.Request
            {
                PermissionName = nameof(PermissionModel.ToChangeBankruptcies)
            };
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.UsersController>(c => c.ChangeUserImpersonatedPermission(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousUsersControllerWrapper.ChangeUserImpersonatedPermission(model));
        }
    }
}
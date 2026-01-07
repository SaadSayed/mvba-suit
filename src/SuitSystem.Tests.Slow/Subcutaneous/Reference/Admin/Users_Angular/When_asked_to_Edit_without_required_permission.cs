using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Users_Angular
{
    [TestFixture]
    public class When_asked_to_Edit_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersController>(c => c.New());
            var model = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(model);
            model.PreferredName = "bob";

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.UsersController>(c => c.Save(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousUsersControllerWrapper.Save(model));
        }
    }
}
using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Attorneys_Angular
{
    [TestFixture]
    public class When_asked_to_Edit_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersController>(c => c.New());
            var userModel = SubcutaneousUsersControllerWrapper.New();
            Common.SetRequiredFields(userModel);
            Common.SetRequiredAttorneyFields(userModel);

            var saveResult = SubcutaneousUsersControllerWrapper.Save(userModel);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.AttorneysController>(c => c.Edit(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousAttorneysControllerWrapper.Edit(saveResult.AttorneyId));
        }
    }
}
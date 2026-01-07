using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Entities_React
{
    [TestFixture]
    public class When_asked_to_Get_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.EntitiesReactController>(c => c.Create(null));
            var model = new EntityReactModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousEntitiesReactControllerWrapper.Create(model);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.EntitiesReactController>(c => c.Get(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousEntitiesReactControllerWrapper.Get(saveResult.Id));
        }
    }
}
using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Offices_Angular
{
    [TestFixture]
    public class When_asked_to_Edit_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.OfficesController>(c => c.New());
            var model = SubcutaneousOfficesControllerWrapper.New();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousOfficesControllerWrapper.Save(model);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.OfficesController>(c => c.Edit(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousOfficesControllerWrapper.Edit(saveResult.Id));
        }
    }
}
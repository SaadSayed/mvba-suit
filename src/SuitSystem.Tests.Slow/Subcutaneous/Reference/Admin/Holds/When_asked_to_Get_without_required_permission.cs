using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Holds
{
    [TestFixture]
    public class When_asked_to_Get_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<HoldsController>(c => c.Create(null));
            var model = new HoldModel();
            HoldsCommon.SetRequiredFields(model);

            var saveResult = SubcutaneousHoldsControllerWrapper.Create(model);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<HoldsController>(c => c.Get(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousHoldsControllerWrapper.Get(saveResult.Id));
        }
    }
}
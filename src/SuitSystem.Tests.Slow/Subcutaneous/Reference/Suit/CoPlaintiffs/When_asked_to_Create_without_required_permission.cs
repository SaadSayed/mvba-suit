using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CoPlaintiffs
{
    [TestFixture]
    public class When_asked_to_Create_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffsController>(c => c.Get(null));

            var model = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(model);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffsController>(c => c.Create(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousCoPlaintiffsControllerWrapper.Create(model));
        }
    }
}
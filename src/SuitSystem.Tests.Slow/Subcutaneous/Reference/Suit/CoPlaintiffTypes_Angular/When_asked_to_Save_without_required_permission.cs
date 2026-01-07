using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CoPlaintiffTypes_Angular
{
    [TestFixture]
    public class When_asked_to_Save_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffTypesController>(c => c.New());
            var model = SubcutaneousCoPlaintiffTypesControllerWrapper.New();

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffTypesController>(c => c.Save(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousCoPlaintiffTypesControllerWrapper.Save(model));
        }
    }
}
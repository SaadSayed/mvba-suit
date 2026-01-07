using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CoPlaintiffTypes_Angular
{
    [TestFixture]
    public class When_asked_to_Edit_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffTypesController>(c => c.New());
            var model = SubcutaneousCoPlaintiffTypesControllerWrapper.New();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousCoPlaintiffTypesControllerWrapper.Save(model);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffTypesController>(c => c.Edit(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousCoPlaintiffTypesControllerWrapper.Edit(saveResult.Id));
        }
    }
}
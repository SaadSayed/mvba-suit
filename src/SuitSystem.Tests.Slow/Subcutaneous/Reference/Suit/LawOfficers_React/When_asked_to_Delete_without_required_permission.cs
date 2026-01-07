using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.LawOfficers_React
{
    [TestFixture]
    public class When_asked_to_Delete_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_existing__should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LawOfficersReactController>(c => c.Create(null));
            var model = new LawOfficerReactModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousLawOfficersReactControllerWrapper.Create(model);
            model.Id = saveResult.Id;

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.LawOfficersController>(c => c.Delete(0.ToString()));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousLawOfficersReactControllerWrapper.Delete(new[]{model.Id}));
        }
    }
}
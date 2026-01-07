using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.LawOfficers_Angular
{
    [TestFixture]
    public class When_asked_to_Edit_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_a_permission_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LawOfficersController>(c => c.Save(null));
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousLawOfficersControllerWrapper.Save(model);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.LawOfficersController>(c => c.Edit(0.ToString()));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousLawOfficersControllerWrapper.Edit(saveResult.Id));
        }
    }
}
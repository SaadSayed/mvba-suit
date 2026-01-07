using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.CommonClaimsAgents
{
    [TestFixture]
    public class When_asked_to_Delete_with_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_existing__should_return_a_success_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonClaimsAgentsReactController>(c => c.Create(null));
            var model = new CommonClaimsAgentReactModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousCommonClaimsAgentsReactControllerWrapper.Create(model);
            model.Id = saveResult.Id;

            SubcutaneousCommonClaimsAgentsReactControllerWrapper.Delete(new[]{model.Id}); // implicit
        }
    }
}
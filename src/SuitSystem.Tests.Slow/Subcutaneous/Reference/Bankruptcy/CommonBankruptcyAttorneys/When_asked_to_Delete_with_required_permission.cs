using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.CommonBankruptcyAttorneys
{
    [TestFixture]
    public class When_asked_to_Delete_with_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_existing__should_return_a_success_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonBankruptcyAttorneysController>(c => c.Create(null));
            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            model.Id = saveResult.Id;

            SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Delete(new[]{model.Id}); // implicit
        }
    }
}
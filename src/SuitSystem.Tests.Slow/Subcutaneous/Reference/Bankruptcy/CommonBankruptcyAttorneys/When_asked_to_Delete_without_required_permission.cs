using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Bankruptcy.CommonBankruptcyAttorneys
{
    [TestFixture]
    public class When_asked_to_Delete_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CommonBankruptcyAttorneysController>(c => c.Create(null));

            var model = new CommonBankruptcyAttorneyModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Create(model);
            model.Id = saveResult.Id;

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.CommonBankruptcyAttorneysController>(c => c.Delete(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousCommonBankruptcyAttorneysControllerWrapper.Delete(new[]{model.Id}));
        }
    }
}
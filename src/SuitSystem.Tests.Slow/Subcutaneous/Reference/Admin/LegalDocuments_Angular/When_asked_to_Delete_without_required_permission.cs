using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.LegalDocuments_Angular
{
    [TestFixture]
    public class When_asked_to_Delete_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_existing__should_return_a_success_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsController>(c => c.New());
            var model = SubcutaneousLegalDocumentsControllerWrapper.New();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousLegalDocumentsControllerWrapper.Save(model);
            model.Id = saveResult.Id;

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsController>(c => c.Delete(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousLegalDocumentsControllerWrapper.Delete(model.Id));
        }
    }
}
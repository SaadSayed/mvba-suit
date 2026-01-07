using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.LegalDocuments_Angular
{
    [TestFixture]
    public class When_asked_to_Save_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsController>(c => c.New());
            var model = SubcutaneousLegalDocumentsControllerWrapper.New();

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsController>(c => c.Save(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousLegalDocumentsControllerWrapper.Save(model));
        }
    }
}
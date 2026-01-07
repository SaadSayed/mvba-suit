using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.LegalDocuments_Angular
{
    [TestFixture]
    public class When_asked_to_create_a_new_LegalDocument_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsController>(c => c.New());
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousLegalDocumentsControllerWrapper.New());
        }
    }
}
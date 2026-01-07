using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.LegalDocuments_React
{
    [TestFixture]
    public class When_asked_to_Get_without_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsReactController>(c => c.Create(null));
            var model = new LegalDocumentReactModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousLegalDocumentsReactControllerWrapper.Create(model);

            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsReactController>(c => c.Get(null));
            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousLegalDocumentsReactControllerWrapper.Get(saveResult.Id));
        }
    }
}
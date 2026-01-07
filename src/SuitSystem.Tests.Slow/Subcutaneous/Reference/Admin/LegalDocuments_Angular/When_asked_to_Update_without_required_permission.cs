using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.LegalDocuments_Angular
{
    [TestFixture]
    public class When_asked_to_Update_without_required_permission : SubcutaneousIntegrationTestBase
    {
        private LegalDocumentAngularModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsController>(c => c.New());
            var model = SubcutaneousLegalDocumentsControllerWrapper.New();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousLegalDocumentsControllerWrapper.Save(model);
        }

        [Test][Retry(2)]
        public void Should_return_an_error_alert()
        {
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsController>(c => c.Update(null));

            Assert.Throws<ActionReturnedPermissionAlert>(() => SubcutaneousLegalDocumentsControllerWrapper.Update(_saved, expectSuccess:false));
        }
    }
}
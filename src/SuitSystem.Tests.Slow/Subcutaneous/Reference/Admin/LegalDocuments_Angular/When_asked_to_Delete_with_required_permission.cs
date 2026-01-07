using FluentAssert;

using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.LegalDocuments_Angular
{
    [TestFixture]
    public class When_asked_to_Delete_with_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_existing__should_return_a_success_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LegalDocumentsController>(c => c.New());
            var model = SubcutaneousLegalDocumentsControllerWrapper.New();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousLegalDocumentsControllerWrapper.Save(model);
            model.Id = saveResult.Id;

            var result = SubcutaneousLegalDocumentsControllerWrapper.Delete(model.Id);
            result.IsSuccess().ShouldBeTrue(() => result.Text);
        }
    }
}
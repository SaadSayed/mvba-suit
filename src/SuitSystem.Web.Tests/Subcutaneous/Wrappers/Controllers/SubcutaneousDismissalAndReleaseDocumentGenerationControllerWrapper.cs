using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousDismissalAndReleaseDocumentGenerationControllerWrapper
    {

        public static DocumentGenerationDetailsPageModel Edit(GetDocumentGenerationDetailsPageModel.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DismissalAndReleaseDocumentGenerationController, DocumentGenerationDetailsPageModel>(c => c.Edit(request));
            result.VerifySuccess();
            return result;
        }

        public static DocumentGenerationResultAngularModel Generate(DocumentGenerationRequestModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DismissalAndReleaseDocumentGenerationController, DocumentGenerationResultAngularModel>(c => c.Generate(model));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

    }
}

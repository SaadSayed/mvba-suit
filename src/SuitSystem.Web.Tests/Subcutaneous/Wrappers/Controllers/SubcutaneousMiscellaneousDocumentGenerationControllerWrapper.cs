using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousMiscellaneousDocumentGenerationControllerWrapper
    {

        public static DocumentGenerationDetailsPageModel Edit(GetDocumentGenerationDetailsPageModel.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<MiscellaneousDocumentGenerationController, DocumentGenerationDetailsPageModel>(c => c.Edit(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static DocumentGenerationResultAngularModel Generate(DocumentGenerationRequestModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<MiscellaneousDocumentGenerationController, DocumentGenerationResultAngularModel>(c => c.Generate(model));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

    }
}

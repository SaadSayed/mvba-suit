using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCertifiedMailDocumentGenerationControllerWrapper
    {

        public static DocumentGenerationDetailsPageModel Edit(GetDocumentGenerationDetailsPageModel.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CertifiedMailDocumentGenerationController, DocumentGenerationDetailsPageModel>(c => c.Edit(request));
            result.VerifySuccess();
            return result;
        }

        public static DocumentGenerationResultAngularModel Generate(GenerateCertifiedMail.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CertifiedMailDocumentGenerationController, DocumentGenerationResultAngularModel>(c => c.Generate(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

    }
}

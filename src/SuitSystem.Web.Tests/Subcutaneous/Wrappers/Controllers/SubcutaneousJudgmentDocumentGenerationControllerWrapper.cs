using System.Linq;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousJudgmentDocumentGenerationControllerWrapper
    {

        public static DocumentGenerationDetailsPageModel Edit(GetDocumentGenerationDetailsPageModel.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JudgmentDocumentGenerationController, DocumentGenerationDetailsPageModel>(c => c.Edit(request));
            result.VerifySuccess();
            return result;
        }

        public static DocumentGenerationResultAngularModel Generate(JudgmentDocumentGenerationModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<GenerateJudgmentDocument.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<JudgmentDocumentGenerationController, DocumentGenerationResultAngularModel>(c => c.Generate(request));
            if (!result.DocumentTypeResults.Any())
            {
                result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            }
            else
            {
                var resultModel = result.DocumentTypeResults.First();
                resultModel.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            }

            return result;
        }

    }
}

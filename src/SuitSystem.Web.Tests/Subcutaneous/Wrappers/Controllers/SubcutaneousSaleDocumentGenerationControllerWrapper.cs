using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousSaleDocumentGenerationControllerWrapper
    {

        public static SaleDocumentGenerationModel Edit(DocumentSelectorModel2 model)
        {
            var request = model.MapToRequest<DocumentSelectorComponentModel>();
            var result = SubcutaneousControllerTools.CallJsonAction<SaleDocumentGenerationController, SaleDocumentGenerationModel>(c => c.Edit(request));
            result.VerifySuccess();
            return result;
        }

        public static DocumentGenerationResultAngularModel Generate2(SaleDocumentGenerationModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<SaleDocumentGenerationComponentModel>();
            var result = SubcutaneousControllerTools.CallJsonAction<SaleDocumentGenerationController, DocumentGenerationResultAngularModel>(c => c.Generate2(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

    }
}

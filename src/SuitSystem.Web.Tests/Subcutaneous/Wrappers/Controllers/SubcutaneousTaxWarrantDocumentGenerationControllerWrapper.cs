using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousTaxWarrantDocumentGenerationControllerWrapper
    {

        public static DocumentGenerationDetailsPageModel Edit(GetDocumentGenerationDetailsPageModel.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TaxWarrantDocumentGenerationController, DocumentGenerationDetailsPageModel>(c => c.Edit(request));
            result.VerifySuccess();
            return result;
        }

        public static DocumentGenerationResultAngularModel Generate(TaxWarrantDocumentGenerationModel model)
        {
            var request = model.MapToRequest<GenerateTaxWarrantDocument.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TaxWarrantDocumentGenerationController, DocumentGenerationResultAngularModel>(c => c.Generate(request));
            result.VerifySuccess();
            return result;
        }

    }
}

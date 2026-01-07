using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousSetListDocumentGenerationControllerWrapper
    {

        public static SetListDocumentGenerationModel Edit(DocumentSelectorModel2 model)
        {
            var request = model.MapToRequest<EditSetListDocument.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SetListDocumentGenerationController, SetListDocumentGenerationModel>(c => c.Edit(request));
            result.VerifySuccess();
            return result;
        }

        public static DocumentGenerationResultAngularModel Generate(SetListDocumentGenerationModel model)
        {
            var request = model.MapToRequest<GenerateSetList.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SetListDocumentGenerationController, DocumentGenerationResultAngularModel>(c => c.Generate(request));
            result.VerifySuccess();
            return result;
        }

    }
}

using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCauseListDocumentGenerationControllerWrapper
    {

        public static CauseListDocumentGenerationModel Edit(GetCauseListDocumentGenerationModel.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CauseListDocumentGenerationController, CauseListDocumentGenerationModel>(c => c.Edit(request));
            result.VerifySuccess();
            return result;
        }

        public static DocumentGenerationResultAngularModel Generate(GenerateCauseList.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CauseListDocumentGenerationController, DocumentGenerationResultAngularModel>(c => c.Generate(request));
            result.VerifySuccess();
            return result;
        }

    }
}

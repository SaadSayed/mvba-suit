using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousDocumentSelectionControllerWrapper
    {

        public static Alert ValidateSelectionTypeCategories(ValidateDocumentGenerationAngular.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DocumentSelectionController, Alert>(c => c.ValidateSelectionTypeCategories(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static DocumentCategoriesModel GetSelectionTypeCategories(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DocumentSelectionController, DocumentCategoriesModel>(c => c.GetSelectionTypeCategories(id));
            result.VerifySuccess();
            return result;
        }

    }
}

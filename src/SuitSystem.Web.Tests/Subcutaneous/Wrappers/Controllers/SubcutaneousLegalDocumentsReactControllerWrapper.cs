
using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousLegalDocumentsReactControllerWrapper
    {
        public static Alert Delete(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<LegalDocumentsReactController, Alert>(c => c.Delete(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static LegalDocumentReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<LegalDocumentsReactController, ReactResponseModel<LegalDocumentReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static IList<LegalDocumentReactModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<LegalDocumentsReactController, ReactResponseListModel<LegalDocumentReactModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

        public static LegalDocumentReactModel Create(LegalDocumentReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<CreateLegalDocumentReact.Request>();
            // ReSharper disable once ConstantConditionalAccessQualifier
            // ReSharper disable once AssignNullToNotNullAttribute
            request.DocumentTypeKey = model?.DocumentType?.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<LegalDocumentsReactController, ReactResponseModel<LegalDocumentReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static LegalDocumentReactModel Update(LegalDocumentReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateLegalDocumentReact.Request>();
            // ReSharper disable once ConstantConditionalAccessQualifier
            // ReSharper disable once AssignNullToNotNullAttribute
            request.DocumentTypeKey = model?.DocumentType?.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<LegalDocumentsReactController, ReactResponseModel<LegalDocumentReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

    }
}

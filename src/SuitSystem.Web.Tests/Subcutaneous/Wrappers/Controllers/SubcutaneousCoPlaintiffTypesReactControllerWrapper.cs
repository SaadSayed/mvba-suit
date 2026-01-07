
using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;


namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCoPlaintiffTypesReactControllerWrapper
    {
        public static Alert Delete(string model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffTypesReactController, Alert>(c => c.Delete(model));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static Alert DeleteMultiple(DeleteMultipleCoPlaintiffTypesByIdReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffTypesReactController, Alert>(c => c.DeleteMultiple(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static CoPlaintiffTypeReactModel Get(string model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffTypesReactController, ReactResponseModel<CoPlaintiffTypeReactModel>>(c => c.Get(model));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static IList<CoPlaintiffTypeReactModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffTypesReactController, ReactResponseListModel<CoPlaintiffTypeReactModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

        public static CoPlaintiffTypeReactModel Create(CoPlaintiffTypeReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<CreateCoPlaintiffTypeReact.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffTypesReactController, ReactResponseModel<CoPlaintiffTypeReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static CoPlaintiffTypeReactModel Update(CoPlaintiffTypeReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateCoPlaintiffTypeReact.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffTypesReactController, ReactResponseModel<CoPlaintiffTypeReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }
    }
}

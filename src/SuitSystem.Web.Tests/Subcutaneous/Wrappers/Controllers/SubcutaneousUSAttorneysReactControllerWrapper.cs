
using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousUSAttorneysReactControllerWrapper
    {

        public static Alert Delete(IList<string> ids, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new DeleteMultipleUSAttorneysByIdReact.Request
            {
                ItemIds = ids
            };
            var result = SubcutaneousControllerTools.CallJsonAction<USAttorneysReactController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static USAttorneyReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<USAttorneysReactController, ReactResponseModel<USAttorneyReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static IList<USAttorneyReactModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<USAttorneysReactController, ReactResponseListModel<USAttorneyReactModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

        public static USAttorneyReactModel Create(USAttorneyReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<CreateUSAttorneyReact.Request>();
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.CourtDistrict = model.CourtDistrict?.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<USAttorneysReactController, ReactResponseModel<USAttorneyReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static USAttorneyReactModel Update(USAttorneyReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateUSAttorneyReact.Request>();
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.CourtDistrict = model.CourtDistrict?.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<USAttorneysReactController, ReactResponseModel<USAttorneyReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

    }
}

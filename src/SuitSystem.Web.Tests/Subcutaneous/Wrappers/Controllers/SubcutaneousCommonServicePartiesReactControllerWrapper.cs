
using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCommonServicePartiesReactControllerWrapper
    {
        public static Alert Delete(IList<string> ids, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new DeleteMultipleCommonServicePartiesByIdReact.Request
            {
                ItemIds = ids
            };
            var result = SubcutaneousControllerTools.CallJsonAction<CommonServicePartiesReactController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static CommonServicePartyReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonServicePartiesReactController, ReactResponseModel<CommonServicePartyReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static IList<CommonServicePartyReactModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonServicePartiesReactController, ReactResponseListModel<CommonServicePartyReactModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

        public static CommonServicePartyReactModel Create(CommonServicePartyReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<CreateCommonServicePartyReact.Request>();
            // ReSharper disable once AssignNullToNotNullAttribute
            request.ServicePartyTypeKey = ObjectExtensions.MapKeyAndDescriptionReactModelToString(model.ServicePartyType);
            var result = SubcutaneousControllerTools.CallJsonAction<CommonServicePartiesReactController, ReactResponseModel<CommonServicePartyReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static CommonServicePartyReactModel Update(CommonServicePartyReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateCommonServicePartyReact.Request>();
            // ReSharper disable once AssignNullToNotNullAttribute
            request.ServicePartyTypeKey = ObjectExtensions.MapKeyAndDescriptionReactModelToString(model.ServicePartyType);
            var result = SubcutaneousControllerTools.CallJsonAction<CommonServicePartiesReactController, ReactResponseModel<CommonServicePartyReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

    }
}

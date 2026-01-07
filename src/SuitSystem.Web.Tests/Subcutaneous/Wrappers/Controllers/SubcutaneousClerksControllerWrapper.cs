using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousClerksControllerWrapper
    {
        public static Alert Delete(IList<string> itemIds, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new DeleteMultipleClerksById.Request
            {
                ItemIds = itemIds
            };
            var result = SubcutaneousControllerTools.CallJsonAction<ClerksController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static ClerkModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ClerksController, ReactResponseModel<ClerkModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static IList<ClerkModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ClerksController, ReactResponseListModel<ClerkModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }
        
        public static ClerkModel Create(CreateClerk.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ClerksController, ReactResponseModel<ClerkModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static ClerkModel Update(ClerkModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateClerk.Request>();
            request.CourtesyTitleTypeKey = model.CourtesyTitleType.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<ClerksController, ReactResponseModel<ClerkModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }
    }
}

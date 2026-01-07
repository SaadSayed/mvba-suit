using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousNewspapersControllerWrapper
    {
        public static Alert Delete(IList<string> itemIds, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new DeleteMultipleNewspapersById.Request
            {
                ItemIds = itemIds
            };
            var result = SubcutaneousControllerTools.CallJsonAction<NewspapersController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static NewspaperModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<NewspapersController, ReactResponseModel<NewspaperModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static IList<NewspaperModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<NewspapersController, ReactResponseListModel<NewspaperModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

        public static NewspaperModel Create(NewspaperModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<CreateNewspaper.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<NewspapersController, ReactResponseModel<NewspaperModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static NewspaperModel Update(NewspaperModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateNewspaper.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<NewspapersController, ReactResponseModel<NewspaperModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }
    }
}

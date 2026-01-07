
using System.Collections.Generic;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousOfficesReactControllerWrapper
    {
        public static OfficeReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<OfficesReactController, ReactResponseModel<OfficeReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static IList<OfficeReactModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<OfficesReactController, ReactResponseListModel<OfficeReactModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

        public static OfficeReactModel Update(OfficeReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateOfficeReact.Request>();
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.OfficeTypeKey = model.OfficeType?.Key.EmptyToNull();
            var result = SubcutaneousControllerTools.CallJsonAction<OfficesReactController, ReactResponseModel<OfficeReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static OfficeReactModel Create(OfficeReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<CreateOfficeReact.Request>();
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.OfficeTypeKey = model.OfficeType?.Key.EmptyToNull();
            var result = SubcutaneousControllerTools.CallJsonAction<OfficesReactController, ReactResponseModel<OfficeReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

    }
}


using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousLawOfficersReactControllerWrapper
    {

        public static Alert Delete(IList<string> ids, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new DeleteMultipleLawOfficersByIdReact.Request
            {
                ItemIds = ids
            };
            var result = SubcutaneousControllerTools.CallJsonAction<LawOfficersReactController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static LawOfficerReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<LawOfficersReactController, ReactResponseModel<LawOfficerReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static IList<LawOfficerReactModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<LawOfficersReactController, ReactResponseListModel<LawOfficerReactModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

        public static LawOfficerReactModel Create(LawOfficerReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<CreateLawOfficerReact.Request>();
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.CountyKey = model.County?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.LawOfficerTypeKey = model.LawOfficerType?.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<LawOfficersReactController, ReactResponseModel<LawOfficerReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static LawOfficerReactModel Update(LawOfficerReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateLawOfficerReact.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<LawOfficersReactController, ReactResponseModel<LawOfficerReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

    }
}

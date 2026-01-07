
using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCommonDefendantsReactControllerWrapper
    {

        public static Alert Delete(IList<string> ids, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new DeleteMultipleCommonDefendantsByIdReact.Request
            {
                ItemIds = ids
            };
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsReactController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static CommonDefendantReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsReactController, ReactResponseModel<CommonDefendantReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static IList<CommonDefendantReactModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsReactController, ReactResponseListModel<CommonDefendantReactModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

        public static CommonDefendantReactModel Create(CommonDefendantReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<CreateCommonDefendantReact.Request>();
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.DefendantTypeKey = model.DefendantType?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.CapacityKey = model.Capacity?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.ServiceTypeKey = model.ServiceType?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.ServicePartyTypeKey = model.ServicePartyType?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.CommonServicePartyId = model.CommonServiceParty?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.BusinessIncorporationStateKey = model.BusinessIncorporationState?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.BusinessStatusKey = model.BusinessStatus?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.SecretaryOfStateTypeKey = model.SecretaryOfStateType?.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsReactController, ReactResponseModel<CommonDefendantReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static CommonDefendantReactModel Update(CommonDefendantReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateCommonDefendantReact.Request>();
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.DefendantTypeKey = model.DefendantType?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.CapacityKey = model.Capacity?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.ServiceTypeKey = model.ServiceType?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.ServicePartyTypeKey = model.ServicePartyType?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.CommonServicePartyId = model.CommonServiceParty?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.BusinessIncorporationStateKey = model.BusinessIncorporationState?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.BusinessStatusKey = model.BusinessStatus?.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.SecretaryOfStateTypeKey = model.SecretaryOfStateType?.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsReactController, ReactResponseModel<CommonDefendantReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

    }
}

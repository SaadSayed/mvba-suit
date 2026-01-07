
using System.Collections.Generic;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousPenaltyAndInterestRatesReactControllerWrapper
    {

        public static IList<PenaltyAndInterestRateReactModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<PenaltyAndInterestRatesReactController, ReactResponseListModel<PenaltyAndInterestRateReactModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

        public static PenaltyAndInterestRateReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<PenaltyAndInterestRatesReactController, ReactResponseModel<PenaltyAndInterestRateReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static PenaltyAndInterestRateReactModel Update(PenaltyAndInterestRateReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdatePenaltyAndInterestRateReact.Request>();
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.InterestCalcTypeKey = model.InterestCalcType?.Key.EmptyToNull();
            var result = SubcutaneousControllerTools.CallJsonAction<PenaltyAndInterestRatesReactController, ReactResponseModel<PenaltyAndInterestRateReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static PenaltyAndInterestRateReactModel Create(PenaltyAndInterestRateReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<CreatePenaltyAndInterestRateReact.Request>();
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.InterestCalcTypeKey = model.InterestCalcType?.Key.EmptyToNull();
            var result = SubcutaneousControllerTools.CallJsonAction<PenaltyAndInterestRatesReactController, ReactResponseModel<PenaltyAndInterestRateReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

    }
}

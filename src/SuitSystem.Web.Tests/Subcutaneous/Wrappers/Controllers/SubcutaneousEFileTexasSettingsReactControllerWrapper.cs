using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;


namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousEFileTexasSettingsReactControllerWrapper
    {

        public static EFileTexasSettingsReactModel Get()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasSettingsReactController, ReactResponseModel<EFileTexasSettingsReactModel>>(c => c.Get());
            result.VerifySuccess();
            return result.Item;
        }

        public static EFileTexasSettingsReactModel Update(EFileTexasSettingsReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateEFileTexasSettingsReact.Request>();
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.EFilingApiKey = model.EFilingApi?.Key.EmptyToNull();
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.PaymentAccountInfoKey = model.PaymentAccountInfo?.Key.EmptyToNull();
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasSettingsReactController, ReactResponseModel<EFileTexasSettingsReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

    }
}

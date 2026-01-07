using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;


namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousUserPreferencesReactControllerWrapper
    {
        public static Alert Delete(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UserPreferencesReactController, Alert>(c => c.Delete(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }
        public static UserPreferenceReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UserPreferencesReactController, ReactResponseModel<UserPreferenceReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }
        public static IList<UserPreferenceReactModel> List(string userKey, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UserPreferencesReactController, ReactResponseListModel<UserPreferenceReactModel>>(c => c.List(userKey));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Items;
        }
        public static UserPreferenceReactModel Create(CreateUserPreference.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UserPreferencesReactController, ReactResponseModel<UserPreferenceReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }
        public static UserPreferenceReactModel Update(UpdateUserPreference.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UserPreferencesReactController, ReactResponseModel<UserPreferenceReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

    }
}

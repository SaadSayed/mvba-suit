using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;


namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousAccountsReactControllerWrapper
    {

        public static ReactPageableResponseListModel<PropertyAccountSearchResultReactModel> SearchAccountsToAddTract(SearchAccountsToAddTractReact.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsReactController, ReactPageableResponseListModel<PropertyAccountSearchResultReactModel>>(c => c.SearchAccountsToAddTract(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static ReactPageableResponseListModel<PropertyAccountSearchResultReactModel> SearchAccountsToAddBankruptcyTract(SearchAccountsToAddBankruptcyTractReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsReactController, ReactPageableResponseListModel<PropertyAccountSearchResultReactModel>>(c => c.SearchAccountsToAddBankruptcyTract(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

    }
}

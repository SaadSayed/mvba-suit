using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcySearchReactControllerWrapper
    {

        public static ReactPageableResponseListModel<BankruptcyCaseListingReactModel> AdvancedSearch(AdvancedSearchBankruptciesReact.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcySearchReactController, ReactPageableResponseListModel<BankruptcyCaseListingReactModel>>(c => c.AdvancedSearch(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static ReactPageableResponseListModel<BankruptcyCaseListingReactModel> Search(SearchBankruptciesReact.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcySearchReactController, ReactPageableResponseListModel<BankruptcyCaseListingReactModel>>(c => c.Search(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

    }
}

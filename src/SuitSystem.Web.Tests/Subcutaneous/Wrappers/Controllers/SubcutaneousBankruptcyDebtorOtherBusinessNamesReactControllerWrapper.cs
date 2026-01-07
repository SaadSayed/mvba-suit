using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyDebtorOtherBusinessNamesReactControllerWrapper
    {

        public static DebtorOtherBusinessNamesReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyDebtorOtherBusinessNamesReactController, ReactResponseModel<DebtorOtherBusinessNamesReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static DebtorOtherBusinessNamesReactModel Update(UpdateBankruptcyDebtorOtherBusinessNamesReact.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyDebtorOtherBusinessNamesReactController, ReactResponseModel<DebtorOtherBusinessNamesReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }
    }
}

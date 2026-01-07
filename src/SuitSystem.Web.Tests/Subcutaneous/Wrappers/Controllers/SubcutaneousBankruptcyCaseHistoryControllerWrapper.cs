using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyCaseHistoryControllerWrapper
    {

        public static EntityHistoryModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseHistoryController, EntityHistoryModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteComment(DeleteBankruptcyCaseHistoryCommentAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseHistoryController, Alert>(c => c.DeleteComment(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert SaveComment(CreateBankruptcyCaseHistoryCommentAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseHistoryController, Alert>(c => c.SaveComment(request));
            result.VerifySuccess();
            return result;
        }

    }
}

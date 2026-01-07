using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousSaleHistoryControllerWrapper
    {

        public static EntityHistoryModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SaleHistoryController, EntityHistoryModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteComment(DeleteSaleHistoryComment.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SaleHistoryController, Alert>(c => c.DeleteComment(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert SaveComment(SaveSaleHistoryComment.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SaleHistoryController, Alert>(c => c.SaveComment(request));
            result.VerifySuccess();
            return result;
        }

    }
}

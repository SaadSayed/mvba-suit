using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCaseHistoryControllerWrapper
    {

        public static EntityHistoryModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseHistoryController, EntityHistoryModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteComment(DeleteCaseHistoryComment.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseHistoryController, Alert>(c => c.DeleteComment(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert SaveComment(CreateCaseHistoryCommentAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseHistoryController, Alert>(c => c.SaveComment(request));
            result.VerifySuccess();
            return result;
        }

    }
}

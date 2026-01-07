using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousSettingHistoryControllerWrapper
    {

        public static EntityHistoryModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SettingHistoryController, EntityHistoryModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteComment(DeleteSettingHistoryComment.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SettingHistoryController, Alert>(c => c.DeleteComment(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert SaveComment(SaveSettingHistoryComment.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SettingHistoryController, Alert>(c => c.SaveComment(request));
            result.VerifySuccess();
            return result;
        }

    }
}

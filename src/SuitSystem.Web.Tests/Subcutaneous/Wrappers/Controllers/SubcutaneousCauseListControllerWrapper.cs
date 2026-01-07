using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCauseListControllerWrapper
    {

        public static CauseListModel List(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CauseListController, CauseListModel>(c => c.List(id));
            result.VerifySuccess();
            return result;
        }

        public static CauseListModel Update(UpdateCauseList.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CauseListController, CauseListModel>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

    }
}
 
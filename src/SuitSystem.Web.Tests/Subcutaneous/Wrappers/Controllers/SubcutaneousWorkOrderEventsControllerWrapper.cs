using SuitSystem.Core;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousWorkOrderEventsControllerWrapper
    {

        public static WorkOrderEventPageModel Get(string workOrderEventId, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkOrderEventsController, ReactResponseModel<WorkOrderEventPageModel>>(c => c.Get(workOrderEventId));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }


        public static Alert Delete(string id, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkOrderEventsController, Alert>(c => c.Delete(id));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

    }
}

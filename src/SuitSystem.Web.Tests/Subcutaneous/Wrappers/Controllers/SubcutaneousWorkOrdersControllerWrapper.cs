using System.Diagnostics;

using SuitSystem.Core;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousWorkOrdersControllerWrapper
    {
        public static WorkOrderModel Get(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkOrdersController, ReactResponseModel<WorkOrderModel>>(c => c.Get(id));
            result.VerifySuccess();
            return result.Item;
        }

        public static Alert Delete(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkOrdersController, Alert>(c => c.Delete(id));
            result.VerifySuccess();
            return result;
        }

        public static ReactPageableResponseListModel<WorkOrderListItemModel> Search(SearchWorkOrders.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkOrdersController, ReactPageableResponseListModel<WorkOrderListItemModel>>(c => c.Search(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static WorkOrderModel Create(string jurisdictionLetterDefaultId)
        {
            var request = new CreateWorkOrder.Request
            {
                JurisdictionLetterDefaultId = jurisdictionLetterDefaultId
            };
            var result = SubcutaneousControllerTools.CallJsonAction<WorkOrdersController, ReactResponseModel<WorkOrderModel>>(c => c.Create(request));
            result.VerifySuccess();
            Debug.Assert(result.Item != null, "result.Item != null");
            result.Item.DateMailed = result.Item.DateMailed.EmptyToNull();
            return result.Item;
        }

        public static Alert UpdateStatus(UpdateWorkOrderStatus.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkOrdersController, Alert>(c => c.UpdateStatus(request));
            result.VerifySuccess();
            return result;
        }

        public static WorkOrderModel Update(UpdateWorkOrder.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            if (!(request.TaxCodeDate is null) && request.TaxCodeDate.Length == 0)
            {
                request.TaxCodeDate = null; // we do this b/c IsoDate coerces null date to "" as requested by Matt
            }

            if (!(request.TaxCodeYear is null) && request.TaxCodeYear.Length == 0)
            {
                request.TaxCodeYear = null;  // we do this b/c Create coerces null year to "" as requested by Matt
            }
            var result = SubcutaneousControllerTools.CallJsonAction<WorkOrdersController, ReactResponseModel<WorkOrderModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        // public static WorkOrderStatusModel ListWorkOrderStatus(ListWorkOrderStatus.Request request)
        // {
        //     var result = SubcutaneousControllerTools.CallJsonAction<WorkOrdersController, WorkOrderStatusModel>(c => c.ListWorkOrderStatus(request));
        //     result.VerifySuccess();
        //     return result;
        // }

        public static Alert Export()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkOrdersController, Alert>(c => c.Export());
            result.VerifySuccess();
            return result;
        }

        public static Alert Import()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkOrdersController, Alert>(c => c.Import());
            result.VerifySuccess();
            return result;
        }

    }
}

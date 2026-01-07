using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousWorkOrderFilesReactControllerWrapper
    {
        public static IList<WorkOrderFileListItemModel> List(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkOrderFilesReactController, ReactResponseListModel<WorkOrderFileListItemModel>>(c => c.List(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Items;
        }

        public static WorkOrderFileListItemModel UploadFile(string fileName, string fileDescription, bool isPublic, string workOrderNumber, string expectedMessage = null, bool expectSuccess = true)
        {
            var fileUploadInfo = new FileUploadInfo
            {
                FileDescription = fileDescription,
                FileName = fileName,
                IsPublic = isPublic,
                Id = new KeyValuePair<string, string>(nameof(UploadWorkOrderFileReact.Request.WorkOrderNumber), workOrderNumber)
            };

            var result = SubcutaneousControllerTools.CallJsonAction<WorkOrderFilesReactController, ReactResponseModel<WorkOrderFileListItemModel>>(c => c.UploadFile(), fileUploadInfo);
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static WorkOrderFileListItemModel Update(UpdateWorkOrderFileReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkOrderFilesReactController, ReactResponseModel<WorkOrderFileListItemModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }
        
        public static WorkOrderFileListItemModel Get(GetWorkOrderFileDetailsReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkOrderFilesReactController, ReactResponseModel<WorkOrderFileListItemModel>>(c => c.Get(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static Alert Delete(DeleteSelectedWorkOrderFilesReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkOrderFilesReactController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }
    }
}

using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCommonDefendantFilesReactControllerWrapper
    {

        public static IList<ReferenceFileReactModel> List(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantFilesReactController, ReactResponseListModel<ReferenceFileReactModel>>(c => c.List(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Items;
        }

        public static ReferenceFileReactModel Upload(string fileName, string fileDescription, bool isPublic, string commonDefendantId, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var fileUploadInfo = new FileUploadInfo
            {
                FileDescription = fileDescription,
                FileName = fileName,
                IsPublic = isPublic,
                Id = new KeyValuePair<string, string>(nameof(UploadCommonDefendantFileReact.Request.CommonDefendantId), commonDefendantId)
            };

            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantFilesReactController, ReactResponseModel<ReferenceFileReactModel>>(c => c.Upload(), fileUploadInfo);
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static Alert Delete(IList<string> fileIds, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new DeleteCommonDefendantFilesReact.Request
            {
                FileIds = fileIds
            };
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantFilesReactController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static ReferenceFileReactModel Update(ReferenceFileReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateCommonDefendantFileReact.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantFilesReactController, ReactResponseModel<ReferenceFileReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

    }
}

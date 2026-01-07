using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyFilesReactControllerWrapper
    {
        public static IList<FileReactModel> List(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyFilesReactController, ReactResponseListModel<FileReactModel>>(c => c.List(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Items;
        }

        public static FileReactModel UploadFile(string fileName, string fileDescription, bool isPublic, bool isStamped, string fileTypeId, string bankruptcyCaseId, string expectedMessage = null, bool expectSuccess = true)
        {
            var fileUploadInfo = new FileUploadInfo
            {
                FileDescription = fileDescription,
                FileName = fileName,
                IsPublic = isPublic,
                IsStamped = isStamped,
                FileTypeId = fileTypeId,
                Id = new KeyValuePair<string, string>(nameof(UploadBankruptcyFileReact.Request.BankruptcyCaseId), bankruptcyCaseId)
            };

            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyFilesReactController, ReactResponseModel<FileReactModel>>(c => c.UploadFile(), fileUploadInfo);
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static FileReactModel Update(UpdateBankruptcyFileReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyFilesReactController, ReactResponseModel<FileReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }
        
        public static FileReactModel Get(GetBankruptcyFileDetailsReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyFilesReactController, ReactResponseModel<FileReactModel>>(c => c.Get(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static Alert Delete(DeleteSelectedBankruptcyFilesReact.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyFilesReactController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }
    }
}

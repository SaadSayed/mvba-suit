using FluentAssert;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousFilesUploadControllerWrapper
    {

        public static Alert Delete(DeleteUploadedFileAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FilesUploadController, Alert>(c => c.Delete(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Update(UpdateUploadedFileAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FilesUploadController, Alert>(c => c.Update(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Save(CreateUploadedDocumentAngular.Request request)
        {
            var mediator = IoCUtility.GetInstance<IMediator>();
            var uploadResult = SubcutaneousControllerTools.CallJsonAction<FilesUploadController, SessionModel>(c => c.Save(request));
            uploadResult.Alert.IsSuccess().ShouldBeTrue("Expected success but was " + uploadResult.Alert.Type + " -- " + uploadResult.Alert.Text);
            var result2 = mediator.Send(new UploadDocumentAngular.Request(uploadResult.Key, new SubcutaneousHttpPostedFileBaseWrapper(request.FileName))).Result;
            return result2;
        }

        public static Alert UploadFile()
        {
            return Alert.Failure("Use Save()");
        }

        public static Alert DownloadFile(FileDownloadModel2 model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FilesUploadController, Alert>(c => c.DownloadFile(model));
            result.VerifySuccess();
            return result;
        }

    }
}

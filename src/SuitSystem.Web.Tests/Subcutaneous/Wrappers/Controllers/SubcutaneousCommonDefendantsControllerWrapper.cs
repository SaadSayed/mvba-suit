using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCommonDefendantsControllerWrapper
    {

        public static Alert Delete(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsController, Alert>(c => c.Delete(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteMultiple(DeleteMultipleCommonDefendantsByIdAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsController, Alert>(c => c.DeleteMultiple(request));
            result.VerifySuccess();
            return result;
        }

        public static CommonDefendantAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsController, CommonDefendantAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static EntityFileListModel ListFiles(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsController, EntityFileListModel>(c => c.ListFiles(id));
            result.VerifySuccess();
            return result;
        }

        public static CommonServicePartyLookupResponse GetCommonServicePartyInfo(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsController, CommonServicePartyLookupResponse>(c => c.GetCommonServicePartyInfo(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert PrintLabel(GenerateCommonDefendantAddressLabelAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsController, Alert>(c => c.PrintLabel(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert PrintLabels(GenerateMultipleCommonDefendantAddressLabelsInOneFileAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsController, Alert>(c => c.PrintLabels(request));
            result.VerifySuccess();
            return result;
        }

        public static ListModel<CommonDefendantListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsController, ListModel<CommonDefendantListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result;
        }

        public static CommonDefendantAngularModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsController, CommonDefendantAngularModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

        public static CommonDefendantAngularModel Save(CommonDefendantAngularModel model)
        {
            var request = model.MapToRequest<CreateCommonDefendantAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsController, AngularResponseModel<CommonDefendantAngularModel>>(c => c.Save(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static CommonDefendantAngularModel Update(CommonDefendantAngularModel model)
        {
            var request = model.MapToRequest<UpdateCommonDefendantAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsController, AngularResponseModel<CommonDefendantAngularModel>>(c => c.Update(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static SessionModel PrepareDefendantFileToUpload(PrepareToUploadFile.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsController, SessionModel>(c => c.PrepareDefendantFileToUpload(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UploadDefendantFile()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsController, Alert>(c => c.UploadDefendantFile());
            result.VerifySuccess();
            return result;
        }

        public static Alert PrepareDefendantFileToDownload(FileDownloadModel2 model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsController, Alert>(c => c.PrepareDefendantFileToDownload(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteFiles(DeleteCommonDefendantFileAngular.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsController, Alert>(c => c.DeleteFiles(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static Alert UpdateFile(UpdateCommonDefendantFileAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonDefendantsController, Alert>(c => c.UpdateFile(request));
            result.VerifySuccess();
            return result;
        }

    }
}

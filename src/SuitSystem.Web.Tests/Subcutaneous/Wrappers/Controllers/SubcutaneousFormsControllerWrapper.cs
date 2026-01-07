using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousFormsControllerWrapper
    {

        public static Alert Delete(DeleteFormByIdAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FormsController, Alert>(c => c.Delete(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DownloadFileKey(FileDownloadModel2 model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FormsController, Alert>(c => c.DownloadFileKey(model));
            result.VerifySuccess();
            return result;
        }

        public static FormAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FormsController, FormAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static ListModel<ListFormBankItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FormsController, ListModel<ListFormBankItemModel>>(c => c.List());
            result.VerifySuccess();
            return result;
        }

        public static ListModel<ListFormBankItemModel> ListInactive()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FormsController, ListModel<ListFormBankItemModel>>(c => c.ListInactive());
            result.VerifySuccess();
            return result;
        }

        public static FormAngularModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FormsController, FormAngularModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

        public static FormAngularModel Save(FormAngularModel model)
        {
            var request = model.MapToRequest<CreateFormAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<FormsController, AngularResponseModel<FormAngularModel>>(c => c.Save(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static FormAngularModel Update(FormAngularModel model)
        {
            var request = model.MapToRequest<UpdateFormAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<FormsController, AngularResponseModel<FormAngularModel>>(c => c.Update(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static Alert UploadFile()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FormsController, Alert>(c => c.UploadFile());
            result.VerifySuccess();
            return result;
        }

        public static SessionModel SaveFile(CreateFormsFileAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FormsController, SessionModel>(c => c.SaveFile(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteFile(DeleteFormsBankFileAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FormsController, Alert>(c => c.DeleteFile(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Deactivate(DeactivateFormAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FormsController, Alert>(c => c.Deactivate(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Reactivate(ReactivateFormAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FormsController, Alert>(c => c.Reactivate(request));
            result.VerifySuccess();
            return result;
        }

    }
}

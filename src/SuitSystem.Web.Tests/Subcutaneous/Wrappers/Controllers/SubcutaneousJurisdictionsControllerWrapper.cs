using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousJurisdictionsControllerWrapper
    {

        public static JurisdictionAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsController, JurisdictionAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }
        
        public static ListModel<JurisdictionListItemAngularModel> ListAll()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsController, ListModel<JurisdictionListItemAngularModel>>(c => c.ListAll());
            result.VerifySuccess();
            return result;
        }

        public static ListModel<JurisdictionListItemAngularModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsController, ListModel<JurisdictionListItemAngularModel>>(c => c.List());
            result.VerifySuccess();
            return result;
        }

        public static JurisdictionAngularModel Save(JurisdictionAngularModel model)
        {
            var request = model.MapToRequest<CreateJurisdictionAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsController, AngularResponseModel<JurisdictionAngularModel>>(c => c.Save(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static JurisdictionAngularModel Update(JurisdictionAngularModel model)
        {
            var request = model.MapToRequest<UpdateJurisdictionAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsController, AngularResponseModel<JurisdictionAngularModel>>(c => c.Update(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static JurisdictionAngularModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsController, JurisdictionAngularModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateBTotalsPriorities(UpdateBTotalsPrioritiesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsController, Alert>(c => c.UpdateBTotalsPriorities(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Sort(SortJurisdictions.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsController, Alert>(c => c.Sort(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeactivateSelectedSubjurisdictions(DeactivateSelectedSubjurisdictions.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsController, Alert>(c => c.DeactivateSelectedSubjurisdictions(request));
            result.VerifySuccess();
            return result;
        }

        public static SessionModel PrepareJurisdictionFileToUpload(PrepareToUploadFile.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsController, SessionModel>(c => c.PrepareJurisdictionFileToUpload(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UploadJurisdictionFile()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsController, Alert>(c => c.UploadJurisdictionFile());
            result.VerifySuccess();
            return result;
        }

        public static Alert PrepareJurisdictionFileToDownload(FileDownloadModel2 model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsController, Alert>(c => c.PrepareJurisdictionFileToDownload(model));
            result.VerifySuccess();
            return result;
        }

        public static EntityFileListModel ListFiles(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsController, EntityFileListModel>(c => c.ListFiles(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteFiles(DeleteJurisdictionFile.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsController, Alert>(c => c.DeleteFiles(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateFile(UpdateJurisdictionFile.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionsController, Alert>(c => c.UpdateFile(request));
            result.VerifySuccess();
            return result;
        }
    }
}

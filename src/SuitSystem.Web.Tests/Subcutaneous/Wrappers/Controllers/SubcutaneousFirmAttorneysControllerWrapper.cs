
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousFirmAttorneysControllerWrapper
    {

        public static FirmAttorneyAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FirmAttorneysController, FirmAttorneyAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static ListModel<ReferenceFirmAttorneyListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FirmAttorneysController, ListModel<ReferenceFirmAttorneyListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result;
        }

        public static FirmAttorneyAngularModel New(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FirmAttorneysController, FirmAttorneyAngularModel>(c => c.New(id));
            result.VerifySuccess();
            return result;
        }

        public static FirmAttorneyAngularModel Save(CreateReferenceFirmAttorneyAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FirmAttorneysController, AngularResponseModel<FirmAttorneyAngularModel>>(c => c.Save(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static FirmAttorneyAngularModel Update(UpdateReferenceFirmAttorneyAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FirmAttorneysController, AngularResponseModel<FirmAttorneyAngularModel>>(c => c.Update(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static FirmAttorneyAngularModel GetFirmLocation(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FirmAttorneysController, FirmAttorneyAngularModel>(c => c.GetFirmLocation(id));
            result.VerifySuccess();
            return result;
        }

    }
}

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousUSAttorneysControllerWrapper
    {

        public static Alert Delete(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<USAttorneysController, Alert>(c => c.Delete(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteMultiple(DeleteMultipleUSAttorneysByIdAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<USAttorneysController, Alert>(c => c.DeleteMultiple(request));
            result.VerifySuccess();
            return result;
        }

        public static USAttorneyAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<USAttorneysController, USAttorneyAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static ListModel<USAttorneyListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<USAttorneysController, ListModel<USAttorneyListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result;
        }

        public static USAttorneyAngularModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<USAttorneysController, USAttorneyAngularModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

        public static Alert PrintLabel(GenerateUSAttorneyAddressLabelAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<USAttorneysController, Alert>(c => c.PrintLabel(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert PrintLabels(GenerateMultipleUSAttorneyAddressLabelsInOneFileAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<USAttorneysController, Alert>(c => c.PrintLabels(request));
            result.VerifySuccess();
            return result;
        }

        public static USAttorneyAngularModel Save(CreateUSAttorneyAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<USAttorneysController, AngularResponseModel<USAttorneyAngularModel>>(c => c.Save(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static USAttorneyAngularModel Update(UpdateUSAttorneyAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<USAttorneysController, AngularResponseModel<USAttorneyAngularModel>>(c => c.Update(request));
            result.VerifySuccess();
            return result.Item;
        }

    }
}

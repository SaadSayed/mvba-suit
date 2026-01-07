using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCommonServicePartiesControllerWrapper
    {

        public static Alert Delete(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonServicePartiesController, Alert>(c => c.Delete(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteMultiple(DeleteMultipleCommonServicePartiesByIdAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonServicePartiesController, Alert>(c => c.DeleteMultiple(request));
            result.VerifySuccess();
            return result;
        }

        public static CommonServicePartyAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonServicePartiesController, CommonServicePartyAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static ListModel<CommonServicePartyListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonServicePartiesController, ListModel<CommonServicePartyListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result;
        }

        public static CommonServicePartyAngularModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonServicePartiesController, CommonServicePartyAngularModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

        public static Alert PrintLabel(GenerateCommonServicePartyAddressLabelAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonServicePartiesController, Alert>(c => c.PrintLabel(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert PrintLabels(GenerateMultipleCommonServicePartyAddressLabelsInOneFileAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonServicePartiesController, Alert>(c => c.PrintLabels(request));
            result.VerifySuccess();
            return result;
        }

        public static CommonServicePartyAngularModel Save(CreateCommonServicePartyAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonServicePartiesController, AngularResponseModel<CommonServicePartyAngularModel>>(c => c.Save(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static CommonServicePartyAngularModel Update(CommonServicePartyAngularModel model)
        {
            var request = model.MapToRequest<UpdateCommonServicePartyAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<CommonServicePartiesController, AngularResponseModel<CommonServicePartyAngularModel>>(c => c.Update(request));
            result.VerifySuccess();
            return result.Item;
        }

    }
}

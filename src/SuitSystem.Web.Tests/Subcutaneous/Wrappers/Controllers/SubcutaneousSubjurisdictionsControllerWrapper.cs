using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousSubjurisdictionsControllerWrapper
    {

        public static SubjurisdictionModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubjurisdictionsController, SubjurisdictionModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static SubjurisdictionModel Update(SubjurisdictionModel model)
        {
            var request = model.MapToRequest<UpdateSubjurisdictionAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SubjurisdictionsController, AngularResponseModel<SubjurisdictionModel>>(c => c.Update(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static SubjurisdictionModel DeleteCollectionFee(DeleteSubjurisdictionCollectionFeeAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubjurisdictionsController, SubjurisdictionModel>(c => c.DeleteCollectionFee(request));
            result.VerifySuccess();
            return result;
        }

        public static SubjurisdictionModel AddCollectionFee(AddSubjurisdictionCollectionFeeAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubjurisdictionsController, SubjurisdictionModel>(c => c.AddCollectionFee(request));
            result.VerifySuccess();
            return result;
        }

        public static SubjurisdictionModel New(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubjurisdictionsController, SubjurisdictionModel>(c => c.New(id));
            result.VerifySuccess();
            return result;
        }

        public static SubjurisdictionModel Save(SubjurisdictionModel model)
        {
            var request = model.MapToRequest<CreateSubjurisdictionAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SubjurisdictionsController, AngularResponseModel<SubjurisdictionModel>>(c => c.Save(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static ListModel<SubjurisdictionListItemModel> List(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubjurisdictionsController, ListModel<SubjurisdictionListItemModel>>(c => c.List(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert Sort(SortSubjurisdictionsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubjurisdictionsController, Alert>(c => c.Sort(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Deactivate(DeactivateSubjurisdictionAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubjurisdictionsController, Alert>(c => c.Deactivate(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Reactivate(ReactivateSubjurisdictionAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubjurisdictionsController, Alert>(c => c.Reactivate(request));
            result.VerifySuccess();
            return result;
        }

    }
}

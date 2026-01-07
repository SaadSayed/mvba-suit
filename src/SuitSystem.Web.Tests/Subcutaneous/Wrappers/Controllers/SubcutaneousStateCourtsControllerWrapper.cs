using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousStateCourtsControllerWrapper
    {

        public static Alert Delete(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StateCourtsController, Alert>(c => c.Delete(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteMultiple(DeleteMultipleStateCourtsByIdAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StateCourtsController, Alert>(c => c.DeleteMultiple(request));
            result.VerifySuccess();
            return result;
        }

        public static StateCourtAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StateCourtsController, StateCourtAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static ListModel<StateCourtListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StateCourtsController, ListModel<StateCourtListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result;
        }

        public static StateCourtAngularModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StateCourtsController, StateCourtAngularModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

        public static StateCourtAngularModel Save(CreateStateCourtAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StateCourtsController, AngularResponseModel<StateCourtAngularModel>>(c => c.Save(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static Alert RefreshCodesForStateCourt(RefreshEfileTexasCodesForStateCourtAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StateCourtsController, Alert>(c => c.RefreshCodesForStateCourt(request));
            result.VerifySuccess();
            return result;
        }

        public static StateCourtAngularModel Update(UpdateStateCourtAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StateCourtsController, AngularResponseModel<StateCourtAngularModel>>(c => c.Update(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static ConfigureStateCourtEFilingModel Configure(string countyId, string stateCourtId)
        {
            // Configure(int id, int referrerId)
            var result = SubcutaneousControllerTools.CallJsonAction<StateCourtsController, ConfigureStateCourtEFilingModel>(c => c.Configure(countyId, stateCourtId));
            result.VerifySuccess();
            return result;
        }
    }
}

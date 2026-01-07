using SuitSystem.Core;
using SuitSystem.Core.Domain.Raven;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousFirmsControllerWrapper
    {

        public static ListModel<ReferenceFirmListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FirmsController, ListModel<ReferenceFirmListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result;
        }

        public static FirmModel Edit(RavenControlNumber id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FirmsController, FirmModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static FirmModel New(RavenControlNumber id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FirmsController, FirmModel>(c => c.New(id));
            result.VerifySuccess();
            return result;
        }

        public static FirmModel Save(CreateReferenceFirmAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FirmsController, AngularResponseModel<FirmModel>>(c => c.Save(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static SavedModelWithStringId AddLocation(CreateReferenceFirmLocationAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FirmsController, SavedModelWithStringId>(c => c.AddLocation(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateLocation(UpdateReferenceFirmLocationAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FirmsController, Alert>(c => c.UpdateLocation(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteLocation(DeleteReferenceFirmLocationAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FirmsController, Alert>(c => c.DeleteLocation(request));
            result.VerifySuccess();
            return result;
        }

        public static FirmModel Update(UpdateReferenceFirmAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<FirmsController, AngularResponseModel<FirmModel>>(c => c.Update(request));
            result.VerifySuccess();
            return result.Item;
        }

    }
}

using SuitSystem.Core;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousAttorneysControllerWrapper
    {
        public static AttorneyAngularModel Edit(string id, string expectedMessage=null)
        {
            ThreadExtensions.RemoveKey(nameof(MediatorExtensions.TryGetUserAndResolveAlias));
            var result = SubcutaneousControllerTools.CallJsonAction<AttorneysController, AttorneyAngularModel>(c => c.Edit(id));
            result.VerifySuccess(expectedMessage);
            return result;
        }

        public static AttorneyAngularModel Update(AttorneyAngularModel model, string errorMessage=null)
        {
            ThreadExtensions.RemoveKey(nameof(MediatorExtensions.TryGetUserAndResolveAlias));
            var request = model.MapToRequest<UpdateAttorneyAngular.Request>();
            request.GenderKey = model.Gender;
            request.EFileTexasGuidKey = model.EFileTexasGuid?.SelectedValue?.Key;

            var result = SubcutaneousControllerTools.CallJsonAction<AttorneysController, AngularResponseModel<AttorneyAngularModel>>(c => c.Update(request));
            result.VerifySuccess(errorMessage);
            return result.Item;
        }

        public static ListModel<AttorneyListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AttorneysController, ListModel<AttorneyListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result;
        }

        public static Alert MakeSigningAttorneyForAllBankruptcies(MakeSigningAttorneyForAllBankruptciesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AttorneysController, Alert>(c => c.MakeSigningAttorneyForAllBankruptcies(request));
            result.VerifySuccess();
            return result;
        }

    }
}

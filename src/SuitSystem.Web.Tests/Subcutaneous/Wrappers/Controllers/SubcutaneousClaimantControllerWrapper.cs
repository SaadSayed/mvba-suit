using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousClaimantControllerWrapper
    {

        public static BankruptcyClaimantAngularModel New(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ClaimantController, BankruptcyClaimantAngularModel>(c => c.New(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert Delete(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ClaimantController, Alert>(c => c.Delete(id));
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyClaimantAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ClaimantController, BankruptcyClaimantAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert Update(UpdateBankruptcyClaimantAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ClaimantController, Alert>(c => c.Update(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Reactivate(ReactivateBankruptcyClaimantAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ClaimantController, Alert>(c => c.Reactivate(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Deactivate(DeactivateBankruptcyClaimantAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ClaimantController, Alert>(c => c.Deactivate(request));
            result.VerifySuccess();
            return result;
        }

        public static ClaimantInfoResponseAngularModel SelectJurisdictionsForCounty(SelectBankruptcyClaimantJurisdictionsForCountyAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ClaimantController, ClaimantInfoResponseAngularModel>(c => c.SelectJurisdictionsForCounty(request));
            result.VerifySuccess();
            return result;
        }

        public static ClaimantInfoResponseAngularModel GetRelatedJurisdictions(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ClaimantController, ClaimantInfoResponseAngularModel>(c => c.GetRelatedJurisdictions(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert Save(BankruptcyClaimantAngularModel model)
        {
            var request = model.MapToRequest<CreateBankruptcyClaimantAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<ClaimantController, Alert>(c => c.Save(request));
            result.VerifySuccess();
            return result;
        }

    }
}

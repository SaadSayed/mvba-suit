using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousSubstantialListControllerWrapper
    {

        public static SubstantialListRequestModel Index()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubstantialListController, SubstantialListRequestModel>(c => c.Index());
            result.VerifySuccess();
            return result;
        }

        public static MultiSelectModel LoadSubjurisdictions(SubstantialListRequestModel model)
        {
            var request = model.MapToRequest<LoadSubjurisdictionsForJurisdictionOrderedByDisplayOrderNumberAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<SubstantialListController, MultiSelectModel>(c => c.LoadSubjurisdictions(request));
            result.VerifySuccess();
            return result;
        }

        public static SubstantialListRequestModel OwnerRequest(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubstantialListController, SubstantialListRequestModel>(c => c.OwnerRequest(id));
            result.VerifySuccess();
            return result;
        }

        public static PropertyOwnerSearchResponseModel Search(SubstantialListRequestModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubstantialListController, PropertyOwnerSearchResponseModel>(c => c.Search(model));
            result.VerifySuccess();
            return result;
        }

        public static PropertyOwnerSearchResponseModel SearchOwners(SubstantialListRequestModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubstantialListController, PropertyOwnerSearchResponseModel>(c => c.SearchOwners(model));
            result.VerifySuccess();
            return result;
        }

        public static PropertyAccountSearchResponseModel SearchAccounts(SubstantialListRequestModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubstantialListController, PropertyAccountSearchResponseModel>(c => c.SearchAccounts(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateDelinquentTaxStatements(SubstantialListRequestModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubstantialListController, Alert>(c => c.GenerateDelinquentTaxStatements(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateDDL(SubstantialListRequestModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubstantialListController, Alert>(c => c.GenerateDDL(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateTaxRecords(SubstantialListRequestModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubstantialListController, Alert>(c => c.GenerateTaxRecords(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateTaxRecordsInMapoutFormat(SubstantialListRequestModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubstantialListController, Alert>(c => c.GenerateTaxRecordsInMapoutFormat(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateSubstantialList(SubstantialListRequestModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubstantialListController, Alert>(c => c.GenerateSubstantialList(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateAccountExport(SubstantialListRequestModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SubstantialListController, Alert>(c => c.GenerateAccountExport(model));
            result.VerifySuccess();
            return result;
        }

    }
}

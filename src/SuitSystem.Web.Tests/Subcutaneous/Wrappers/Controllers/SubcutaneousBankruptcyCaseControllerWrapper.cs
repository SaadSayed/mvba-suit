using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyCaseControllerWrapper
    {

        public static BankruptcyCaseEditAngularModel Edit(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseController, BankruptcyCaseEditAngularModel>(c => c.Edit(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static CourtsForState GetCourtDistrictsForState(string selectedStateKey)
        {
            var request = new GetCourtDistrictsForStateAngular.Request
            {
                SelectedStateKey = selectedStateKey
            };
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseController, CourtsForState>(c => c.GetCourtDistrictsForState(request));
            result.VerifySuccess();
            return result;
        }

        public static DivisionsForCourt GetCourtDivisionsForStateAndDistrict(GetCourtDivisionsForStateAndDistrictAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseController, DivisionsForCourt>(c => c.GetCourtDivisionsForStateAndDistrict(request));
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyCaseEditAngularModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseController, BankruptcyCaseEditAngularModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

        public static BankruptcyCaseEditAngularModel PopulateBankruptcyCase(string pacerSummary, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new ConvertPacerTextToBankruptcyCaseAngular.Request
            {
                PacerSummary = pacerSummary
            };
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseController, BankruptcyCaseEditAngularModel>(c => c.PopulateBankruptcyCase(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static BankruptcyCaseViewModel Save(BankruptcyCaseEditAngularModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<CreateBankruptcyCaseAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseController, AngularResponseModel<BankruptcyCaseViewModel>>(c => c.Save(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static BankruptcyCaseViewModel Update(BankruptcyCaseEditAngularModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateBankruptcyCaseAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseController, AngularResponseModel<BankruptcyCaseViewModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static BankruptcyCaseViewModel Details(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseController, BankruptcyCaseViewModel>(c => c.Details(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static Alert Delete(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseController, Alert>(c => c.Delete(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static BankruptcySuitSearchResults SearchSuitsForBankruptcyCase(SearchSuitsForBankruptcyCaseAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseController, BankruptcySuitSearchResults>(c => c.SearchSuitsForBankruptcyCase(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert AddSuitsToBankruptcyCase(AddSuitsToBankruptcyCaseAngular.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseController, Alert>(c => c.AddSuitsToBankruptcyCase(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static Alert RemoveSuitFromBankruptcyCase(RemoveSuitFromBankruptcyCaseAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseController, Alert>(c => c.RemoveSuitFromBankruptcyCase(request));
            result.VerifySuccess();
            return result;
        }

        public static CasePropertyAccountTaxUpdateAngularModel ShowTaxes(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseController, CasePropertyAccountTaxUpdateAngularModel>(c => c.ShowTaxes(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static Alert UpdateTaxes(SaveUpdatedBankruptcyTaxesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseController, Alert>(c => c.UpdateTaxes(request));
            result.VerifySuccess();
            return result;
        }

        public static FileUploadAngularModel ShowUploadFiles(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseController, FileUploadAngularModel>(c => c.ShowUploadFiles(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static FileUploadAngularModel SortUploadedFiles(ShowBankruptcyUploadFilesAngular.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseController, FileUploadAngularModel>(c => c.SortUploadedFiles(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static Alert SendLastAction(int id)
        {
            var request = new SendBankruptcyLastActionsAngular.Request
            {
                Id = id.ToString()
            };
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCaseController, Alert>(c => c.SendLastAction(request));
            result.VerifySuccess();
            return result;
        }

    }
}

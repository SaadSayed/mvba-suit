using FluentAssert;

using SuitSystem.Core;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCaseControllerWrapper
    {

        public static Alert DeactivateSelectedTracts(DeactivateSelectedSuitCaseTractsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, Alert>(c => c.DeactivateSelectedTracts(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert ReactivateSelectedTracts(ReactivateSelectedSuitCaseTractsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, Alert>(c => c.ReactivateSelectedTracts(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeactivateSelectedDefendants(DeactivateSelectedSuitCaseDefendantsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, Alert>(c => c.DeactivateSelectedDefendants(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert ReactivateSelectedDefendants(ReactivateSelectedSuitCaseDefendantsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, Alert>(c => c.ReactivateSelectedDefendants(request));
            result.VerifySuccess();
            return result;
        }

        public static TaxCalculationModel CalculateTaxes(CalculateSuitCaseTotalTaxAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, TaxCalculationModel>(c => c.CalculateTaxes(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Delete(string caseId, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new DeleteSuitCaseByIdAngular.Request { Id = caseId };
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, Alert>(c => c.Delete(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static Alert Reactivate(ReactivateSuitCaseByIdAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, Alert>(c => c.Reactivate(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Deactivate(DeactivateSuitCaseByIdAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, Alert>(c => c.Deactivate(request));
            result.VerifySuccess();
            return result;
        }

        public static SuitCaseDetailsModel Details(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, SuitCaseDetailsModel>(c => c.Details(id));
            result.VerifySuccess();
            return result;
        }

        public static SuitBankruptcySearchResults SearchBankruptciesForCase(SearchBankruptciesForSuitCaseAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, SuitBankruptcySearchResults>(c => c.SearchBankruptciesForCase(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert AddBankruptciesToCase(AddBankruptciesToSuitCaseAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, Alert>(c => c.AddBankruptciesToCase(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert SendLastAction(SendSuitCaseLastActionsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, Alert>(c => c.SendLastAction(request));
            result.VerifySuccess();
            return result;
        }

        public static SuitCaseEditModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, SuitCaseEditModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static CountyCourts GetCourtsForCounty(GetCourtsForCounty.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, CountyCourts>(c => c.GetCourtsForCounty(request));
            result.VerifySuccess();
            return result;
        }

        public static SuitCaseEditModel New(SuitType suitType)
        {
            // make sure we have an active legal assistant
            var legalAssistant = TestObjects.AnyLegalAssistant;
            legalAssistant.Id.ShouldBeGreaterThan(0);

            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, SuitCaseEditModel>(c => c.New(suitType.Key));
            result.VerifySuccess();
            return result;
        }

        public static SuitCaseEditModel Save(SuitCaseEditModel model)
        {
            var request = model.MapToRequest<CreateSuitCaseAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, AngularResponseModel<SuitCaseEditModel>>(c => c.Save(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static SuitCaseEditModel Update(SuitCaseEditModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateSuitCaseAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, AngularResponseModel<SuitCaseEditModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static CasePropertyAccountTaxUpdateAngularModel ShowTaxes(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, CasePropertyAccountTaxUpdateAngularModel>(c => c.ShowTaxes(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateTaxes(SaveUpdatedSuitCaseTaxesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, Alert>(c => c.UpdateTaxes(request));
            result.VerifySuccess();
            return result;
        }

        public static FileUploadAngularModel ShowUploadFiles(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, FileUploadAngularModel>(c => c.ShowUploadFiles(id));
            result.VerifySuccess();
            return result;
        }

        public static FileUploadAngularModel SortUploadedFiles(ShowSuitCaseFilesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, FileUploadAngularModel>(c => c.SortUploadedFiles(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateParties(UpdateSuitCasePartiesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, Alert>(c => c.UpdateParties(request));
            result.VerifySuccess();
            return result;
        }

        public static EntityHistoryModel Activity()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, EntityHistoryModel>(c => c.Activity());
            result.VerifySuccess();
            return result;
        }


        public static Alert RemoveBankruptcyFromCase(RemoveBankruptcyFromCaseAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseController, Alert>(c => c.RemoveBankruptcyFromCase(request));
            result.VerifySuccess();
            return result;
        }

    }
}

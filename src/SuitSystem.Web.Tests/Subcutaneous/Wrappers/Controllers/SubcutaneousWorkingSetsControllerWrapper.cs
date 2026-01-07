using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousWorkingSetsControllerWrapper
    {

        public static Alert ExportSelectedCasesToRavenDb(ExportSuitsToRavenDbByIdAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, Alert>(c => c.ExportSelectedCasesToRavenDb(request));
            result.VerifySuccess();
            return result;
        }

        public static WorkingSetCasesModel AddToWorkingSet(WorkingSetCasesModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<AddCasesToWorkingSetAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, WorkingSetCasesModel>(c => c.AddToWorkingSet(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static WorkingSetCasesModel ShowWorkingSetInfo(ListWorkingSetsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, WorkingSetCasesModel>(c => c.ShowWorkingSetInfo(request));
            result.VerifySuccess();
            return result;
        }

        public static WorkingSetListModel AddNewWorkingSet(AddWorkingSetModel model)
        {
            var request = model.MapToRequest<CreateWorkingSetAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, WorkingSetListModel>(c => c.AddNewWorkingSet(request));
            result.VerifySuccess();
            return result;
        }

        public static WorkingSetSavedResult CreateSaleWorkingSet(CreateSaleWorkingSetAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, WorkingSetSavedResult>(c => c.CreateSaleWorkingSet(request));
            result.VerifySuccess();
            return result;
        }

        public static WorkingSetSavedResult CreateSettingWorkingSet(CreateSettingWorkingSetAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, WorkingSetSavedResult>(c => c.CreateSettingWorkingSet(request));
            result.VerifySuccess();
            return result;
        }

        public static WorkingSetSavedResult CreateNormalWorkingSet(CreateNormalWorkingSetAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, WorkingSetSavedResult>(c => c.CreateNormalWorkingSet(request));
            result.VerifySuccess();
            return result;
        }

        public static WorkingSetListModel List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, WorkingSetListModel>(c => c.List());
            result.VerifySuccess();
            return result;
        }

        public static WorkingSetListModel Sort(DisplayOrderModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<NormalizeWorkingSetDisplayOrderNumbersAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, WorkingSetListModel>(c => c.Sort(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static WorkingSetListModel SetActive(DefaultWorkingSetModel model)
        {
            var request = model.MapToRequest<SetActiveWorkingSet.Request>();
            request.DefaultWorkingSetId = model.DefaultWorkingSetId?.ToString() ?? "";
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, WorkingSetListModel>(c => c.SetActive(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert RemoveMultiple(CheckBoxListFormData model)
        {
            var request = model.MapToRequest<RemoveMultipleFromMyWorkingSetsAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, Alert>(c => c.RemoveMultiple(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Remove(ModelWithIntId model)
        {
            var request = model.MapToRequest<RemoveFromMyWorkingSetsAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, Alert>(c => c.Remove(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert ShareWorkingSetsWithUser(ShareWorkingSetsWithUserAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, Alert>(c => c.ShareWorkingSetsWithUser(request));
            result.VerifySuccess();
            return result;
        }

        public static CourtsForCountyResultModel GetCourtsForCounty(GetCourtsForCountyByIdAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, CourtsForCountyResultModel>(c => c.GetCourtsForCounty(request));
            result.VerifySuccess();
            return result;
        }

        public static CourtsForCountyResultModel GetCourtsForCountyByKey(GetCourtsForCountyByKeyAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, CourtsForCountyResultModel>(c => c.GetCourtsForCountyByKey(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert RemoveCases(CheckBoxListFormData model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<RemoveCasesFromWorkingSetAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, Alert>(c => c.RemoveCases(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static Alert SortCases(DisplayOrderModel model)
        {
            var request = model.MapToRequest<NormalizeCaseDisplayOrderNumbersAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, Alert>(c => c.SortCases(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateTaxes(UpdateWorkingSetTaxesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<WorkingSetsController, Alert>(c => c.UpdateTaxes(request));
            result.VerifySuccess();
            return result;
        }

    }
}

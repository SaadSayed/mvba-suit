using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousTeaReportControllerWrapper
    {

        public static TeaReportModel Disable(DisableTeaSchoolDistrictAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TeaReportController, TeaReportModel>(c => c.Disable(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateSingleTeaSummaryReport(GenerateSingleTeaSummaryReportAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TeaReportController, Alert>(c => c.GenerateSingleTeaSummaryReport(request));
            result.VerifySuccess();
            return result;
        }

        public static TeaDataSchoolDistrictEntryModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TeaReportController, TeaDataSchoolDistrictEntryModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static TeaReportModel Enable(EnableTeaSchoolDistrictAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TeaReportController, TeaReportModel>(c => c.Enable(request));
            result.VerifySuccess();
            return result;
        }

        public static MultiSelectModel LoadSchoolDistrictsForCounties(GetSchoolDistrictsForCountiesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TeaReportController, MultiSelectModel>(c => c.LoadSchoolDistrictsForCounties(request));
            result.VerifySuccess();
            return result;
        }

        public static ListModel<TeaDistrictFiscalYearDataListItem> ListErrors(ListTeaEntriesWithErrorsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TeaReportController, ListModel<TeaDistrictFiscalYearDataListItem>>(c => c.ListErrors(request));
            result.VerifySuccess();
            return result;
        }

        public static TeaReportRequestModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TeaReportController, TeaReportRequestModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateTeaSummaryReport(GenerateTeaSummaryReportAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TeaReportController, Alert>(c => c.GenerateTeaSummaryReport(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateTeaLevyCollectionReport(GenerateTeaLevyCollectionReportAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TeaReportController, Alert>(c => c.GenerateTeaLevyCollectionReport(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateTeaDelinquentCollectionReport(GenerateTeaDelinquentCollectionReportAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TeaReportController, Alert>(c => c.GenerateTeaDelinquentCollectionReport(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateTeaFirstYearCollectionReport(GenerateTeaFirstYearCollectionReportAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TeaReportController, Alert>(c => c.GenerateTeaFirstYearCollectionReport(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Save(SaveTeaSchoolDistrictAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TeaReportController, Alert>(c => c.Save(request));
            result.VerifySuccess();
            return result;
        }

    }
}

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBTotalsControllerWrapper
    {
        public static Alert Generate(TriggerGenerateBTotalsReportAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BTotalsController, Alert>(c => c.Generate(request));
            result.VerifySuccess();
            return result;
        }

        public static MultiSelectModel GetSubjurisdictionsForJurisdiction(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BTotalsController, MultiSelectModel>(c => c.GetSubjurisdictionsForJurisdiction(id));
            result.VerifySuccess();
            return result;
        }

        public static DropDownListModel GetBTotalsReportListForJurisdiction(GetBTotalsReportDataloadsForJurisdictionDropDownListAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BTotalsController, DropDownListModel>(c => c.GetBTotalsReportListForJurisdiction(request));
            result.VerifySuccess();
            return result;
        }

        public static BTotalsModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BTotalsController, BTotalsModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

    }
}

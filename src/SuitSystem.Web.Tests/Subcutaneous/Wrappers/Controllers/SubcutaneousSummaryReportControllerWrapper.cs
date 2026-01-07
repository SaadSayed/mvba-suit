using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousSummaryReportControllerWrapper
    {

        public static Alert GenerateSummaryReport(GenerateSummaryReportAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SummaryReportController, Alert>(c => c.GenerateSummaryReport(request));
            result.VerifySuccess();
            return result;
        }

        public static SummaryReportRequestModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<SummaryReportController, SummaryReportRequestModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

    }
}

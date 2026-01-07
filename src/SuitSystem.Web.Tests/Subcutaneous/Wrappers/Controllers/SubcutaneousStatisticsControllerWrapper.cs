using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousStatisticsControllerWrapper
    {

        public static StatisticResponseModel DisplaySummary(StatisticRequestComponentModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StatisticsController, StatisticResponseModel>(c => c.DisplaySummary(model));
            result.VerifySuccess();
            return result;
        }

        public static StatisticResponseModel DisplayDetails(StatisticRequestComponentModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StatisticsController, StatisticResponseModel>(c => c.DisplayDetails(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateBankruptcySummaryStatistics(StatisticRequestComponentModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StatisticsController, Alert>(c => c.GenerateBankruptcySummaryStatistics(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateBankruptcyStatusStatistics(StatisticRequestComponentModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StatisticsController, Alert>(c => c.GenerateBankruptcyStatusStatistics(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateBankruptcyDocumentStatistics(StatisticRequestComponentModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StatisticsController, Alert>(c => c.GenerateBankruptcyDocumentStatistics(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateSuitSummaryStatistics(StatisticRequestComponentModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StatisticsController, Alert>(c => c.GenerateSuitSummaryStatistics(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateMassMailSummaryStatistics(StatisticRequestComponentModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StatisticsController, Alert>(c => c.GenerateMassMailSummaryStatistics(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateMassMailDetailStatistics(StatisticRequestComponentModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StatisticsController, Alert>(c => c.GenerateMassMailDetailStatistics(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateSuitDetailsStatistics(StatisticRequestModel model)
        {
            var request = model.MapToRequest<StatisticRequestComponentModel>();
            var result = SubcutaneousControllerTools.CallJsonAction<StatisticsController, Alert>(c => c.GenerateSuitDetailsStatistics(request));
            result.VerifySuccess();
            return result;
        }

        public static MultiSelectModel LoadSubjurisdictionsForJurisdiction(GetSubjurisdictionsForJurisdictionAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StatisticsController, MultiSelectModel>(c => c.LoadSubjurisdictionsForJurisdiction(request));
            result.VerifySuccess();
            return result;
        }

        public static StatisticRequestModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<StatisticsController, StatisticRequestModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }
    }
}

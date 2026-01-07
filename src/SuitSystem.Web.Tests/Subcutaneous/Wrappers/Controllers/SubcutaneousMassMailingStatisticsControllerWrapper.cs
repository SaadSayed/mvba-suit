using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousMassMailingStatisticsControllerWrapper
    {

        public static MassMailStatisticResult Fetch(MassMailingStatisticsRequestComponentModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<MassMailingStatisticsController, MassMailStatisticResult>(c => c.Fetch(model));
            result.VerifySuccess();
            return result;
        }

        public static MassMailingStatisticsPageModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<MassMailingStatisticsController, MassMailingStatisticsPageModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

        public static MassMailingStatisticsPageModel GetDataDependentFilters(MassMailingStatisticsRequestComponentModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<MassMailingStatisticsController, MassMailingStatisticsPageModel>(c => c.GetDataDependentFilters(model));
            result.VerifySuccess();
            return result;
        }

    }
}

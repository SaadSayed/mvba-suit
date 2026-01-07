using SuitSystem.Core;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousTrendsControllerWrapper
    {

        public static Alert GenerateCsv(GenerateTrendsCsvReportAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TrendsController, Alert>(c => c.GenerateCsv(request));
            result.VerifySuccess();
            return result;
        }

        public static FileDownloadInfo GenerateWord(GenerateTrendsReportAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TrendsController, FileDownloadInfo>(c => c.GenerateWord(request));
            return result;
        }

        public static TrendsModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TrendsController, TrendsModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

    }
}

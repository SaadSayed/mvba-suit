using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousEFileTexasFilingsControllerWrapper
    {

        public static EFileTexasDocumentFilingPage Search(SearchEFileTexasFilingsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingsController, EFileTexasDocumentFilingPage>(c => c.Search(request));
            result.VerifySuccess();
            return result;
        }

        public static EFileTexasFilterModel Index()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingsController, EFileTexasFilterModel>(c => c.Index());
            result.VerifySuccess();
            return result;
        }

        public static CourtsForCountyByIdModel GetCourtsForCounty(GetCourtsForCountyAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingsController, CourtsForCountyByIdModel>(c => c.GetCourtsForCounty(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateEFilingCsv(EFileTexasFilingRequestModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasFilingsController, Alert>(c => c.GenerateEFilingCsv(model));
            result.VerifySuccess();
            return result;
        }

    }
}

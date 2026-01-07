using JetBrains.Annotations;

using SuitSystem.Core;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    [UsedImplicitly]
    public static class SubcutaneousYearTotalsControllerWrapper
    {

        public static Alert Generate(GenerateYearTotalsReportAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<YearTotalsController, Alert>(c => c.Generate(request));
            result.VerifySuccess();
            return result;
        }

        public static MultiSelectModel GetSubjurisdictionsForJurisdiction(SelectedValueWithId value)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<YearTotalsController, MultiSelectModel>(c => c.GetSubjurisdictionsForJurisdiction(value));
            result.VerifySuccess();
            return result;
        }

        public static DropDownListModel GetDataloadsForJurisdiction(SelectedValueWithId value)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<YearTotalsController, DropDownListModel>(c => c.GetDataloadsForJurisdiction(value));
            result.VerifySuccess();
            return result;
        }

        public static YearTotalsModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<YearTotalsController, YearTotalsModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

    }
}

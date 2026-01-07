using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousDropDownListControllerWrapper
    {

        public static MultiSelectModel GetActiveClientSubjurisdictionsForWorkOrderJurisdictionMultiSelect(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DropDownListController, MultiSelectModel>(c => c.GetActiveClientSubjurisdictionsForWorkOrderJurisdictionMultiSelect(id));
            result.VerifySuccess();
            return result;
        }

    }
}

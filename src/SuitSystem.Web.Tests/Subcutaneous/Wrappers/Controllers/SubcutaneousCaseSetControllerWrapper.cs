using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCaseSetControllerWrapper
    {

        public static CaseSetEditModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseSetController, CaseSetEditModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert Update(CaseSetEditModel model)
        {
            var request = model.MapToRequest<ChangeWorkingSetName.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<CaseSetController, Alert>(c => c.Update(request));
            result.VerifySuccess();
            return result;
        }

        public static WorkingSetUpdateTaxModel ShowTaxes(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseSetController, WorkingSetUpdateTaxModel>(c => c.ShowTaxes(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert Order(OrderCases.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CaseSetController, Alert>(c => c.Order(request));
            result.VerifySuccess();
            return result;
        }

    }
}

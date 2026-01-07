using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousDebtorOtherBusinessNamesControllerWrapper
    {

        public static DebtorOtherBusinessNameAngularModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DebtorOtherBusinessNamesController, DebtorOtherBusinessNameAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert Update(UpdateDebtorOtherBusinessNamesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DebtorOtherBusinessNamesController, Alert>(c => c.Update(request));
            result.VerifySuccess();
            return result;
        }

    }
}

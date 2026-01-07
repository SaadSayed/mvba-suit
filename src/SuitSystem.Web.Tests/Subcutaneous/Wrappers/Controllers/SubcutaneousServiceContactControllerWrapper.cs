using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousServiceContactControllerWrapper
    {

        public static ServiceContactModel PopulateServiceContact(PopulateServiceContactAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ServiceContactController, ServiceContactModel>(c => c.PopulateServiceContact(request));
            result.VerifySuccess();
            return result;
        }

        public static ListModel<ServiceContactModel> ServiceContactSearch(SearchServiceContactsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ServiceContactController, ListModel<ServiceContactModel>>(c => c.ServiceContactSearch(request));
            result.VerifySuccess();
            return result;
        }

    }
}

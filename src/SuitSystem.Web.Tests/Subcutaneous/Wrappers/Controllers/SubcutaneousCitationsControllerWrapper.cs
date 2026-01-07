using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCitationsControllerWrapper
    {

        public static Alert Delete(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CitationsController, Alert>(c => c.Delete(id));
            result.VerifySuccess();
            return result;
        }

        public static CitationModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CitationsController, CitationModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert Update(CreateOrUpdateCitationAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CitationsController, Alert>(c => c.Update(request));
            result.VerifySuccess();
            return result;
        }

    }
}

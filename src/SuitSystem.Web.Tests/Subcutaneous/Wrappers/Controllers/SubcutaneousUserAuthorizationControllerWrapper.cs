using SuitSystem.Core;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousUserAuthorizationControllerWrapper
    {

        public static UserAuthorizationModel Authorize()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UserAuthorizationController, UserAuthorizationModel>(c => c.Authorize());
            result.VerifySuccess();
            return result;
        }

        public static Alert NotAuthorized()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UserAuthorizationController, Alert>(c => c.NotAuthorized());
            result.VerifySuccess();
            return result;
        }

        public static Alert NotFound()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UserAuthorizationController, Alert>(c => c.NotFound());
            result.VerifySuccess();
            return result;
        }

    }
}

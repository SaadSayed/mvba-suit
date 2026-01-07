using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Dataload;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousJurisdictionDataloadCodeMappersControllerWrapper
    {

        public static Alert Save(CreateJurisdictionDataloadMapperCodeAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionDataloadCodeMappersController, Alert>(c => c.Save(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert Update(UpdateJurisdictionDataloadMapperCodeAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionDataloadCodeMappersController, Alert>(c => c.Update(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateTheirCode(UpdateJurisdictionDataloadTheirCodeAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionDataloadCodeMappersController, Alert>(c => c.UpdateTheirCode(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteMultiple(DeleteMultipleJurisdictionDataloadMapperCodeAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionDataloadCodeMappersController, Alert>(c => c.DeleteMultiple(request));
            result.VerifySuccess();
            return result;
        }

    }
}

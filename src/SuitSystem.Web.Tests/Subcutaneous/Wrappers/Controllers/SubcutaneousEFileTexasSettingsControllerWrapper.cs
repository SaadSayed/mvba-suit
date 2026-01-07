using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousEFileTexasSettingsControllerWrapper
    {

        public static EFileTexasSettingsAngularModel Edit()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasSettingsController, EFileTexasSettingsAngularModel>(c => c.Edit());
            result.VerifySuccess();
            return result;
        }

        public static bool HasDefaultSettings()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasSettingsController, bool>(c => c.HasDefaultSettings());
            return result;
        }

        public static Alert Update(UpdateEFileTexasSettingsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFileTexasSettingsController, Alert>(c => c.Update(request));
            result.VerifySuccess();
            return result;
        }

    }
}

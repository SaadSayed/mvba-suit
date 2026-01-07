using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousMassMailDefaultsControllerWrapper
    {

        public static IList<JurisdictionListItemAngularModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<MassMailDefaultsController, ReactResponseListModel<JurisdictionListItemAngularModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

        public static Alert Update(UpdateMassMailDefault.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<MassMailDefaultsController, Alert>(c => c.Update(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateMassMailDefaultCsv()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<MassMailDefaultsController, Alert>(c => c.GenerateMassMailDefaultCsv());
            result.VerifySuccess();
            return result;
        }
    }
}


using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCountiesControllerWrapper
    {

        public static ConfigureCourtsModel ConfigureCourts(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CountiesController, ConfigureCourtsModel>(c => c.ConfigureCourts(id));
            result.VerifySuccess();
            return result;
        }

        public static CountyJurisdictionModel ListJurisdictions(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CountiesController, CountyJurisdictionModel>(c => c.ListJurisdictions(id));
            result.VerifySuccess();
            return result;
        }

        public static CountyModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CountiesController, CountyModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static EFilingConfigurationModel EditEFilingConfig(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CountiesController, EFilingConfigurationModel>(c => c.EditEFilingConfig(id));
            result.VerifySuccess();
            return result;
        }

        public static ListModel<CountyListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CountiesController, ListModel<CountyListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result;
        }

        public static Alert Update(UpdateCountyAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CountiesController, Alert>(c => c.Update(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert RefreshCodesForCounty(RefreshEfileTexasCodesForCountyAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CountiesController, Alert>(c => c.RefreshCodesForCounty(request));
            result.VerifySuccess();
            return result;
        }

        public static IList<string> GetCounties()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CountiesController, IList<string>>(c => c.GetCounties());
            return result;
        }

    }
}

using System.Collections.Generic;

using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousJurisdictionDefaultsControllerWrapper
    {
        public static IList<JurisdictionDefaultListItem> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionDefaultsController, ReactResponseListModel<JurisdictionDefaultListItem>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

        public static JurisdictionDefaultModel Get(int intId, string expectedMessage=null, bool expectSuccess=true, int expectedStatusCode = 200)
        {
            var id = intId.ToString();
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionDefaultsController, ReactResponseModel<JurisdictionDefaultModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);            
            return result.Item;
        }

        public static JurisdictionDefaultModel Update(JurisdictionDefaultModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateJurisdictionDefault.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionDefaultsController, ReactResponseModel<JurisdictionDefaultModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }
    }
}
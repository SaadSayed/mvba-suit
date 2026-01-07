using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousJurisdictionLetterDefaultsControllerWrapper
    {
        public static IList<JurisdictionLetterDefaultListItem> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionLetterDefaultsController, ReactResponseListModel<JurisdictionLetterDefaultListItem>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

        public static IList<JurisdictionLetterDefaultListItem> GetForJurisdiction(string jurisdictionKey)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionLetterDefaultsController, ReactResponseListModel<JurisdictionLetterDefaultListItem>>(c => c.GetForJurisdiction(jurisdictionKey));
            result.VerifySuccess();
            return result.Items;
        }
        
        public static JurisdictionLetterDefaultModel Create(CreateJurisdictionLetterDefault.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionLetterDefaultsController, ReactResponseModel<JurisdictionLetterDefaultModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static Alert Delete(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionLetterDefaultsController, Alert>(c => c.Delete(id));
            result.VerifySuccess();
            return result;
        }

        public static JurisdictionLetterDefaultModel Get(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionLetterDefaultsController, ReactResponseModel<JurisdictionLetterDefaultModel>>(c => c.Get(id));
            result.VerifySuccess();
            return result.Item;
        }

        public static JurisdictionLetterDefaultModel Update(JurisdictionLetterDefaultModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateJurisdictionLetterDefault.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<JurisdictionLetterDefaultsController, ReactResponseModel<JurisdictionLetterDefaultModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }
    }
}
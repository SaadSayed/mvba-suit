using System.Collections.Generic;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousAttorneysReactControllerWrapper
    {

        public static AttorneyReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AttorneysReactController, ReactResponseModel<AttorneyReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }


        public static List<AttorneyListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AttorneysReactController, ListModel<AttorneyListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

    }
}

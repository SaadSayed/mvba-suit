using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousHoldsControllerWrapper
    {
        public static HoldModel Create(HoldModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<CreateHold.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<HoldsController, ReactResponseModel<HoldModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static HoldModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<HoldsController, ReactResponseModel<HoldModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static HoldModel Update(HoldModel model, string expectedMessage =null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateHold.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<HoldsController, ReactResponseModel<HoldModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static IList<HoldListItem> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<HoldsController, ReactResponseListModel<HoldListItem>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

        public static Alert NormalizePriorities(string[] idsInDesiredOrder)
        {
            var request = new NormalizeHoldPriorities.Request
            {
                SortOrder = idsInDesiredOrder
            };
            var result = SubcutaneousControllerTools.CallJsonAction<HoldsController, Alert>(c => c.NormalizePriorities(request));
            result.VerifySuccess();
            return result;
        }
    }
}

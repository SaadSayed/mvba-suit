using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBankruptcyCourtsControllerWrapper
    {
        public static BankruptcyCourtModel Create(BankruptcyCourtModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<CreateBankruptcyCourt.Request>();
            request.StateKey = model.State.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCourtsController, ReactResponseModel<BankruptcyCourtModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static BankruptcyCourtModel Get(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCourtsController, ReactResponseModel<BankruptcyCourtModel>>(c => c.Get(id));
            result.VerifySuccess();
            return result.Item;
        }

        public static BankruptcyCourtModel Update(BankruptcyCourtModel model, string expectedMessage = null, bool expectSuccess = true)
        {
            var request = model.MapToRequest<UpdateBankruptcyCourt.Request>();
            request.StateKey = model.State.Key;
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCourtsController, ReactResponseModel<BankruptcyCourtModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static Alert Delete(IList<string> itemIds)
        {
            var request = new DeleteMultipleBankruptcyCourtsById.Request
            {
                ItemIds = itemIds
            };
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCourtsController, Alert>(c => c.Delete(request));
            result.VerifySuccess();
            return result;
        }

        public static IList<BankruptcyCourtListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyCourtsController, ReactResponseListModel<BankruptcyCourtListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

    }
}

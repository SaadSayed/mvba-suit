using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCommonBankruptcyTrusteesControllerWrapper
	{
		public static CommonBankruptcyTrusteeModel Create(CommonBankruptcyTrusteeModel model, string expectedMessage = null, bool expectSuccess = true)
		{
			var request = model.MapToRequest<CreateCommonBankruptcyTrustee.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<CommonBankruptcyTrusteesController, ReactResponseModel<CommonBankruptcyTrusteeModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            if (!(result.Item is null))
            {
                result.Item.Email = result.Item.Email.EmptyToNull();
            }
            return result.Item;
		}

		public static CommonBankruptcyTrusteeModel Get(string id)
		{
            var result = SubcutaneousControllerTools.CallJsonAction<CommonBankruptcyTrusteesController, ReactResponseModel<CommonBankruptcyTrusteeModel>>(c => c.Get(id));
            result.VerifySuccess();
            return result.Item;
		}

		public static CommonBankruptcyTrusteeModel Update(CommonBankruptcyTrusteeModel model, string expectedMessage = null, bool expectSuccess = true)
		{
			var request = model.MapToRequest<UpdateCommonBankruptcyTrustee.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<CommonBankruptcyTrusteesController, ReactResponseModel<CommonBankruptcyTrusteeModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
		}

        public static Alert Delete(IList<string> itemIds)
        {
            var request = new DeleteMultipleCommonBankruptcyTrusteesById.Request
            {
                ItemIds = itemIds
            };
            var result = SubcutaneousControllerTools.CallJsonAction<CommonBankruptcyTrusteesController, Alert>(c => c.Delete(request));
            result.VerifySuccess();
            return result;
        }
        
        public static IList<CommonBankruptcyTrusteeListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonBankruptcyTrusteesController, ReactResponseListModel<CommonBankruptcyTrusteeListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

    }
}

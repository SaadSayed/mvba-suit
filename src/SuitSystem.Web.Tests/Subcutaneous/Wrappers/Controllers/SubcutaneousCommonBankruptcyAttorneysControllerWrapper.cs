using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
	public static class SubcutaneousCommonBankruptcyAttorneysControllerWrapper
	{
        public static CommonBankruptcyAttorneyModel Create(CommonBankruptcyAttorneyModel model, string expectedMessage = null, bool expectSuccess = true)
		{
			var request = model.MapToRequest<CreateCommonBankruptcyAttorney.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<CommonBankruptcyAttorneysController, ReactResponseModel<CommonBankruptcyAttorneyModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            if (!(result.Item is null))
            {
                result.Item.Email = result.Item.Email.EmptyToNull();
            }
            return result.Item;
		}

        public static CommonBankruptcyAttorneyModel Get(string id)
		{
            var result = SubcutaneousControllerTools.CallJsonAction<CommonBankruptcyAttorneysController, ReactResponseModel<CommonBankruptcyAttorneyModel>>(c => c.Get(id));
            result.VerifySuccess();
            return result.Item;
		}

		public static CommonBankruptcyAttorneyModel Update(CommonBankruptcyAttorneyModel model, string expectedMessage = null, bool expectSuccess = true)
		{
			var request = model.MapToRequest<UpdateCommonBankruptcyAttorney.Request>();

            request.Id = model.Id;
            var result = SubcutaneousControllerTools.CallJsonAction<CommonBankruptcyAttorneysController, ReactResponseModel<CommonBankruptcyAttorneyModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }

        public static Alert Delete(IList<string> itemIds)
        {
            var request = new DeleteMultipleCommonBankruptcyAttorneysById.Request
            {
                ItemIds = itemIds
            };
            var result = SubcutaneousControllerTools.CallJsonAction<CommonBankruptcyAttorneysController, Alert>(c => c.Delete(request));
            result.VerifySuccess();
            return result;
        }

        public static IList<CommonBankruptcyAttorneyListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CommonBankruptcyAttorneysController, ReactResponseListModel<CommonBankruptcyAttorneyListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

    }
}

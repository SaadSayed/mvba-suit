using System.Collections.Generic;

using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
	public static class SubcutaneousBankruptcyPacerNameCorrectionsControllerWrapper
	{
		public static BankruptcyPacerNameCorrectionModel Create(BankruptcyPacerNameCorrectionModel model, string expectedMessage = null, bool expectSuccess = true)
		{
			var request = model.MapToRequest<CreateBankruptcyPacerNameCorrection.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPacerNameCorrectionsController, ReactResponseModel<BankruptcyPacerNameCorrectionModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
		}

        public static BankruptcyPacerNameCorrectionModel Get(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPacerNameCorrectionsController, ReactResponseModel<BankruptcyPacerNameCorrectionModel>>(c => c.Get(id));
            result.VerifySuccess();
            return result.Item;
		}

		public static BankruptcyPacerNameCorrectionModel Update(BankruptcyPacerNameCorrectionModel model, string expectedMessage = null, bool expectSuccess = true)
		{
			var request = model.MapToRequest<UpdateBankruptcyPacerNameCorrection.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPacerNameCorrectionsController, ReactResponseModel<BankruptcyPacerNameCorrectionModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
		}

        public static Alert Delete(IList<string> ids)
        {
            var request = new DeleteMultipleBankruptcyPacerNameCorrectionsById.Request
            {
                ItemIds = ids
            };

            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPacerNameCorrectionsController, Alert>(c => c.Delete(request));
            result.VerifySuccess();
            return result;
        }

        public static IList<BankruptcyPacerNameCorrectionListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BankruptcyPacerNameCorrectionsController, ReactResponseListModel<BankruptcyPacerNameCorrectionListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

    }
}

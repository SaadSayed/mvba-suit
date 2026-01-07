using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
	public static class SubcutaneousPenaltyAndInterestRatesControllerWrapper
	{
		public static PenaltyAndInterestRateAngularModel New()
		{
            var result = SubcutaneousControllerTools.CallJsonAction<PenaltyAndInterestRatesController, PenaltyAndInterestRateAngularModel>(c => c.New());
            result.VerifySuccess();
            return result;
		}

        public static PenaltyAndInterestRateAngularModel Save(PenaltyAndInterestRateAngularModel model, string expectedMessage = null, bool expectSuccess = true)
		{
			var request = model.MapToRequest<CreatePenaltyAndInterestRateAngular.Request>();
			request.InterestCalcTypeKey = model.InterestCalcType?.SelectedValue?.Key ?? "";
            var result = SubcutaneousControllerTools.CallJsonAction<PenaltyAndInterestRatesController, AngularResponseModel<PenaltyAndInterestRateAngularModel>>(c => c.Save(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
		}

        public static PenaltyAndInterestRateAngularModel Edit(string id)
		{
            var result = SubcutaneousControllerTools.CallJsonAction<PenaltyAndInterestRatesController, PenaltyAndInterestRateAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
		}

		public static PenaltyAndInterestRateAngularModel Update(PenaltyAndInterestRateAngularModel model, string expectedMessage = null, bool expectSuccess = true)
		{
			var request = model.MapToRequest<UpdatePenaltyAndInterestRateAngular.Request>();
			request.InterestCalcTypeKey = model.InterestCalcType?.SelectedValue?.Key ?? "";
            var result = SubcutaneousControllerTools.CallJsonAction<PenaltyAndInterestRatesController, AngularResponseModel<PenaltyAndInterestRateAngularModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
        }
        public static ListModel<PenaltyAndInterestRateListItemModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<PenaltyAndInterestRatesController, ListModel<PenaltyAndInterestRateListItemModel>>(c => c.List());
            result.VerifySuccess();
            return result;
        }

    }
}

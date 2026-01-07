using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousTractCoPlaintiffControllerWrapper
    {

        public static AddAmountModel AddAmounts(AddSuitCaseTractCoPlaintiffAmountsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractCoPlaintiffController, AddAmountModel>(c => c.AddAmounts(request));
            result.VerifySuccess();
            return result;
        }

        public static TractCoPlaintiffModel2 Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractCoPlaintiffController, TractCoPlaintiffModel2>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static TractCoPlaintiffModel2 New(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractCoPlaintiffController, TractCoPlaintiffModel2>(c => c.New(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert Delete(DeleteSuitCaseTractCoPlaintiffIdAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractCoPlaintiffController, Alert>(c => c.Delete(request));
            result.VerifySuccess();
            return result;
        }

        public static TractCoPlaintiffModel2 Save(TractCoPlaintiffModel2 model)
        {
            var request = model.MapToRequest<CreateSuitCaseTractCoPlaintiffAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractCoPlaintiffController, AngularResponseModel<TractCoPlaintiffModel2>>(c => c.Save(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static Alert DeleteAmount(TractCoPlaintiffAmountRequestModel model)
        {
            var request = model.MapToRequest<DeleteSuitCaseTractCoPlaintiffAmountByIdAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractCoPlaintiffController, Alert>(c => c.DeleteAmount(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteAll(DeleteAllSuitCaseTractCoPlaintiffAmountsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<TractCoPlaintiffController, Alert>(c => c.DeleteAll(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteForYear(TractCoPlaintiffAmountRequestModel model)
        {
            var request = model.MapToRequest<DeleteSuitCaseTractCoPlaintiffAmountForYearAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractCoPlaintiffController, Alert>(c => c.DeleteForYear(request));
            result.VerifySuccess();
            return result;
        }

        public static TractCoPlaintiffModel2 Update(TractCoPlaintiffModel2 model)
        {
            var request = model.MapToRequest<UpdateSuitCaseTractCoPlaintiffAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractCoPlaintiffController, AngularResponseModel<TractCoPlaintiffModel2>>(c => c.Update(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static TractCoPlaintiffModel2 UpdateAmounts(TractCoPlaintiffModel2 model)
        {
            var request = model.MapToRequest<UpdateSuitCaseTractCoPlaintiffAmountsAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<TractCoPlaintiffController, TractCoPlaintiffModel2>(c => c.UpdateAmounts(request));
            result.VerifySuccess();
            return result;
        }

    }
}

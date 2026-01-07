using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousCoPlaintiffAmountTypesControllerWrapper
    {
        public static CoPlaintiffAmountTypeModel AddAmountType(CoPlaintiffAmountTypeModel model)
        {
            var request = model.MapToRequest<AddCoPlaintiffAmountType.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffAmountTypesController, ReactResponseModel<CoPlaintiffAmountTypeModel>>(c => c.AddAmountType(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static CoPlaintiffAmountTypeModel UpdateAmountType(CoPlaintiffAmountTypeModel model)
        {
            var request = model.MapToRequest<UpdateCoPlaintiffAmountType.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffAmountTypesController, ReactResponseModel<CoPlaintiffAmountTypeModel>>(c => c.UpdateAmountType(request));
            result.VerifySuccess();
            return result.Item;
        }

        public static string UpdateAmountTypeFee(UpdateCoPlaintiffAmountTypeFee.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffAmountTypesController, SavedModelWithStringId>(c => c.UpdateAmountTypeFee(request));
            result.VerifySuccess();
            return result.Id;
        }

        public static string UpdateAmountTypeStatus(UpdateCoPlaintiffAmountTypeStatus.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<CoPlaintiffAmountTypesController, SavedModelWithStringId>(c => c.UpdateAmountTypeStatus(request));
            result.VerifySuccess();
            return result.Id;
        }
    }
}
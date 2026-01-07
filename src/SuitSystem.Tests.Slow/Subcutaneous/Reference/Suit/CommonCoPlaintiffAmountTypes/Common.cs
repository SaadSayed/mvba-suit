using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CommonCoPlaintiffAmountTypes
{
    public static class Common
    {
        public static void FillRequiredFields(CoPlaintiffAmountTypeModel model)
        {
            var coPlaintiff = TestObjects.AnyCommonCoPlaintiff;
            model.CoPlaintiffId = coPlaintiff.Id.ToString();
            model.Description = "Rent";
            model.Fee = 0m.ToString();
        }
    }
}
using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Tests.Slow.Subcutaneous.AddressReact
{
    public static class Common
    {
        public static void SetRequiredFields(GetAccumailedAddressForReact.Request input)
        {
            input.Street = "700 jeffrey way";
            input.ZipCode = "78665";
        }
    }
}
using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc;

namespace SuitSystem.Core.Web.Extensions
{
    public static class AddressModelExtensions
    {
        public static string FormatUsingCommaSeparator([NotNull] this ReactUsAddressModel address, bool stateCodeInsteadOfStateName = false)
        {
            return FormatUsingSeparator(address, ", ", stateCodeInsteadOfStateName);
        }

        public static string FormatUsingCommaSeparator([NotNull] this RequestUsAddressModel address, bool stateCodeInsteadOfStateName = false)
        {
            return FormatUsingSeparator(address, ", ", stateCodeInsteadOfStateName);
        }

        public static string FormatUsingSeparator([CanBeNull] this ReactUsAddressModel address, [NotNull] string separator, bool stateCodeInsteadOfStateName = false)
        {
            if (address is null)
            {
                return "";
            }
            return TemplateAddressUtility.ToInlineAddress(address.CareOf, address.Street, address.City, ConvertToContactDetailState.Convert(State.GetFor(address.State.Key)), null, false, "", address.ZipCode, address.ZipPlus, "", "", separator, stateCodeInsteadOfStateName);
        }

        public static string FormatUsingSeparator([CanBeNull] this RequestUsAddressModel address, [NotNull] string separator, bool stateCodeInsteadOfStateName = false)
        {
            if (address is null)
            {
                return "";
            }
            return TemplateAddressUtility.ToInlineAddress(address.CareOf, address.Street, address.City, ConvertToContactDetailState.Convert(address.StateKey  is null ? null : State.GetFor(address.StateKey)), null, false, "", address.ZipCode, address.ZipPlus, "", "", separator, stateCodeInsteadOfStateName);
        }
    }
}

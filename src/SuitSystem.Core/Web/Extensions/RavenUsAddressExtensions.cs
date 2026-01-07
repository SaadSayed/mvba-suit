using JetBrains.Annotations;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Xpertdoc;

namespace SuitSystem.Core.Web.Extensions
{
    public static class RavenUsAddressExtensions
    {
        public static string FormatUsingSeparator([NotNull] this RavenUsAddress address, [NotNull] string separator, bool stateCodeInsteadOfStateName = false)
        {
            return TemplateAddressUtility.ToInlineAddress(address.CareOf, address.Street, address.City, ConvertToContactDetailState.Convert(address.State), null, false, "", address.ZipCode, address.ZipPlus, "", "", separator, stateCodeInsteadOfStateName);
        }

        [ContractAnnotation("=> true, address:notnull; => false, address:null")]
        public static bool CanPrintLabel([CanBeNull] this RavenUsAddress address)
        {
            if (address is null)
            {
                return false;
            }

            return address.CanPrintLabel();
        }
    }
}
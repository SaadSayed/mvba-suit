using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class RequestGlobalAddressModel : RequestUsAddressModel
    {
        [TsNull, CanBeNull]
        public string PostalCode { get; set; }
        [TsNull, CanBeNull]
        public string CountryKey { get; set; }
        [TsNull, CanBeNull]
        public string CountryName { get; set; }
    }
}
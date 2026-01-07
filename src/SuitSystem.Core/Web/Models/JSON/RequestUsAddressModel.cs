using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class RequestUsAddressModel
    {
        [TsNull, CanBeNull]
        public string CareOf { get; set; }
        [TsNull, CanBeNull]
        public string City { get; set; }
        [TsNull, CanBeNull]
        public string StateKey { get; set; }
        [TsNull, CanBeNull]
        public string Street { get; set; }
        [TsNull, CanBeNull]
        public string ZipCode { get; set; }
        [TsNull, CanBeNull]
        public string ZipPlus { get; set; }
    }
}
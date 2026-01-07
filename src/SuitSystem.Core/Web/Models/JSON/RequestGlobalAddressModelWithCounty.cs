using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class RequestGlobalAddressModelWithCounty : RequestGlobalAddressModel
    {
        [TsNull, CanBeNull]
        public string CountyName { get; set; }
    }
}
using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class ReactGlobalAddressModelWithCounty : ReactGlobalAddressModel
    {
        public string CountyName { get; set; }
    }
}
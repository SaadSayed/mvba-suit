using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class ReactAccumailAddressResponseModel : ReactUsAddressModel
    {
        public string CountyName { get; set; }
    }
}
using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class MassMailPropertyAccountModel
    {
        public string AccountNumber { get; set; }
        public string GeoNumber { get; set; }
        public string AssessedName { get; set; }
    }
}
using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [ExportTsInterface]
    public class BankruptcyCourtListItemModel
    {
        public string Id { get; set; }
        public string State { get; set; }
        public string District { get; set; }
        public string Division { get; set; }
        public string City { get; set; }
    }
}
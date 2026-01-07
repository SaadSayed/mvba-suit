namespace SuitSystem.Core.Web.Models.JSON
{
    [TypeGen.Core.TypeAnnotations.ExportTsInterface]
    public class CoPlaintiffAmountTypeModel
    {
        public string Id { get; set; }
        public string Description { get; set; }
        public string CoPlaintiffId { get; set; }
        public bool Inactive { get; set; }
        public string Fee { get; set; }
    }
}
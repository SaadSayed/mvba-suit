namespace SuitSystem.Core.Web.Models.JSON
{
    [TypeGen.Core.TypeAnnotations.ExportTsInterface]
    public class ReactOfficeAddress
    {
        public string OfficeType { get; set; }
        public ReactUsAddressModel Address { get; set; }
    }
}
namespace SuitSystem.Core.Web.Models.JSON
{

    [TypeGen.Core.TypeAnnotations.ExportTsInterface]
    public class HoldModel
    {
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string HoldCode { get; set; } = "";
        public int Priority { get; set; }
        public bool ReportingOnly { get; set; }
        public bool IsDataload { get; set; }
        public string Id { get; set; }
    }
}
namespace SuitSystem.Core.Web.Models.JSON
{
    [TypeGen.Core.TypeAnnotations.ExportTsInterface]
    public class SelectableListItem
    {
        public string Id { get; set; }
        public string Key { get; set; }
        public bool Selected { get; set; }
    }
}
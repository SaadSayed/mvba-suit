namespace SuitSystem.Core.Web.Models.JSON
{

    [TypeGen.Core.TypeAnnotations.ExportTsInterface]
    public class MailoutLetterTemplateListItem
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int DisplayOrderNumber { get; set; }
        public bool IsActive { get; set; }
    }
}
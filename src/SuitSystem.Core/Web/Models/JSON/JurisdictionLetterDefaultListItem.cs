namespace SuitSystem.Core.Web.Models.JSON
{
    [TypeGen.Core.TypeAnnotations.ExportTsInterface]
    public class JurisdictionLetterDefaultListItem
    {
        public string Id { get; set; }
        public string JurisdictionDefaultId { get; set; }
        public string LetterTemplateId { get; set; }
        public string LetterTemplateName { get; set; }
    }
}
namespace SuitSystem.Core.Web.Models.JSON
{

    public class LegalDocumentListItemModel : SelectableListItem
    {
        public string CaseTypes { get; set; }
        public string FileName { get; set; }
        public string FilingType { get; set; }
        public string Name { get; set; }
    }
}
namespace SuitSystem.Core.Web.Models.JSON
{

    public class DefendantListItemModel : SelectableListItem
    {
        public string Name { get; set; }
        public int CaseId { get; set; }
        public int DisplayOrderNumber { get; set; }
    }
}
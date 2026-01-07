namespace SuitSystem.Core.Web.Models.JSON
{
    public class SubjurisdictionListItemModel : SelectableListItem
    {
        public string ContractSortName { get; set; }
        public int DisplayOrderNumber { get; set; }
        public string SubjurisdictionCode { get; set; }
        public bool Active { get; set; }
        public int SubjurisdictionId { get; set; }
        public string JurisdictionKey { get; set; }
    }
}
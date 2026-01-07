namespace SuitSystem.Core.Web.Models.JSON
{

    public class TractListItemAngularModel : SelectableListItem
    {
        public int TractNumber { get; set; }
        public bool IsInSale { get; set; }
        public string LegalDescription { get; set; }
        public string AccountNumber { get; set; }
        public string Jurisdiction { get; set; }
        public int TractId { get; set; }
        public int CaseId { get; set; }
    }
}
namespace SuitSystem.Core.Web.Models.JSON
{

    public class LawOfficerListItemModel : SelectableListItem
    {
        public string Address { get; set; }
        public string Comment { get; set; }
        public string ContactName { get; set; }
        public string CountyLawOfficerInfo { get; set; }
        public string DeputyName { get; set; }
        public string Fax { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public bool IsServiceOfficer { get; set; }
    }
}
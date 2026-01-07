namespace SuitSystem.Core.Web.Models.JSON
{

    public class ListFormBankItemModel : SelectableListItem
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Attorney { get; set; }
        public bool Inactive { get; set; }
        public string LastUpdated { get; set; }
        public bool HasFile { get; set; }
        public string Url { get; set; }
        public string EntityType { get; set; }
        public string FileName { get; set; }
    }
}
namespace SuitSystem.Core.Web.Models.JSON
{

    public class ReferenceFirmAttorneyListItemModel : SelectableListItem
    {
        public string Name { get; set; }
        public string BarNumber { get; set; }
        public string EmailAddress { get; set; }
        public string FirmLocation { get; set; }
    }
}
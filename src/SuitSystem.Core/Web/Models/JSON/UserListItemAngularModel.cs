namespace SuitSystem.Core.Web.Models.JSON
{

    public class UserListItemAngularModel : SelectableListItem
    {
        public string Name { get; set; }
        public string PreferredName { get; set; }
        public string MiddleName { get; set; }
    }
}
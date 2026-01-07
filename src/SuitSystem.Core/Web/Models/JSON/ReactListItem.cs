namespace SuitSystem.Core.Web.Models.JSON
{
    public class ReactListItem
    {
        public string Id { get; set; }
        public string Label { get; set; }
        public bool IsSelected { get; set; }
        public ReactListItem(string id, string label, bool selected=false)
        {
            Id = id;
            Label = label;
            IsSelected = selected;
        }

        public ReactListItem()
        {
            // default constructor for json mapping
        }
    }
}
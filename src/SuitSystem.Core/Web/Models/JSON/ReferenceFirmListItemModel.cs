using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class ReferenceFirmListItemModel : SelectableListItem
    {
        public string Name { get; set; }
        public List<ReferenceFirmLocationListItemModel> Locations { get; set; } = new List<ReferenceFirmLocationListItemModel>();
        public string ControlNumber { get; set; }
    }
}
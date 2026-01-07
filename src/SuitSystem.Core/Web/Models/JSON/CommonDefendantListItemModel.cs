using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class CommonDefendantListItemModel : SelectableListItem
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Alias { get; set; }
        public string Information { get; set; }
        public string ServiceParty { get; set; }
        public string ServiceAddress { get; set; }
        public string MailingAddress { get; set; }
        public string Phone { get; set; }
        public string SpecialInstructions { get; set; }
        public IList<EntityFileModel> Files { get; set; } = new List<EntityFileModel>();
        public bool HasFiles { get; set; }
    }
}
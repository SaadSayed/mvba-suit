using System;
using System.Linq;

namespace SuitSystem.Core.Web.Models.JSON
{
    [TypeGen.Core.TypeAnnotations.ExportTsInterface]
    public class BatchListItemModel : SelectableListItem
    {
        public BatchListItemModel()
        {
        }

        public BatchListItemModel(string id, string name, bool isDefault = false)
        {
            Id = id.Split('/').Last();
            Name = name;
            IsDefault = isDefault;
        }

        public string Name { get; set; }
        public bool IsDefault { get; set; }
        public DateTime? DateCreated { get; set; }
        public string CreatedBy { get; set; }
        public string Owner { get; set; }
        public string CreatedByLoginName { get; set; }
        public string OwnerLoginName { get; set; }
    }
}
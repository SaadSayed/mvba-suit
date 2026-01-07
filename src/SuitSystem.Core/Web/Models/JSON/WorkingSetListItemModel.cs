using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [TypeGen.Core.TypeAnnotations.ExportTsInterface]
    public class WorkingSetListItemModel
    {
        public WorkingSetListItemModel()
        {
        }

        public WorkingSetListItemModel(int id, string displayName, string name, bool current)
        {
            Id = id;
            DisplayName = displayName;
            Name = name;
            Current = current;
        }

        public bool Current { get; set; }
        public string DisplayName { get; set; }
        public string Name { get; set; }
        public int Id { get; set; }
        public string WorkingSetType { get; set; }
        public int ReferenceId { get; set; }
        public bool IsCaseInWorkingSet { get; set; }
        public DateTime? DateCreated { get; set; }
    }
}
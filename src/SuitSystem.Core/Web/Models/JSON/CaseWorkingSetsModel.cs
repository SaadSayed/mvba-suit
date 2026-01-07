using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CaseWorkingSetsModel
    {
        public bool HasAnyWorkingSets { get; set; }
        public bool HasOtherWorkingSets { get; set; }
        public List<WorkingSetListItemModel> Items { get; set; } = new List<WorkingSetListItemModel>();
        public WorkingSetListItemModel Default { get; set; }
    }
}
using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class PropertyAccountHoldListModel
    {
        public List<PropertyAccountHoldModel> AssignedHolds { get; set; } = new List<PropertyAccountHoldModel>();
        public List<PropertyAccountHoldModel> UnAssignedHolds { get; set; } = new List<PropertyAccountHoldModel>();
        public string Names { get; set; }
    }
}
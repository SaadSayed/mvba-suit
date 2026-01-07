using System;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EFileTexasFilterModel : IHaveAlert
    {
        public DropDownListModel FilingCounty { get; set; } = new DropDownListModel();
        public DropDownListModel FilingCourt { get; set; } = new DropDownListModel();
        public DropDownListModel Submitter { get; set; } = new DropDownListModel();
        public DropDownListModel Status { get; set; } = new DropDownListModel();
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool CanSeeOthersEFilingsInTheMasterList { get; set; }
        public int MaxItems { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}
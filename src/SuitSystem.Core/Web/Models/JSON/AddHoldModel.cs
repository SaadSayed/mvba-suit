using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class AddHoldModel
    {
        public SemanticDropDownListModel HoldType { get; set; } = new SemanticDropDownListModel();
        public SemanticDropDownListModel RemoveHoldType { get; set; } = new SemanticDropDownListModel();
        public DateTime? HoldDate { get; set; }
        public bool ApplyToAllAccountsForThisOwner { get; set; }
        public EnterprisePropertyRequestModel Request { get; set; } = new EnterprisePropertyRequestModel();
    }
}
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CourtsForState : IHaveAlert
    {
        public KeyValue SelectedState { get; set; }
        public KeyValue SelectedCourtDistrict { get; set; }
        public SemanticDropDownListModel CourtDistrict { get; set; } = new SemanticDropDownListModel();
        public DropDownListModel CourtDivision { get; set; } = new DropDownListModel();
        public int BankruptcyCaseId { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DivisionsForCourt : IHaveAlert
    {
        public DropDownListModel CourtDivision { get; set; } = new DropDownListModel();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}
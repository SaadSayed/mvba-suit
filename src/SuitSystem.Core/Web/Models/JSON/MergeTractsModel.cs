using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class MergeSuitTractsModel : IHaveAlert
    {
        public List<int> ItemIds { get; set; } = new List<int>();
        public string Id { get; set; }
        public DropDownListModel<string> LegalDescription { get; set; } = new DropDownListModel<string>();
        public DropDownListModel<string> DeedReference { get; set; } = new DropDownListModel<string>();
        public DropDownListModel<decimal> MarketValue { get; set; } = new DropDownListModel<decimal>();
        public Alert Alert { get; set; } = Alert.Success("");
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class MergeTractsModel : IHaveAlert
    {
        public List<int> ItemIds { get; set; } = new List<int>();
        public int Id { get; set; }
        public SemanticDropDownListModel LegalDescription { get; set; } = new SemanticDropDownListModel();
        public SemanticDropDownListModel DeedReference { get; set; } = new SemanticDropDownListModel();
        public SemanticDropDownListModel MarketValue { get; set; } = new SemanticDropDownListModel();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}
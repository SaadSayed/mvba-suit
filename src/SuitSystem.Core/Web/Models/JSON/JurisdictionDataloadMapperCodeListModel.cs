using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class JurisdictionDataloadMapperCodeListModel : IHaveAlert
    {
        public DropDownListModel MappingCode { get; set; } = new DropDownListModel();
        public List<JurisdictionDataloadMapperCodeListItemModel> Items { get; set; } = new List<JurisdictionDataloadMapperCodeListItemModel>();
        public List<JurisdictionDataloadMapperCodeEditItemModel> EditItems { get; set; } = new List<JurisdictionDataloadMapperCodeEditItemModel>();
        public JurisdictionDataloadMapperCodeNewItemModel NewItem { get; set; } = new JurisdictionDataloadMapperCodeNewItemModel();
        public string Jurisdiction { get; set; }
        public string ClientSoftwareType { get; set; }
        public int JurisdictionId { get; set; }
        public string Id { get; set; }
        public DropDownListModel OurCodeOptions { get; set; }
        public SemanticDropDownListModel StringMatchType { get; set; }
        public bool HasOurCodeOptions { get; set; }
        public bool HasStringMatchType { get; set; }
        public DropDownListModel OurOtherCodeOptions { get; set; }
        public string JurisdictionKey { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}
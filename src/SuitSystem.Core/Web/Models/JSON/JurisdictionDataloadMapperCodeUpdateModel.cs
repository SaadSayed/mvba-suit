using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class JurisdictionDataloadMapperCodeUpdateModel : IHaveAlert
    {
        public List<JurisdictionDataloadMapperCodeEditItemModel> Items { get; set; } = new List<JurisdictionDataloadMapperCodeEditItemModel>();
        public string MappingCodeType { get; set; }
        public string Id { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class JurisdictionDataloadMapperCodeListItemModel
    {
        public string Comment { get; set; }
        public KeyValue OurCode { get; set; }
        public string TheirCode { get; set; }
        public string LastUsed { get; set; }
        public string StringMatchType { get; set; }
        public string Id { get; set; }
        public string Ignored { get; set; }
        public KeyValue OurOtherCode { get; set; }
        public string OriginalTheirCode { get; set; }
    }
}
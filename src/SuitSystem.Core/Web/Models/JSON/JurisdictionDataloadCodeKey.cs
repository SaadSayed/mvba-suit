using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class JurisdictionDataloadCodeKey
    {
        public string JurisdictionKey { get; set; }
        public string OurCode { get; set; }
        public string TheirCode { get; set; }
        public bool Ignore { get; set; }
        public MappingCodeType MappingCodeType { get; set; }
    }
}
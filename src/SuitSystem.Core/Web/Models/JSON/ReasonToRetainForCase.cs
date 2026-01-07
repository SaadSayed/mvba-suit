using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class ReasonToRetainForCase
    {
        public int CaseId { get; set; }
        public string CaseDetails { get; set; }
        public KeyValue RetainReason { get; set; } = new KeyValue();
    }
}
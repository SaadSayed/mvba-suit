namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class JudgmentCaseDetailsListModel
    {
        public string CaseDetails { get; set; }
        public string NonMvbaClients { get; set; }
        public string JudgmentStatus { get; set; }
        public string CitationByPostingOrPublication { get; set; }
        public string Answer { get; set; }
    }
}
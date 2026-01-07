namespace SuitSystem.Core.Web.Models
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class NewCaseDetailsForEachCase
    {
        public string CaseDetails { get; set; }
        public string CitationsByPostingFor { get; set; }
        public string CitationsByPublicationFor { get; set; }
        public string CitationsFor { get; set; }
        public string LisPendensFor { get; set; }
        public string Message { get; set; }
        public string Rule106Defendants { get; set; }
    }
}
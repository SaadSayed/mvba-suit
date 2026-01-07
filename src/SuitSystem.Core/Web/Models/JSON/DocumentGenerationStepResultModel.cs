namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DocumentGenerationStepResultModel
    {
        public string CaseLink { get; set; }
        public string Claimant { get; set; }
        public string DocumentType { get; set; }
        public string Reason { get; set; }
        public string Severity { get; set; }
    }
}
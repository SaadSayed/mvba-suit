namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class PropertyAccountCaseLinkModel
    {
        public string AccountNumber { get; set; }
        public bool Active { get; set; }
        public string CaseNumber { get; set; }
        public int Id { get; set; }
        public bool IsInActiveSuit { get; set; }
        public bool JudgmentTaken { get; set; }
        public string SuitType { get; set; }
    }
}
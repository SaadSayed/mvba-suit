namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class PropertyAccountInSuitsForBankruptcyAngularModel
    {
        public int CaseId { get; set; }
        public bool AlreadyInBankruptcy { get; set; }
        public string CaseNumber { get; set; }
        public string Defendants { get; set; }
        public string PropertyAccountDetails { get; set; }
        public string CaseStatus { get; set; }
    }
}
namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyClaimModel2
    {
        public string BankruptcyCaseEventDetails { get; set; }
        public string BankruptcyPropertyAccountNumber { get; set; }
        public string BaseTax { get; set; }
        public string ClaimCreateDate { get; set; }
        public string Claimant { get; set; }
        public string TotalDue { get; set; }
        public string YearsDue { get; set; }
        public string EstimatedYears { get; set; }
        public int ClaimantId { get; set; }
        public int ClaimId { get; set; }
    }
}
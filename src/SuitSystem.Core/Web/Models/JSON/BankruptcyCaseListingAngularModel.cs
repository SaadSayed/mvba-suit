namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyCaseListingAngularModel
    {
        public string BaseTax { get; set; }
        public string TotalDue { get; set; }
        public string TotalClaimed { get; set; }
        public string DateFiled { get; set; }
        public string CaseNumber { get; set; }
        public int? BankruptcyCaseId { get; set; }
        public int Id { get; set; }
        public string CaseStatus { get; set; }
        public string Court { get; set; }
        public string DateCreated { get; set; }
        public string Claimants { get; set; }
        public string ExtendedClaimants { get; set; }
        public string Debtors { get; set; }
        public string ExtendedDebtors { get; set; }
        public string ChapterType { get; set; }
        public string Claims { get; set; }
        public string Objections { get; set; }
        public string CaseAlert { get; set; }
    }
}
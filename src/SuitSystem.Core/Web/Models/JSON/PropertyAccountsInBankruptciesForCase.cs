namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class PropertyAccountsInBankruptciesForCase
    {
        public int BankruptcyCaseId { get; set; }
        public string BankruptcyCaseNumber { get; set; }
        public string Debtors { get; set; }
        public string DebtorAddress { get; set; }
        public string PropertyAccountDetails { get; set; }
        public string BankruptcyCaseStatus { get; set; }
        public bool AlreadyInSuit { get; set; }
    }
}
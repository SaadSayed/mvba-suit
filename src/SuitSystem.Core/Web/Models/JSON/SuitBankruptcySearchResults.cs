namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SuitBankruptcySearchResults : IHaveAlert
    {
        public SuitBankruptcyPropertyAccounts SearchResults { get; set; } = new SuitBankruptcyPropertyAccounts();
        public AlertMessage BankruptciesLastChecked { get; set; } = new AlertMessage();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}
namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcySuitSearchResults : IHaveAlert
    {
        public BankruptcySuitPropertyAccounts SearchResults { get; set; } = new BankruptcySuitPropertyAccounts();
        public AlertMessage SuitsLastChecked { get; set; } = new AlertMessage();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}
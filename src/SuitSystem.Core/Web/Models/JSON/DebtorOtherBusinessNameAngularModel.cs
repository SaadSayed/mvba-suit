namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DebtorOtherBusinessNameAngularModel : IHaveAlert
    {
        public int BankruptcyCaseId { get; set; }
        public string DBAs { get; set; }
        public string FDBAs { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}
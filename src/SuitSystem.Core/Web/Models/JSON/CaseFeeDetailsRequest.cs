namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CaseFeeDetailsRequest : IHaveAlert
    {
        public string CaseFeeType { get; set; }
        public string Description { get; set; }
        public string Payee { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}
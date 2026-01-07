namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DataloadPreVerifyResultItemModel
    {
        public string AccountNumber { get; set; }
        public string Message { get; set; }
        public string Severity { get; set; }
    }
}
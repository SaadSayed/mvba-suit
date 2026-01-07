namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class RemoveBankruptcyModel
    {
        public int Id { get; set; }
        public int BankruptcyCaseId { get; set; }
        public string ReasonToRemoveBankruptcy { get; set; }
    }
}
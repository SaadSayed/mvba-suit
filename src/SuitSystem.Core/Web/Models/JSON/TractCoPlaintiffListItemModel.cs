namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TractCoPlaintiffListItemModel
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; }
        public string CoPlaintiffName { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
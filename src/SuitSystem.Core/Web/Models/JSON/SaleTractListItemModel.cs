namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SaleTractListItemModel
    {
        public int Id { get; set; }
        public string SaleSearchName { get; set; }
        public string Status { get; set; }
        public int SaleId { get; set; }
    }
}
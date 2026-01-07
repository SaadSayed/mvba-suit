using SuitSystem.Core.Web.Actions;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TaxCalculationModel : IHaveAlert
    {
        public int Id { get; set; }
        public string Key { get; set; }
        public int TaxCalculationMonth { get; set; }
        public int TaxCalculationYear { get; set; }
        public int PageSize { get; set; } = GetMenuModel.PageSize;
        public int PageNumber { get; set; }
        public bool HasPaging { get; set; }
        public string TotalTax { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}
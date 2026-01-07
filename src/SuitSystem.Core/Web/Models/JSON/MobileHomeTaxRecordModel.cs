namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class MobileHomeTaxRecordModel : SelectableListItem
    {
        public int TaxRecordId { get; set; }
        public string SubjurisdictionName { get; set; }
        public int TaxYear { get; set; }
        public decimal BaseTax { get; set; }
    }
}
namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SaleTractModel
    {
        public string AccountNumber { get; set; }
        public string AccountNumberWithLegalDescription { get; set; }
        public string AssessedName { get; set; }
        public string CaseDetails { get; set; }
        public bool FromCaseTract { get; set; }
        public int Id { get; set; }
        public decimal IntervenorTaxes { get; set; }
        public bool IsChecked { get; set; }
        public string IsReSale { get; set; }
        public decimal JudgmentAmount { get; set; }
        public string LegalDescription { get; set; }
        public decimal MarketValue { get; set; }
        public decimal MinimumBid { get; set; }
        public decimal PurchasePrice { get; set; }
        public AddressModel PurchaserAddress { get; set; } = new AddressModel();
        public string PurchaserName { get; set; }
        public int SaleId { get; set; }
        public int TractId { get; set; }
        public string SaleSearchName { get; set; }
        public string Status { get; set; }
        public decimal TotalTaxAmountDue { get; set; }
        public string Trustee { get; set; }
    }
}
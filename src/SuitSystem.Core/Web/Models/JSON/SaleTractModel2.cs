namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SaleTractModel2 : NavigationAngularModel, IHaveValidation, IHaveAlert
    {
        public int Id { get; set; }
        public string CaseDetails { get; set; }
        public string AccountNumber { get; set; }
        public string AssessedName { get; set; }
        public decimal MinimumBid { get; set; }
        public string JudgmentAmount { get; set; }
        public SemanticDropDownListModel Status { get; set; } = new SemanticDropDownListModel();
        public SemanticRadioButtonListModel ReasonToRemoveTractFromSale { get; set; } = new SemanticRadioButtonListModel();
        public string MarketValue { get; set; }
        public string TotalTaxAmountDue { get; set; }
        public bool CanRemoveTractFromSale { get; set; }
        public string Trustee { get; set; }
        public int SaleId { get; set; }
        public int TractId { get; set; }
        public string IsReSale { get; set; }
        public string LegalDescription { get; set; }
        public decimal PurchasePrice { get; set; }
        public AngularUsAddressModel PurchaserAddress { get; set; } = new AngularUsAddressModel();
        public string PurchaserName { get; set; }
        public string IntervenorTaxes { get; set; }
        public bool HasIntervenorTaxes { get; set; }
        public int CaseId { get; set; }
        public bool IsWithdrawn { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");

        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}
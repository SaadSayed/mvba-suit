using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyPropertyAccountAngularModel : IHaveAlert, IHaveValidation
    {
        public string AccountNumber { get; set; }
        public List<TaxRecordAngularModel> AddTaxRecords { get; set; } = new List<TaxRecordAngularModel>();
        public string GeoNumber { get; set; }
        public string Id { get; set; }
        public bool IsDeactivated { get; set; }
        public bool ShowMOIS { get; set; }
        public DropDownListModel Jurisdiction { get; set; } = new DropDownListModel();
        public DropDownListModel BatchJurisdiction { get; set; } = new DropDownListModel();
        public bool HasBatchJurisdictions { get; set; }
        public string LegalDescription { get; set; }
        public DropDownListModel TaxCalculationMonth { get; set; } = new DropDownListModel();
        public int TaxCalculationYear { get; set; }
        public List<TaxRecordAngularModel> TaxRecords { get; set; } = new List<TaxRecordAngularModel>();
        public List<TaxRecordAngularModel> JudgmentTaxRecords { get; set; } = new List<TaxRecordAngularModel>();
        public string CaseDetails { get; set; }
        public SemanticDropDownListModel PropertyType { get; set; } = new SemanticDropDownListModel();
        public bool IsCaseDeactivated { get; set; }
        public bool IsTractDeactivated { get; set; }
        public bool CanBeDeleted { get; set; }
        public int TractId { get; set; }
        public TaxRecordRequestModel Request { get; set; } = new TaxRecordRequestModel();
        public bool HasTaxRecords { get; set; }
        public string EnterprisePropertyAccountId { get; set; }
        public string JurisdictionName { get; set; }
        public decimal TotalTax { get; set; }
        public AngularUsAddressModel SitusAddress { get; set; } = new AngularUsAddressModel();
        public bool HasJudgment { get; set; }
        public Alert NoNewPropertyAccountAlert { get; set; } = Alert.Success("");
        public bool HasJudgmentTaxRecords { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}
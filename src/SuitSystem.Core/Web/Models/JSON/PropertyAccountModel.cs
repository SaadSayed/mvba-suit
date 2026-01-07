using System.Collections.Generic;

using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class PropertyAccountModel : IHaveMessage, IHaveAlert
    {
        public string EnterpriseLink { get; set; }
        public string AccountNumber { get; set; }
        public TaxRecordModel AddTaxRecord { get; set; }
        public List<TaxRecordModel> AddTaxRecords { get; set; } = new List<TaxRecordModel>();
        public List<decimal> BaseTaxes { get; set; } = new List<decimal>();
        public List<string> DelinquencyDates { get; set; } = new List<string>();
        public string GeoNumber { get; set; }
        public int Id { get; set; }
        public List<bool> IsEstimated { get; set; } = new List<bool>();
        public bool IsDeactivated { get; set; }
        public int JurisdictionId { get; set; }
        public string JurisdictionName { get; set; }
        public string LegalDescription { get; set; }
        public List<int> SubjurisdictionIds { get; set; } = new List<int>();
        public int TaxCalculationMonth { get; set; }
        public int TaxCalculationYear { get; set; }
        public List<TaxRecordModel> TaxRecords { get; set; } = new List<TaxRecordModel>();
        public int? TaxYear { get; set; }
        public decimal TotalTax { get; set; }
        public int TractId { get; set; }
        public int TractNumber { get; set; }
        public string Type { get; set; }
        public bool InActive { get; set; }
        public string CaseDetails { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
    }
}
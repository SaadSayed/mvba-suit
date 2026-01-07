using System;

using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TaxRecordModel : IHaveMessage, IHaveAlert
    {
        public decimal? BaseTax { get; set; }
        public string BaseTaxType { get; set; }
        public int DefaultTaxYear { get; set; }
        public DateTime? DelinquencyDate { get; set; }
        public decimal FeeDue { get; set; }
        public string FeeSource { get; set; }
        public int Id { get; set; }
        public decimal InterestDue { get; set; }
        public bool IsEstimate { get; set; }
        public decimal PenaltyDue { get; set; }
        public int PropertyAccountId { get; set; }
        public int SubjurisdictionId { get; set; }
        public string SubjurisdictionName { get; set; }
        public int TaxCalculationMonth { get; set; }
        public int TaxCalculationYear { get; set; }
        public int TaxYear { get; set; }
        public decimal TotalDue { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
    }
}
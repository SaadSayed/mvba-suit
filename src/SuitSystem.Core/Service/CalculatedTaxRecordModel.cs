using System;

using SuitSystem.Core.Common.Constants;

namespace SuitSystem.Core.Service
{
    public class CalculatedTaxRecordModel
    {
        public decimal BaseTax { get; set; }
        public DateTime? DelinquencyDate { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public int DisplayOrderNumber { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public DateTime? DueDate { get; set; }
        public decimal FeeDue { get; set; }
        public FeeType FeeSource { get; set; }
        public int Id { get; set; }
        public string Key { get; set; }
        public decimal InterestDue { get; set; }
        public decimal InterestSinkingTax { get; set; }
        public bool IsEstimate { get; set; }
        public decimal MaintenanceOperationsTax { get; set; }
        public decimal PenaltyDue { get; set; }
        public int SubjurisdictionId { get; set; }
        public string SubjurisdictionName { get; set; }
        public string PaidIndicator { get; set; }
        public string CancelIndicator { get; set; }
        public string RollbackIndicator { get; set; }
        public int TaxYear { get; set; }
        public decimal TotalDue { get; set; }
        public bool IsSubTotal { get; set; }
        public bool IsTotal { get; set; }
        public string TaxYearDisplay => TaxYear == int.MaxValue ? "" : TaxYear.ToString();
        public SubjurisdictionModel Subjurisdiction { get; set; }
        public string TotalDescription { get; set; }
        public DateTime? DataLoadDate { get; set; }
        public string DisplayDelinquencyDate { get; set; }
    }
}
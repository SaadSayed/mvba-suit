using System;

using SuitSystem.Core.Common.Constants;

namespace SuitSystem.Core.Service
{
    public class CalculatedTractCoPlaintiffAmountModel
    {
        public int AmountTypeId { get; set; }
        public string AmountTypeName { get; set; }
        public decimal BaseAmount { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public DateTime? DelinquencyDate { get; set; }
        public int DisplayOrderNumber { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal FeeDue { get; set; }
        public FeeType FeeSource { get; set; }
        public int Id { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        public bool Inactive { get; set; }
        public decimal InterestDue { get; set; }
        public decimal PenaltyDue { get; set; }
        public decimal TotalDue { get; set; }
        public int Year { get; set; }
        public string YearDisplay => Year == int.MaxValue ? "" : Year.ToString();
        public bool IsSubTotal { get; set; }
        public bool IsTotal { get; set; }
    }
}
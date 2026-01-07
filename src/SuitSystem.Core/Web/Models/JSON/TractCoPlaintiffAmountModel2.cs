using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TractCoPlaintiffAmountModel2 : IHaveAlert
    {
        public decimal? BaseAmount { get; set; }
        public int AmountTypeId { get; set; }
        public string AmountTypeName { get; set; }
        public int Id { get; set; }
        public decimal InterestDue { get; set; }
        public decimal FeeDue { get; set; }
        public decimal PenaltyDue { get; set; }
        public decimal TotalDue { get; set; }
        public int? Year { get; set; }
        public DateTime? DelinquencyDate { get; set; }
        public bool IsSubTotal { get; set; }
        public bool IsTotal { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}
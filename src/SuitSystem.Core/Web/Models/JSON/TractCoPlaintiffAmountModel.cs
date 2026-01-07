using System;

using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TractCoPlaintiffAmountModel : IHaveMessage, IHaveAlert
    {
        public decimal? BaseAmount { get; set; }
        public virtual int CommonCoPlaintiffAmountTypeId { get; set; }
        public int Id { get; set; }
        public string AmountTypeName { get; set; }
        public int AmountTypeId { get; set; }
        public int Year { get; set; }
        public int TractCoPlaintiffId { get; set; }
        public decimal InterestDue { get; set; }
        public decimal FeeDue { get; set; }
        public decimal PenaltyDue { get; set; }
        public decimal TotalDue { get; set; }
        public DateTime? DelinquencyDate { get; set; }
        public int AmountCalculationMonth { get; set; }
        public int AmountCalculationYear { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
    }
}
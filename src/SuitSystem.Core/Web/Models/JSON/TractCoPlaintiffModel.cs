using System.Collections.Generic;

using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TractCoPlaintiffModel : IHaveMessage, IHaveAlert
    {
        public List<decimal> BaseAmounts { get; set; } = new List<decimal>();
        public List<string> DelinquencyDates { get; set; } = new List<string>();
        public List<int> CommonCoPlaintiffAmountTypes { get; set; } = new List<int>();
        public string AccountNumber { get; set; }
        public int CommonCoPlaintiffId { get; set; }
        public int CommonCoPlaintiffName { get; set; }
        public decimal TotalAmount { get; set; }
        public int AmountCalculationMonth { get; set; }
        public int AmountCalculationYear { get; set; }
        public string Year { get; set; }
        public List<TractCoPlaintiffAmountModel> TractCoPlaintiffAmounts { get; set; } = new List<TractCoPlaintiffAmountModel>();
        public List<TractCoPlaintiffAmountModel> AddTractCoPlaintiffAmounts { get; set; } = new List<TractCoPlaintiffAmountModel>();
        public int TractId { get; set; }
        public int Id { get; set; }
        public string CaseDetails { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
    }
}
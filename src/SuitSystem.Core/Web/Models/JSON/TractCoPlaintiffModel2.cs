using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TractCoPlaintiffModel2 : IHaveValidation, IHaveAlert
    {
        public DropDownListModel CommonCoPlaintiff { get; set; } = new DropDownListModel();
        public string AccountNumber { get; set; }
        public int Id { get; set; }
        public string CaseDetails { get; set; }
        public int TractId { get; set; }
        public bool HasJudgment { get; set; }
        public AmountRequestModel Request { get; set; } = new AmountRequestModel();
        public Alert NoNewCoPlaintiffAlert { get; set; }
        public IList<TractCoPlaintiffAmountModel2> TractCoPlaintiffAmounts { get; set; } = new List<TractCoPlaintiffAmountModel2>();
        public IList<TractCoPlaintiffAmountModel2> AddTractCoPlaintiffAmounts { get; set; } = new List<TractCoPlaintiffAmountModel2>();
        public bool CanBeDeleted { get; set; }
        public bool IsDeactivated { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }
}
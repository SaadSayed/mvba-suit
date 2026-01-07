namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CaseFeeModel : NavigationAngularModel, IHaveAlert, IHaveValidation
    {
        public decimal Amount { get; set; }
        public SemanticDropDownListModel CaseFeeType { get; set; } = new SemanticDropDownListModel();
        public int CaseId { get; set; }
        public string Description { get; set; }
        public int Id { get; set; }
        public bool Paid { get; set; }
        public string Payee { get; set; }
        public bool IsDeactivated { get; set; }
        public string CaseDetails { get; set; }
        public int DisplayOrderNumber { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}
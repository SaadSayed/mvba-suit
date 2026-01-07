namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EntityAngularModel : IHaveAlert, IHaveValidation
    {
        public string ContractLongName { get; set; }
        public SemanticDropDownListModel ContractStatus { get; set; }
        public string EntityCode { get; set; }
        public bool IsActive { get; set; }
        public DropDownListModel Jurisdiction { get; set; }
        public string Key { get; set; }
        public int? ProcessingSequence { get; set; }
        public string Id { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public string ClassName { get; set; }
        public ValidationModel Validation { get; set; }
    }
}
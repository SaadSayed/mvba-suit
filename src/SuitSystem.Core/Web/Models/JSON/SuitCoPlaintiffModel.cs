using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SuitCoPlaintiffModel : NavigationAngularModel, IHaveAlert, IHaveValidation
    {
        public string CaseDetails { get; set; }
        public int CaseId { get; set; }
        public int Id { get; set; }
        [RequiresNonNullValueForPersistence]
        public DropDownListModel CoPlaintiff { get; set; } = new DropDownListModel();
        public string PartyType { get; set; }
        public AttorneyAngularModel Attorney { get; set; }
        public bool IsDeactivated { get; set; }
        public bool CanBeDeleted { get; set; }
        public bool IsCaseDeactivated { get; set; }
        public string AmountsDue { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}
using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class AddAttachmentModel : IHaveAlert, IHaveValidation
    {
        public int FilingId { get; set; }
        public string CaseId { get; set; }
        public string EFileTexasDocumentType { get; set; }
        public string Description { get; set; }
        [RequiresNonNullValueForPersistence]
        public DropDownListModel DocumentType { get; set; } = new DropDownListModel();
        public int EnvelopeId { get; set; }
        public string FilingComponentCode { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}
using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CaseEFilingModel
    {
        public int Id { get; set; }
        public DocumentModel LeadDocument { get; set; }
        public List<DocumentModel> Attachments { get; set; } = new List<DocumentModel>();
        public List<DocumentModel> OtherDocuments { get; set; } = new List<DocumentModel>();
        public string Comments { get; set; }
        public List<string> OptionalServices { get; set; }
        public string LegalDocument { get; set; }
        public bool HasAttachments { get; set; }
        public bool HasOtherDocuments { get; set; }
        public AddDocumentModel AddAttachment { get; set; }
        public List<AddDocumentModel> AddOtherDocuments { get; set; } = new List<AddDocumentModel>();
    }
}
using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EFilingEnvelopeModel : IHaveAlert
    {
        public string CompleteDate { get; set; }
        public string CreateDate { get; set; }
        public string CreatedBy { get; set; }
        public string EnvelopeNumber { get; set; }
        public string Status { get; set; }
        public string SubmitDate { get; set; }
        public string SubmittedBy { get; set; }
        public EFileDocumentModel LeadDocument { get; set; } = new EFileDocumentModel();
        public List<EFileDocumentModel> Attachments { get; set; } = new List<EFileDocumentModel>();
        public string LastUpdateDate { get; set; }
        public string LastUpdatedBy { get; set; }
        public string Reason { get; set; }
        public string ReviewComments { get; set; }
        public string ErrorMessage { get; set; }
        public bool CanCancel { get; set; }
        public bool CanChangeStatusToCancelled { get; set; }
        public bool CanChangeStatusToRejected { get; set; }
        public bool CanChangeStatusToAccepted { get; set; }
        public bool IsDraft { get; set; }
        public int Id { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public string EFilingApi { get; set; }
    }
}
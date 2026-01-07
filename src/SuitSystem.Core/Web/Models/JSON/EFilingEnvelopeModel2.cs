using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EFilingEnvelopeModel2 : IHaveAlert
    {
        public int Id { get; set; }
        public int CaseId { get; set; }
        public string CaseDetails { get; set; }
        public List<CaseEFilingModel> EFilings { get; set; } = new List<CaseEFilingModel>();
        public decimal EnvelopeSize { get; set; }
        public decimal MaximumEnvelopeSize { get; set; }
        public string MaximumFileSizeInMB { get; set; }
        public decimal MaximumFileSize { get; set; }
        public decimal RemainingEnvelopeSize { get; set; }
        public string RemainingEnvelopeSizeInMB { get; set; }
        public string EnvelopeSizeInMB { get; set; }
        public string CourtCode { get; set; }
        public string CauseNumber { get; set; }
        public string ControlNumber { get; set; }
        public NewEFilingModel NewEFiling { get; set; } = new NewEFilingModel();
        public AddAttachmentModel AddAttachment { get; set; }
        public List<EFilingPartyModel> Parties { get; set; } = new List<EFilingPartyModel>();
        public List<EFilingAttorneyModel> AdLitemAttorneys { get; set; } = new List<EFilingAttorneyModel>();
        public List<EFilingAttorneyModel> NonMvbaAttorneys { get; set; } = new List<EFilingAttorneyModel>();
        public List<EFilingAttorneyModel> DefendantAttorneys { get; set; } = new List<EFilingAttorneyModel>();
        public List<EFilingAttorneyModel> InterestedAttorneys { get; set; } = new List<EFilingAttorneyModel>();
        public List<EFilingAttorneyModel> ServiceOnly { get; set; } = new List<EFilingAttorneyModel>();

        public bool HasAttorneys { get; set; }
        public bool IsDraft { get; set; }
        public bool CanAddEditCaseFiling { get; set; }
        public bool IsLocked { get; set; }
        public bool BadDocumentFilingCode { get; set; }
        public bool HasMultipleMatchError { get; set; }
        public bool IsSameCauseNumber { get; set; }
        public bool IsIndexedCase { get; set; }
        public bool IsSubsequentFiling { get; set; }
        public bool IsEFilingEnabled { get; set; }
        public bool IsCourtValid { get; set; }
        public bool UserCanSubmitFilings { get; set; }
        public bool IsAttorneyMapped { get; set; }
        public bool HasDefendants { get; set; }
        public bool HasLegalDocumentsConfigured { get; set; }
        public bool PreventSubmit { get; set; }
        public bool HasAttorney { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public bool CanSelectServiceType { get; set; }
        public SemanticRadioButtonListModel ServiceType { get; set; }
    }
}
using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EFileTexasDocumentFilingModel
    {
        public string CaseDetails { get; set; }
        public string EnvelopeNumber { get; set; }
        public string Filing { get; set; }
        public string Submitter { get; set; }
        public string Status { get; set; }
        public DateTime StatusDate { get; set; }
        public string Notes { get; set; }
        public int DocumentId { get; set; }
        public int Id { get; set; }
        public int FilingId { get; set; }
        public string CauseNumber { get; set; }
        public string ControlNumber { get; set; }
        public int FilingCountyId { get; set; }
        public string PlaintiffStyling { get; set; }
        public string DefendantStyling { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
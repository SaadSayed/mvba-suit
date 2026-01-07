using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CitationModel : IHaveAlert, IHaveValidation
    {
        public DateTime? CitationDate { get; set; }
        public string Comments { get; set; }
        public int DefendantId { get; set; }
        public DateTime? FirstPublicationDate { get; set; }
        public int Id { get; set; }
        public DateTime? IssueDate { get; set; }
        public string DefendantName { get; set; }
        public SemanticDropDownListModel Outcome { get; set; } = new SemanticDropDownListModel();
        public DateTime? OutcomeDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public DateTime? SecondPublicationDate { get; set; }
        public string SecretaryOfStateType { get; set; }
        public string ServiceAddress { get; set; }
        public string ServiceParty { get; set; }
        public string ServicePartyType { get; set; }
        public string ServiceType { get; set; }
        public string CaseDetails { get; set; }
        public int CaseId { get; set; }
        public bool HasServiceParties { get; set; }
        public bool HasPublicationDates { get; set; }
        public bool HasSecretaryOfState { get; set; }
        public bool IsDeactivated { get; set; }
        public bool CanBeDeleted { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}
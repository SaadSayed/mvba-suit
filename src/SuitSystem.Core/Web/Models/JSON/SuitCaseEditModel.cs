using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SuitCaseEditModel : IHaveAlert, IHaveValidation
    {
        public string Id { get; set; }
        public string ControlNumber { get; set; }
        public string CauseNumber { get; set; }
        public string CauseListControlNumber { get; set; }
        public string PlaintiffStyling { get; set; }
        public string DefendantStyling { get; set; }
        public DateTime? FileDate { get; set; }
        public DateTime? LatestPetitionAmendFileDate { get; set; }
        public DateTime? LatestInterventionAmendFileDate { get; set; }
        public DateTime? JudgmentDate { get; set; }
        public DropDownListModel County { get; set; } = new DropDownListModel();
        public SemanticDropDownListModel CourtType { get; set; } = new SemanticDropDownListModel();
        public DropDownListModel CourtNumber { get; set; } = new DropDownListModel();
        public string SigningAttorney { get; set; }
        public string SecondaryAttorney { get; set; }
        public SemanticDropDownListModel LegalAssistant { get; set; } = new SemanticDropDownListModel();
        public SemanticDropDownListModel JudgmentType { get; set; } = new SemanticDropDownListModel();
        public bool ShouldBeDeleted { get; set; }
        public bool CanChangeSuitType { get; set; }
        public string CaseAlert { get; set; }
        public bool IsDeactivated { get; set; }
        public SemanticRadioButtonListModel SuitType { get; set; } = new SemanticRadioButtonListModel();
        public string SelectedSuitType { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}
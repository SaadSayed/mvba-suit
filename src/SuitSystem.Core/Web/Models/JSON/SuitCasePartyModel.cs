using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SuitCasePartyModel : NavigationAngularModel, IHaveAlert, IHaveValidation
    {
        public string CaseDetails { get; set; }
        public string CaseId { get; set; }
        public string CollectingFor { get; set; }
        public string Id { get; set; }
        public DropDownListModel MvbaClient { get; set; } = new DropDownListModel();
        public string Name { get; set; }
        public AttorneyAngularModel Attorney { get; set; } = new AttorneyAngularModel();
        public bool EFilingEnabledForCaseCounty { get; set; }
        public bool IsDeactivated { get; set; }
        public bool CanBeDeleted { get; set; }
        public bool IsCaseDeactivated { get; set; }
        public bool ShowCollectingFor { get; set; }
        public bool CanChangePartyType { get; set; }
        public SemanticRadioButtonListModel PartyType { get; set; } = new SemanticRadioButtonListModel();
        public string SelectedPartyType { get; set; }
        public bool InterventionWasFiled { get; set; }
        public DateTime? InterventionDate { get; set; }

        // to be deleted later
        public string AmountsDue { get; set; }
        public bool ShowInterventionDate { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}
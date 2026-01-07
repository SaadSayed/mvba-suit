using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SuitCaseModel : IHaveAlert, IHaveMessage
    {
        public string BankruptcyNumber { get; set; }
        public string CaseDetails { get; set; }
        public string AssociatedAccounts { get; set; }

        public List<CaseFeeModel> CaseFees { get; set; } = new List<CaseFeeModel>();
        public string SuitType { get; set; }
        public string SuitTypeDescription { get; set; }
        [CanBeNull]
        public string CauseNumber { get; set; }
        public bool IsDeactivated { get; set; }
        public string ChangeSuitTypeMessage { get; set; }
        public List<SuitCasePartyModel> CoPlaintiffs { get; set; } = new List<SuitCasePartyModel>();
        public string ControlNumber { get; set; }
        public string DefendantStyling { get; set; }
        public List<DefendantAngularModel> Defendants { get; set; } = new List<DefendantAngularModel>();
        public bool DisplayFileDate { get; set; }
        public DateTime? FileDate { get; set; }
        public int FilingCounty { get; set; }
        public string FilingCountyName { get; set; }
        public int FilingCourt { get; set; }
        public string FilingCourtName { get; set; }
        public string FilingCourtType { get; set; }
        public string JudgmentType { get; set; }
        public string FilingCourtTypeName { get; set; }
        public bool HasError { get; set; }
        public int Id { get; set; }
        public int DisplayOrderNumber { get; set; }
        public List<DefendantAngularModel> InActiveDefendants { get; set; } = new List<DefendantAngularModel>();
        public List<TractModel> InActiveTracts { get; set; } = new List<TractModel>();
        public List<SuitCasePartyModel> Intervenors { get; set; } = new List<SuitCasePartyModel>();
        public DateTime? JudgmentDate { get; set; }
        public DateTime? LatestPetitionAmendFileDate { get; set; }
        public DateTime? LatestInterventionAmendFileDate { get; set; }
        public string LegalAssistant { get; set; }
        public string LegalAssistantName { get; set; }
        public string PlaintiffStyling { get; set; }
        public string ReasonToRemoveBankruptcy { get; set; }
        public List<SuitCasePartyModel> Plaintiffs { get; set; } = new List<SuitCasePartyModel>();
        public int SecondaryAttorney { get; set; }
        public string SecondaryAttorneyName { get; set; }
        public int SigningAttorney { get; set; }
        public string SigningAttorneyName { get; set; }
        public string Styling { get; set; }
        public List<int> DisplayOrderIds { get; set; } = new List<int>();
        public List<TractModel> Tracts { get; set; } = new List<TractModel>();
        public string FilingCourtDetails { get; set; }
        public List<PropertyAccountsInBankruptciesForCase> PropertyAccountsInBankruptciesForCases { get; set; } = new List<PropertyAccountsInBankruptciesForCase>();
        public int BankruptcyId { get; set; }
        public string DefendantSearchTerms { get; set; }
        public DocumentSelectorModel DocumentSelectorModel { get; set; } = new DocumentSelectorModel();
        public bool HasBankruptcy { get; set; }
        public WorkingSetModel WorkingSetModel { get; set; }
        public int WorkingSetToAddCaseTo { get; set; }
        // ReSharper disable once IdentifierTypo
        public bool HasAtleastOneWorkingSet { get; set; }
        public bool InActive { get; set; }
        public int TaxCalculationMonth { get; set; }
        public int TaxCalculationYear { get; set; }
        public string BaseTax { get; set; }
        public string TotalTax { get; set; }
        public string BankruptciesLastChecked { get; set; }
        public bool ShouldBeDeleted { get; set; }
        public string TaxesLastChecked { get; set; }
        public string CaseAlert { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
    }
}
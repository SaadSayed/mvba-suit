using System;
using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SuitCaseDetailsModel : IHaveAlert
    {
        public string Id { get; set; }
        public string ControlNumber { get; set; }
        public string CauseNumber { get; set; }
        public string Styling { get; set; }
        public string FilingCourtDetails { get; set; }
        public string SigningAttorney { get; set; }
        public string SecondaryAttorney { get; set; }
        public string LegalAssistant { get; set; }
        public DateTime? FileDate { get; set; }
        public DateTime? LatestPetitionAmendFileDate { get; set; }
        public DateTime? LatestInterventionAmendFileDate { get; set; }
        public DateTime? JudgmentDate { get; set; }
        public string CaseAlert { get; set; }
        public bool IsDeactivated { get; set; }
        public string CaseStatus { get; set; }
        public AlertMessage TaxesLastChecked { get; set; } = new AlertMessage();
        public AlertMessage BankruptciesLastChecked { get; set; } = new AlertMessage();
        public string SuitTypeDescription { get; set; }
        public List<KeyValue> BankruptcyCases { get; set; }
        public KeyValue Setting { get; set; } = new KeyValue();
        public KeyValue Sale { get; set; } = new KeyValue();
        public bool CanMergeTracts { get; set; }
        public bool CanUpdateTaxes { get; set; }
        public bool CanBeDeleted { get; set; }
        public bool CanAddAnswer { get; set; }
        public bool HasPotentialCoPlaintiffs { get; set; }
        public bool HasCoPlaintiffs { get; set; }
        public bool CanAddTracts { get; set; }
        public bool HasFilingCounty { get; set; }
        public string CaseTitle { get; set; }
        public List<CaseEntityModel> Plaintiffs { get; set; } = new List<CaseEntityModel>();
        public List<CaseEntityModel> Intervenors { get; set; } = new List<CaseEntityModel>();
        public List<TractDetailModel> ActiveTracts { get; set; } = new List<TractDetailModel>();
        public List<DefendantDetailModel> ActiveDefendants { get; set; } = new List<DefendantDetailModel>();
        public List<DefendantDetailModel> InactiveDefendants { get; set; } = new List<DefendantDetailModel>();
        public List<TractDetailModel> InactiveTracts { get; set; } = new List<TractDetailModel>();
        public bool ShouldUpdateTaxes { get; set; }
        public List<CaseEntityModel> CoPlaintiffs { get; set; } = new List<CaseEntityModel>();
        public List<CaseEntityModel> CaseFees { get; set; } = new List<CaseEntityModel>();
        public bool ShouldSearchBankruptcies { get; set; }
        public string DefendantSearchTerms { get; set; }
        public bool HasBankruptcies { get; set; }
        public bool IsEFilingLinkEnabled { get; set; }
        public bool HasFiles { get; set; }
        public string TotalBaseTax { get; set; }
        public string TotalTaxDue { get; set; }
        public DropDownListModel TaxCalculationMonth { get; set; } = new DropDownListModel();
        public int TaxCalculationYear { get; set; }
        public CaseWorkingSetsModel WorkingSet { get; set; } = new CaseWorkingSetsModel();
        public string EntityType { get; set; }
        public bool HasSettingOrSale { get; set; }
        public bool CanBeDeactivated { get; set; }
        public DeactivateSuitCaseModel DeactivateCase { get; set; } = new DeactivateSuitCaseModel();
        public DeleteCaseModel DeleteCase { get; set; } = new DeleteCaseModel();
        public bool ShowCoPlaintiffs { get; set; }
        public bool CanEFile { get; set; }
        public string JudgmentTotalBaseTax { get; set; }
        public string JudgmentTotalTaxDue { get; set; }
        public string DataloadTotalBaseTax { get; set; }
        public string DataloadTotalTaxDue { get; set; }
        public bool HasJudgment { get; set; }
        public EntitySortModel TractOrder { get; set; } = new EntitySortModel();
        public string YearsDue { get; set; }
        public string JudgmentYearsDue { get; set; }
        public string DataloadYearsDue { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");
    }
}
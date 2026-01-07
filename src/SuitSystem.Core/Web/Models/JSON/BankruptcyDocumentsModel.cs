using System;
using System.Collections.Generic;
using System.Linq;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyDocumentsModel
    {
        public string CaseDetails { get; set; }
        public decimal CheckAmount { get; set; }
        public string CheckNumber { get; set; }
        public string ClaimClass { get; set; }
        public IList<DocumentGenerationStepResultModel> DocumentGenerationStepResults { get; set; } = new List<DocumentGenerationStepResultModel>();
        public DocumentSelectorModel DocumentSelectorModel { get; set; } = new DocumentSelectorModel();
        public string DocumentTypes { get; set; }
        public string DocumentsToGenerate { get; set; }
        public bool IsAmendedProofOfClaim { get; set; }
        public bool IncludeAdequateProtectionLanguage { get; set; }
        public string PlanTitle { get; set; }
        public IList<int> SelectedClaimantTracts { get; set; } = new List<int>();
        public IList<int> SelectedClaimants => SelectedClaimantIds.Concat(SelectedPotentialClaimantIds).ToList();
        public IList<int> SelectedClaimantIds { get; set; } = new List<int>();
        public IList<int> SelectedPotentialClaimantIds { get; set; } = new List<int>();
        public DateTime? SignDate { get; set; }
        public int? SignDay { get; set; }
        public string SignMonth { get; set; }
        public int? SignYear { get; set; }
        public int SigningAttorney { get; set; }
        public int? TaxCalculationMonth { get; set; }
        public int? TaxCalculationYear { get; set; }
        public string TaxYears { get; set; }
        public string Title { get; set; }
    }
}
using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class JudgmentDocumentsModel
    {
        public IList<DefendantAngularModel> ActiveDefendants { get; set; } = new List<DefendantAngularModel>();
        public IList<TractModel> ActiveTracts { get; set; } = new List<TractModel>();

        public IList<string> AdLitemAttorneys { get; set; } = new List<string>();
        public string CaseDetails { get; set; }
        public IList<JudgmentDetailsModelForEachCase> CaseDocuments { get; set; } = new List<JudgmentDetailsModelForEachCase>();

        public bool CreateTaxSchedule { get; set; }
        public IList<int> CtaScheduleFor { get; set; } = new List<int>();
        public IList<string> DefendantAttorneys { get; set; } = new List<string>();
        public IList<DocumentGenerationStepResultModel> DocumentGenerationStepResults { get; set; } = new List<DocumentGenerationStepResultModel>();
        public DocumentSelectorModel DocumentSelectorModel { get; set; } = new DocumentSelectorModel();
        public string DocumentTypes { get; set; }
        public string DocumentsToGenerate { get; set; }
        public bool GenerateWithoutDocument { get; set; }
        public IList<int> InActiveDefendants { get; set; } = new List<int>();
        public IList<int> InActiveTracts { get; set; } = new List<int>();
        public DateTime? JudgmentDate { get; set; }
        public IList<string> NonMvbaClientAttorneys { get; set; } = new List<string>();
        public int? SignDay { get; set; }
        public string SignMonth { get; set; }
        public string ClerkOrAttorneySignatureSelection { get; set; }
        public int? SignYear { get; set; }
        public int? SigningAttorney { get; set; }
        public int? TaxCalculationMonth { get; set; }
        public int? TaxCalculationYear { get; set; }
        public IList<int> MilitaryServiceAffidavitDefendants { get; set; } = new List<int>();
        public bool IncludeSignature { get; set; }
        public IList<ReasonToRetainForCase> ReasonToRetainForCases { get; set; } = new List<ReasonToRetainForCase>();
        public string NotaryCounty { get; set; }
    }
}
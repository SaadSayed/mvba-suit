using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TaxWarrantDocumentsModel
    {
        public string CaseDetails { get; set; }
        public bool CreateTaxSchedule { get; set; }
        public string DeputySaleOfficer { get; set; }
        public List<DocumentGenerationStepResultModel> DocumentGenerationStepResults { get; set; } = new List<DocumentGenerationStepResultModel>();
        public string DocumentTypes { get; set; }
        public string DocumentsToGenerate { get; set; }
        public bool GenerateWithoutDocument { get; set; }
        public bool HasActiveTracts { get; set; }
        public bool HasAttorneys { get; set; }
        public bool Include34015Paragraph { get; set; }
        public bool IncludeSignature { get; set; }
        public bool IncludeWithdrawnTracts { get; set; }
        public int? IssueDay { get; set; }
        public string IssueMonth { get; set; }
        public string IssueTime { get; set; }
        public int? IssueYear { get; set; }
        public DateTime? LetterDate { get; set; }
        public List<int> NoticesFor { get; set; }
        public int? SaleDay { get; set; }
        public int SaleId { get; set; }
        public string SaleMonth { get; set; }
        public int SaleOfficerId { get; set; }
        public string SaleTime { get; set; }
        public int? SaleYear { get; set; }
        public int? SeizureDay { get; set; }
        public string SeizureMonth { get; set; }
        public int? SeizureYear { get; set; }
        public List<string> SelectedAttorneys { get; set; } = new List<string>();
        public List<int> SelectedDefendants { get; set; } = new List<int>();
        public List<int> SelectedTracts { get; set; } = new List<int>();
        public int? SignDay { get; set; }
        public string SignMonth { get; set; }
        public int? SignYear { get; set; }
        public int SigningAttorney { get; set; }
        public string SubjectPremises { get; set; }
        public int? TaxCalculationMonth { get; set; }
        public int TaxCalculationYear { get; set; }
        public DocumentSelectorModel DocumentSelectorModel { get; set; } = new DocumentSelectorModel();
    }
}
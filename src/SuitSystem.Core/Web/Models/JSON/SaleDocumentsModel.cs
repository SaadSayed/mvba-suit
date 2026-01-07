using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SaleDocumentsModel
    {
        public string CaseDetails { get; set; }
        public IList<DocumentGenerationStepResultModel> DocumentGenerationStepResults { get; set; } = new List<DocumentGenerationStepResultModel>();
        public string DocumentTypes { get; set; }
        public string DocumentsToGenerate { get; set; }
        public bool Include34015Paragraph { get; set; }
        public bool IncludeWithdrawnTracts { get; set; }
        public int? IssueDay { get; set; }
        public string IssueMonth { get; set; }
        public int? IssueYear { get; set; }
        public DateTime? LetterDate { get; set; }
        public IList<string> SelectedAttorneys { get; set; } = new List<string>();
        public IList<int> SelectedDefendants { get; set; } = new List<int>();
        public IList<int> SelectedTracts { get; set; } = new List<int>();
        public IList<int> SelectedWithdrawnTracts { get; set; } = new List<int>();
        public int? SignDay { get; set; }
        public string SignMonth { get; set; }
        public int? SignYear { get; set; }
        public string Title { get; set; }
        public IList<int> SelectedCaseIds { get; set; } = new List<int>();
        public DocumentSelectorModel DocumentSelectorModel { get; set; } = new DocumentSelectorModel();
    }
}
using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class LetterModel
    {
        public List<DefendantAngularModel> ActiveDefendants { get; set; } = new List<DefendantAngularModel>();
        public List<AttorneyLookupModel> Attorneys { get; set; } = new List<AttorneyLookupModel>();
        public List<int> Cases { get; set; } = new List<int>();
        public string DocumentCategory { get; set; }
        public List<DocumentGenerationStepResultModel> DocumentGenerationStepResults { get; set; } = new List<DocumentGenerationStepResultModel>();
        public string DocumentTypes { get; set; }
        public int FilingCounty { get; set; }
        public bool GenerateCertificateOfService { get; set; }
        public DateTime? LetterDate { get; set; }
        public DateTime? DeadlineDate { get; set; }
        public string Reference { get; set; }
        public List<string> SelectedAttorneys { get; set; } = new List<string>();
        public List<int> SelectedDefendants { get; set; } = new List<int>();
        public DateTime? SetDate { get; set; }
        public string SetTime { get; set; }
        public int SigningAttorney { get; set; }
        public int? TaxCalculationMonth { get; set; }
        public int TaxCalculationYear { get; set; }
        public int? TaxYearToBeExcluded { get; set; }
        public string SettingLocationType { get; set; }
        public string OtherLocation { get; set; }
        public int TrialCourt { get; set; }
        public string TrialCourtType { get; set; }
        public string DocumentsToGenerate { get; set; }
        public DocumentSelectorModel DocumentSelectorModel { get; set; } = new DocumentSelectorModel();
    }
}
using System;
using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class MiscellaneousDocumentsModel :
        IHaveSigningAttorney,
        IHaveTaxCalculationMonthAndYear,
        IHaveSignDayMonthYear,
        IHaveIssueDate,
        IHaveLetterDate,
        IHaveCredits,
        IHaveOptionToIncludeCoverLetter,
        IHaveOptionToIncludeSignature,
        IHaveSelectedDefendantsWithoutAttorney,
        IHaveDefendantsForWaiverOfService,
        IHaveSelectedAttorneys,
        IHaveNotaryCounty
    {
        public IList<DefendantAngularModel> ActiveDefendants { get; set; } = new List<DefendantAngularModel>();
        public IList<DefendantAngularModel> ActiveDefendantsWithoutAttorneys { get; set; } = new List<DefendantAngularModel>();
        public IList<AttorneyLookupModel> Attorneys { get; set; } = new List<AttorneyLookupModel>();
        public IList<DocumentGenerationStepResultModel> DocumentGenerationStepResults { get; set; }
        public DocumentSelectorModel DocumentSelectorModel { get; set; } = new DocumentSelectorModel();
        public string DocumentTypes { get; set; }
        public string DocumentsToGenerate { get; set; }
        public IList<int> SelectedDefendants => SelectedDefendantsForEachCase.Concat(SelectedDefendantsWithoutAttorney).ToList();
        public IList<int> SelectedDefendantsForEachCase { get; set; } = new List<int>();
        public IList<CreditsForCase> CreditsForCases { get; set; } = new List<CreditsForCase>();
        public IList<int> SelectedDefendantsForWaiverOfService { get; set; } = new List<int>();
        public int? IssueDay { get; set; }
        public string IssueMonth { get; set; }
        public int? IssueYear { get; set; }
        public DateTime? LetterDate { get; set; }
        public string NotaryCounty { get; set; }
        public bool IncludeCoverLetter { get; set; }
        public bool IncludeSignature { get; set; }
        public IList<string> SelectedAttorneys { get; set; } = new List<string>();
        public IList<int> SelectedDefendantsWithoutAttorney { get; set; } = new List<int>();

        public int? SignDay { get; set; }
        public string SignMonth { get; set; }
        public int? SignYear { get; set; }
        public int SigningAttorney { get; set; }
        public int? TaxCalculationMonth { get; set; }
        public int? TaxCalculationYear { get; set; }
    }
}
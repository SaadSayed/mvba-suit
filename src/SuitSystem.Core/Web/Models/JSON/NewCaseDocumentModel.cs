using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class NewCaseDocumentModel :
        IHaveSigningAttorney,
        IHaveTaxCalculationMonthAndYear,
        IHaveSignDayMonthYear,
        IHaveIssueDate,
        IHaveReturnDate,
        IHaveAlternateServiceMethodText,
        IHaveOptionToUseBlankLineForFileDate,
        IHaveOptionToGenerateWithoutDocuments,
        IHaveNotaryCounty,
        IHaveOptionToIncludeSignature,
        IHaveInterventionAmendNumber,
        IHavePetitionAmendNumber,
        IHaveFirstPublicationDate,
        IHaveSecondPublicationDate,
        IHaveNewspaper,
        IHaveSelectedTractsForLisPendens,
        IHaveSelectedDefendantsForCitation,
        IHaveSelectedDefendantsForCitationByPosting,
        IHaveSelectedDefendantsForCitationByPublication,
        IHaveSelectedDefendantsForRule106MotionAndOrder,
        IHaveSecondaryAttorneyDropDown
    {
        public string CaseDetails { get; set; }
        public IList<NewCaseDetailsForEachCase> CaseDocuments { get; set; } = new List<NewCaseDetailsForEachCase>();
        public IList<SuitCaseModel> Cases { get; set; }
        public IList<DocumentGenerationStepResultModel> DocumentGenerationStepResults { get; set; } = new List<DocumentGenerationStepResultModel>();
        public DocumentSelectorModel DocumentSelectorModel { get; set; } = new DocumentSelectorModel();
        public string DocumentTypes { get; set; }
        public string DocumentsToGenerate { get; set; }
        public DateTime? FileDate { get; set; }
        public DateTime? LetterDate { get; set; }

        public string AlternateServiceMethods { get; set; }
        public DateTime? FirstPublicationDate { get; set; }
        public int InterventionAmendNumber { get; set; }
        public IList<int> InterventionAmendNumbers { get; set; }
        public int? IssueDay { get; set; }
        public string IssueMonth { get; set; }
        public int? IssueYear { get; set; }
        public int Newspaper { get; set; }
        public string NotaryCounty { get; set; }
        public bool GenerateWithoutDocument { get; set; }
        public bool IncludeSignature { get; set; }
        public bool UseBlankForFileDate { get; set; }
        public int PetitionAmendNumber { get; set; }
        public IList<int> PetitionAmendNumbers { get; set; }
        public int? ReturnDay { get; set; }
        public string ReturnMonth { get; set; }
        public int? ReturnYear { get; set; }
        public int SecondaryAttorney { get; set; }
        public DateTime? SecondPublicationDate { get; set; }
        public IList<int> CitationsFor { get; set; } = new List<int>();
        public IList<int> CitationsByPostingFor { get; set; } = new List<int>();
        public IList<int> CitationsByPublicationFor { get; set; } = new List<int>();
        public IList<int> Rule106Defendants { get; set; } = new List<int>();
        public IList<int> LisPendensFor { get; set; } = new List<int>();
        public int? SignDay { get; set; }
        public string SignMonth { get; set; }
        public int? SignYear { get; set; }
        public int SigningAttorney { get; set; }
        public int? TaxCalculationMonth { get; set; }
        public int? TaxCalculationYear { get; set; }
    }
}
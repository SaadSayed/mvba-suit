using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IDocumentGenerationModel
    {
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveInactiveDefendants : IDocumentGenerationModel
    {
        IList<int> InActiveDefendants { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveInactiveTracts : IDocumentGenerationModel
    {
        IList<int> InActiveTracts { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveLisPendensRecordingInformation : IDocumentGenerationModel
    {
        string LisPendensRecordingInformation { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveNotaryCounty : IDocumentGenerationModel
    {
        string NotaryCounty { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveAbstractOfJudgmentRecordingInformation : IDocumentGenerationModel
    {
        string AbstractOfJudgmentRecordingInformation { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveOptionToIncludeSignature : IDocumentGenerationModel
    {
        bool IncludeSignature { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveSignDayMonthYear : IDocumentGenerationModel
    {
        int? SignDay { get; set; }
        string SignMonth { get; set; }
        int? SignYear { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveSigningAttorney : IDocumentGenerationModel
    {
        int SigningAttorney { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveFileDate : IDocumentGenerationModel
    {
        DateTime? FileDate { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveDismissDate : IDocumentGenerationModel
    {
        DateTime? DismissDate { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveTaxCalculationMonthAndYear : IDocumentGenerationModel
    {
        int? TaxCalculationMonth { get; set; }
        int? TaxCalculationYear { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveIssueDate : IDocumentGenerationModel
    {
        int? IssueDay { get; set; }
        string IssueMonth { get; set; }
        int? IssueYear { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveReturnDate : IDocumentGenerationModel
    {
        int? ReturnDay { get; set; }
        string ReturnMonth { get; set; }
        int? ReturnYear { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveSecondaryAttorneyDropDown : IDocumentGenerationModel
    {
        int SecondaryAttorney { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveAlternateServiceMethodText : IDocumentGenerationModel
    {
        string AlternateServiceMethods { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveOptionToUseBlankLineForFileDate : IDocumentGenerationModel
    {
        bool UseBlankForFileDate { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveOptionToGenerateWithoutDocuments : IDocumentGenerationModel
    {
        bool GenerateWithoutDocument { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveInterventionAmendNumber : IDocumentGenerationModel
    {
        int InterventionAmendNumber { get; set; }
        IList<int> InterventionAmendNumbers { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHavePetitionAmendNumber : IDocumentGenerationModel
    {
        int PetitionAmendNumber { get; set; }
        IList<int> PetitionAmendNumbers { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveFirstPublicationDate : IDocumentGenerationModel
    {
        DateTime? FirstPublicationDate { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveSecondPublicationDate : IDocumentGenerationModel
    {
        DateTime? SecondPublicationDate { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveNewspaper : IDocumentGenerationModel
    {
        int Newspaper { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveSelectedTractsForLisPendens : IDocumentGenerationModel
    {
        IList<int> LisPendensFor { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveSelectedDefendantsForCitation : IDocumentGenerationModel
    {
        IList<int> CitationsFor { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveSelectedDefendantsForCitationByPosting : IDocumentGenerationModel
    {
        IList<int> CitationsByPostingFor { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveSelectedDefendantsForCitationByPublication : IDocumentGenerationModel
    {
        IList<int> CitationsByPublicationFor { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveSelectedDefendantsForRule106MotionAndOrder : IDocumentGenerationModel
    {
        IList<int> Rule106Defendants { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveCredits : IDocumentGenerationModel
    {
        IList<CreditsForCase> CreditsForCases { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveOptionToIncludeCoverLetter : IDocumentGenerationModel
    {
        bool IncludeCoverLetter { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveSelectedDefendantsWithoutAttorney : IDocumentGenerationModel
    {
        IList<int> SelectedDefendantsWithoutAttorney { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveDefendantsForWaiverOfService : IDocumentGenerationModel
    {
        IList<int> SelectedDefendantsForWaiverOfService { get; set; }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public interface IHaveSelectedAttorneys : IDocumentGenerationModel
    {
        IList<string> SelectedAttorneys { get; set; }
    }
}
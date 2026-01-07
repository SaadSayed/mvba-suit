using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class DocumentGenerationRequestModel : IAmValidatable
    {
        [TsNull, CanBeNull]
        public string AbstractOfJudgmentRecordingInformation { get; set; }
        [TsNull, CanBeNull]
        public string AlternateServiceMethod { get; set; }
        [TsNotNull, NotNull]
        public IList<SelectedValueWithKeyAndSelected> Attorneys { get; set; } = new List<SelectedValueWithKeyAndSelected>();
        [TsNotNull, NotNull]
        public IList<SelectedValueWithIdAndSelected> CitationsByPostingFor { get; set; } = new List<SelectedValueWithIdAndSelected>();
        [TsNotNull, NotNull]
        public IList<SelectedValueWithIdAndSelected> CitationsByPublicationFor { get; set; } = new List<SelectedValueWithIdAndSelected>();
        [TsNotNull, NotNull]
        public IList<SelectedValueWithIdAndSelected> CitationsFor { get; set; } = new List<SelectedValueWithIdAndSelected>();
        [TsNull, CanBeNull]
        public IList<CreditsForCase> CreditsForCases { get; set; } = new List<CreditsForCase>();
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceZeroValueWithNull]
        public string LetterDate { get; set; }
        [TsNotNull, NotNull]
        public IList<SelectedValueWithIdAndSelected> Defendants { get; set; } = new List<SelectedValueWithIdAndSelected>();
        [TsNotNull, NotNull]
        // ReSharper disable once CollectionNeverUpdated.Global
        public IList<SelectedValueWithIdAndSelected> DefendantsForWaiverOfService { get; set; } = new List<SelectedValueWithIdAndSelected>();
        [TsNull, CanBeNull]
        // ReSharper disable once CollectionNeverUpdated.Global
        public IList<SelectedValueWithIdAndSelected> DefendantsToDismissOrRelease { get; set; }
        [TsNotNull, NotNull]
        public IList<SelectedValueWithIdAndSelected> DefendantsWithoutAttorneys { get; set; } = new List<SelectedValueWithIdAndSelected>();
        [TsNotNull, NotNull]
        public DocumentGenerationRequestComponentModel DocumentGeneration { get; set; } = new DocumentGenerationRequestComponentModel();
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string FileDate { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceZeroValueWithNull]
        public string DismissDate { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string FirstPublicationDate { get; set; }
        public bool GenerateWithoutDocuments { get; set; }
        public bool HasAbstractOfJudgmentRecordingInformation { get; set; }
        public bool HasAlternateServiceMethodText { get; set; }
        public bool HasCredits { get; set; }
        public bool HasDefendantsForWaiverOfService { get; set; }
        public bool HasDefendantsToDismissOrRelease { get; set; }
        public bool HasFileDate { get; set; }
        public bool HasFirstPublicationDate { get; set; }
        public bool HasInterventionAmendNumber { get; set; }
        public bool HasIssueDate { get; set; }
        public bool HasLisPendensRecordingInformation { get; set; }
        public bool HasNewspaper { get; set; }
        public bool HasNotaryCounty { get; set; }
        public bool HasOptionToGenerateWithoutDocuments { get; set; }
        public bool HasOptionToIncludeCoverLetter { get; set; }
        public bool HasOptionToIncludeSignature { get; set; }
        public bool HasOptionToUseBlankLineForFileDate { get; set; }
        public bool HasPetitionAmendNumber { get; set; }
        public bool HasReturnDate { get; set; }
        public bool HasSecondaryAttorneyDropDown { get; set; }
        public bool HasSecondPublicationDate { get; set; }
        public bool HasSelectedAttorneys { get; set; }
        public bool HasSelectedDefendantsForCitation { get; set; }
        public bool HasSelectedDefendantsForCitationByPosting { get; set; }
        public bool HasSelectedDefendantsForCitationByPublication { get; set; }
        public bool HasSelectedDefendantsForRule106MotionAndOrder { get; set; }
        public bool HasSelectedDefendantsWithoutAttorney { get; set; }
        public bool HasSelectedTractsForLisPendens { get; set; }
        public bool HasSignDayMonthYear { get; set; }
        public bool HasSigningAttorney { get; set; }
        public bool HasTaxCalculationMonthAndYear { get; set; }
        public bool HasTractsToDismissOrRelease { get; set; }
        public bool IncludeCoverLetter { get; set; }
        public bool IncludeSignature { get; set; }
        public int InterventionAmendNumber { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Digits), ValidationReplaceZeroValueWithNull]
        public DropDownListRequestModelHavingSelectedValueWithId IssueDay { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
        public DropDownListRequestModelHavingSelectedValueWithKey IssueMonth { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
        public string IssueYear { get; set; }
        [TsNull, CanBeNull]
        public string LisPendensRecordingInformation { get; set; }
        [TsNull, CanBeNull]
        public DropDownListRequestModelHavingSelectedValueWithId Newspaper { get; set; }
        [TsNull, CanBeNull]
        public string NotaryCounty { get; set; }
        [TsNotNull, NotNull]
        // ReSharper disable once CollectionNeverUpdated.Global
        public IList<SelectedValueWithIdAndInterventionAmendNumberAndPetitionAmendNumber> OrderedCases { get; set; } = new List<SelectedValueWithIdAndInterventionAmendNumberAndPetitionAmendNumber>();
        public int PetitionAmendNumber { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Digits), ValidationReplaceZeroValueWithNull]
        public DropDownListRequestModelHavingSelectedValueWithId ReturnDay { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
        public DropDownListRequestModelHavingSelectedValueWithKey ReturnMonth { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceZeroValueWithNull]
        public string ReturnYear { get; set; }
        [TsNotNull, NotNull]
        public IList<SelectedValueWithIdAndSelected> Rule106Defendants { get; set; } = new List<SelectedValueWithIdAndSelected>();
        [TsNull, CanBeNull]
        public DropDownListRequestModelHavingSelectedValueWithId SecondaryAttorney { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string SecondPublicationDate { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Digits), ValidationReplaceZeroValueWithNull]
        public DropDownListRequestModelHavingSelectedValueWithId SignDay { get; set; }
        [TsNull, CanBeNull]
        public DropDownListRequestModelHavingSelectedValueWithId SigningAttorney { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
        public DropDownListRequestModelHavingSelectedValueWithId SignMonth { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
        public string SignYear { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
        public DropDownListRequestModelHavingSelectedValueWithKey TaxCalculationMonth { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceZeroValueWithNull]
        public string TaxCalculationYear { get; set; }
        [TsNotNull, NotNull]
        public IList<SelectedValueWithIdAndSelected> TractsForLisPendens { get; set; } = new List<SelectedValueWithIdAndSelected>();
        [TsNotNull, NotNull]
        // ReSharper disable once CollectionNeverUpdated.Global
        public IList<SelectedValueWithIdAndSelected> TractsToDismissOrRelease { get; set; } = new List<SelectedValueWithIdAndSelected>();
        public bool UseBlankLineForFileDate { get; set; }
        public bool HasLetterDate { get; set; }
        public bool HasDismissDate { get; set; }
    }
}
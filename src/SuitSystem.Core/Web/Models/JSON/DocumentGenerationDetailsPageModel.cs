using System;
using System.Collections.Generic;
using System.Diagnostics;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DocumentGenerationDetailsPageModel : IHaveValidation, IHaveAlert
    {
        [DebuggerStepThrough]
        public DocumentGenerationDetailsPageModel()
        {
            Alert = Alert.Success("");
            Validation = new ValidationModel();
            SigningAttorney = new DropDownListModel();
            Defendants = new List<LetterDefendantModel>();
            DefendantsWithoutAttorneys = new List<LetterDefendantModel>();
            Attorneys = new List<LetterAttorneyModel>();
            OrderedCases = new List<OrderedCaseModel>();
            DocumentGeneration = new DocumentGenerationAngularModel();
            TractsToDismissOrRelease = new List<KeyValue>();
            DefendantsToDismissOrRelease = new List<KeyValue>();
            CTAScheduleFor = new List<KeyValue>();
            MilitaryServiceAffidavitDefendants = new List<KeyValue>();
            AdLitemAttorneys = new List<KeyValue>();
            NonMvbaClientAttorneys = new List<KeyValue>();
            DefendantAttorneys = new List<KeyValue>();
            RetainReasons = new DropDownListModel();
            ReasonToRetainForCases = new List<ReasonToRetainForCase>();
            CreditsForCases = new List<CreditsForCase>();
            ClerkOrAttorneySignatureSelection = new SemanticRadioButtonListModel();
        }

        public string AlternateServiceMethod { get; set; }
        public List<LetterAttorneyModel> Attorneys { get; set; }
        public List<KeyValue> CitationsByPostingFor { get; set; }
        public List<KeyValue> CitationsByPublicationFor { get; set; }
        public List<KeyValue> CitationsFor { get; set; }
        public List<LetterDefendantModel> Defendants { get; set; }
        public List<KeyValue> DefendantsForNotice { get; set; }
        public List<LetterDefendantModel> DefendantsForWaiverOfService { get; set; }
        public List<KeyValue> DefendantsToDismissOrRelease { get; set; }
        public List<LetterDefendantModel> DefendantsWithoutAttorneys { get; set; }
        public DocumentGenerationAngularModel DocumentGeneration { get; set; }
        public bool GenerateTaxSchedule { get; set; }
        public bool HasAbstractOfJudgmentRecordingInformation { get; set; }
        public bool HasAlternateServiceMethodText { get; set; }
        public bool HasClerkOrAttorneySignatureSelection { get; set; }
        public bool HasCredits { get; set; }
        public bool HasDefendantsForWaiverOfService { get; set; }
        public bool HasDefendantsToDismissOrRelease { get; set; }
        public bool HasFileDate { get; set; }
        public bool HasFirstPublicationDate { get; set; }
        public bool HasInterventionAmendNumber { get; set; }
        public bool HasIssueDate { get; set; }
        public bool HasIssueTime { get; set; }
        public bool HasLisPendensRecordingInformation { get; set; }
        public bool HasNewspaper { get; set; }
        public bool HasNotaryCounty { get; set; }
        public bool HasOptionToGenerateTaxSchedule { get; set; }
        public bool HasOptionToGenerateWithoutDocuments { get; set; }
        public bool HasOptionToIncludeCoverLetter { get; set; }
        public bool HasOptionToIncludeSignature { get; set; }
        public bool HasOptionToUseBlankLineForFileDate { get; set; }
        public bool HasOrderedCases { get; set; }
        public bool HasPetitionAmendNumber { get; set; }
        public bool HasReasonToRetain { get; set; }
        public bool HasReturnDate { get; set; }
        public bool HasSaleDate { get; set; }
        public bool HasSaleOfficerAndDeputy { get; set; }
        public bool HasSaleTime { get; set; }
        public bool HasSecondaryAttorneyDropDown { get; set; }
        public bool HasSecondaryAttorneyName { get; set; }
        public bool HasSecondPublicationDate { get; set; }
        public bool HasSeizureDate { get; set; }
        public bool HasSelectedAttorneys { get; set; }
        public bool HasSelectedDefendantsForCitation { get; set; }
        public bool HasSelectedDefendantsForCitationByPosting { get; set; }
        public bool HasSelectedDefendantsForCitationByPublication { get; set; }
        public bool HasSelectedDefendantsForNotice { get; set; }
        public bool HasSelectedDefendantsForRule106MotionAndOrder { get; set; }
        public bool HasSelectedDefendantsMaintainOrder { get; set; }
        public bool HasSelectedDefendantsWithoutAttorney { get; set; }
        public bool HasSelectedTracts { get; set; }
        public bool HasSelectedTractsForLisPendens { get; set; }
        public bool HasSignDayMonthYear { get; set; }
        public bool HasSigningAttorney { get; set; }
        public bool HasSubjectPremises { get; set; }

        public bool HasTaxCalculationMonthAndYear { get; set; }
        public bool HasTractsToDismissOrRelease { get; set; }
        public bool HideAnswerColumn { get; set; }
        public bool IncludeCoverLetter { get; set; }
        public bool IncludeSignature { get; set; }
        public int InterventionAmendNumber { get; set; }
        public DropDownListModel IssueDay { get; set; }
        public DropDownListModel IssueMonth { get; set; }
        public int? IssueYear { get; set; }
        public DropDownListModel Newspaper { get; set; }
        public string NotaryCounty { get; set; }
        public List<OrderedCaseModel> OrderedCases { get; set; }
        public int PetitionAmendNumber { get; set; }
        public DropDownListModel RetainReasons { get; set; }
        public DropDownListModel ReturnDay { get; set; }
        public DropDownListModel ReturnMonth { get; set; }
        public int? ReturnYear { get; set; }
        public List<KeyValue> Rule106Defendants { get; set; }
        public DropDownListModel SaleDay { get; set; }
        public DropDownListModel SaleMonth { get; set; }
        public DropDownListModel SaleOfficer { get; set; }
        public int? SaleYear { get; set; }
        public DropDownListModel SecondaryAttorney { get; set; }
        public string SecondaryAttorneyName { get; set; }
        public DropDownListModel SeizureDay { get; set; }
        public DropDownListModel SeizureMonth { get; set; }
        public int? SeizureYear { get; set; }
        public bool ShowTaxWarrantDismissalMessage { get; set; }
        public DropDownListModel SignDay { get; set; }
        [RequiresNonNullValueForPersistence]
        public DropDownListModel SigningAttorney { get; set; }
        public DropDownListModel SignMonth { get; set; }
        public int? SignYear { get; set; }
        public List<ReasonToRetainForCase> ReasonToRetainForCases { get; set; }
        public List<CreditsForCase> CreditsForCases { get; set; }
        public DropDownListModel TaxCalculationMonth { get; set; }
        public SemanticRadioButtonListModel ClerkOrAttorneySignatureSelection { get; set; }
        public int? TaxCalculationYear { get; set; }
        public List<KeyValue> Tracts { get; set; }
        public List<KeyValue> TractsForLisPendens { get; set; }
        public List<KeyValue> TractsToDismissOrRelease { get; set; }
        public bool HasLetterDate { get; set; }
        public bool HasDismissDate { get; set; }
        public DateTime? LetterDate { get; set; }
        public DateTime? DismissDate { get; set; }
        public bool HasDeadlineDate { get; set; }
        public bool HasTaxYearToBeExcluded { get; set; }
        public int? TaxYearToBeExcluded { get; set; }
        public bool HasReference { get; set; }
        public bool HasOptionToGenerateCertificateOfService { get; set; }
        public bool HasSetDateTime { get; set; }
        public bool HasOverrideTrialCourt { get; set; }
        public SemanticDropDownListModel CourtType { get; set; }
        public SemanticDropDownListModel SettingLocation { get; set; }
        public DateTime? SettingDate { get; set; }
        public string SettingTime { get; set; }
        public DropDownListModel CourtNumber { get; set; }
        public string OtherLocation { get; set; }
        public bool ShowOtherLocation { get; set; }
        public bool HideServiceAddressColumn { get; set; }
        public bool HasJudgmentDate { get; set; }
        public DateTime? JudgmentDate { get; set; }
        public bool HasAdLitemAttorney { get; set; }
        public bool HasNonMvbaClientAttorneys { get; set; }
        public bool HasDefendantAttorneys { get; set; }
        public bool HasSelectedDefendantsForMilitaryServiceAffidavit { get; set; }
        public List<KeyValue> NonMvbaClientAttorneys { get; set; }
        public List<KeyValue> DefendantAttorneys { get; set; }
        public List<KeyValue> AdLitemAttorneys { get; set; }
        public List<KeyValue> MilitaryServiceAffidavitDefendants { get; set; }
        public bool HasSelectedTractsForCTASchedule { get; set; }
        public List<KeyValue> CTAScheduleFor { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public string ClassName { get; set; }
        public ValidationModel Validation { get; set; }
    }
}
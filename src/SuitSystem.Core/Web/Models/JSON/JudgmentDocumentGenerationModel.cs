using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class JudgmentDocumentGenerationModel : IHaveValidation, IHaveAlert
    {
        public List<LetterDefendantModel> Defendants { get; set; } = new List<LetterDefendantModel>();
        public List<LetterAttorneyModel> Attorneys { get; set; } = new List<LetterAttorneyModel>();
        [RequiresNonNullValueForPersistence]
        public DropDownListModel SigningAttorney { get; set; }
        public bool HasTaxCalculationMonthAndYear { get; set; }
        public bool HasSigningAttorney { get; set; }
        public bool HasSecondaryAttorneyName { get; set; }
        public DropDownListModel TaxCalculationMonth { get; set; } = new DropDownListModel();
        public DropDownListModel SignDay { get; set; } = new DropDownListModel();
        public SemanticDropDownListModel SignMonth { get; set; } = new SemanticDropDownListModel();
        public SemanticRadioButtonListModel ClerkOrAttorneySignatureSelection { get; set; } = new SemanticRadioButtonListModel();
        public int? SignYear { get; set; }
        public int? TaxCalculationYear { get; set; }
        public DateTime? JudgmentDate { get; set; }
        public bool IncludeSignature { get; set; }
        public bool GenerateWithoutDocument { get; set; }
        public bool GenerateTaxSchedule { get; set; }
        public string SecondaryAttorney { get; set; }
        public bool HasJudgmentDate { get; set; }
        public bool HasSignDayMonthYear { get; set; }
        public bool HasOptionToIncludeSignature { get; set; }
        public bool HasOptionToGenerateWithoutDocuments { get; set; }
        public bool HasAdLitemAttorney { get; set; }
        public bool HasNonMvbaClientAttorneys { get; set; }
        public bool HasDefendantAttorneys { get; set; }
        public bool HasSelectedDefendantsForMilitaryServiceAffidavit { get; set; }
        public bool HasDefendantsToDismissOrRelease { get; set; }
        public bool HasTractsToDismissOrRelease { get; set; }
        public bool HasSelectedTractsForCTASchedule { get; set; }
        public bool HasOptionToGenerateTaxSchedule { get; set; }
        public List<JudgmentCase2> OrderedCases { get; set; } = new List<JudgmentCase2>();
        public bool HasOrderedCases { get; set; }
        public string NotaryCounty { get; set; }
        public List<KeyValue> TractsToDismissOrRelease { get; set; } = new List<KeyValue>();
        public List<KeyValue> DefendantsToDismissOrRelease { get; set; } = new List<KeyValue>();
        public List<KeyValue> NonMvbaClientAttorneys { get; set; } = new List<KeyValue>();
        public List<KeyValue> AdLitemAttorneys { get; set; } = new List<KeyValue>();
        public List<KeyValue> DefendantAttorneys { get; set; } = new List<KeyValue>();
        public List<KeyValue> MilitaryServiceAffidavitDefendants { get; set; } = new List<KeyValue>();
        public List<KeyValue> CTAScheduleFor { get; set; } = new List<KeyValue>();
        public DocumentGenerationAngularModel DocumentGeneration { get; set; } = new DocumentGenerationAngularModel();
        public List<ReasonToRetainForCase> ReasonToRetainForCases { get; set; } = new List<ReasonToRetainForCase>();
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}
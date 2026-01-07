using System;
using System.Collections.Generic;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class LetterDocumentGenerationModel : IHaveValidation, IHaveAlert
    {
        public List<LetterDefendantModel> Defendants { get; set; } = new List<LetterDefendantModel>();
        public List<LetterAttorneyModel> Attorneys { get; set; } = new List<LetterAttorneyModel>();
        public DateTime? LetterDate { get; set; }
        public int? TaxYearToBeExcluded { get; set; }
        public int? TaxCalculationYear { get; set; }
        [RequiresNonNullValueForPersistence]
        public DropDownListModel SigningAttorney { get; set; }
        public DropDownListModel TaxCalculationMonth { get; set; }
        public string SecondaryAttorney { get; set; }
        public bool HasSelectedDefendantsMaintainOrder { get; set; }
        public bool HasSelectedAttorneys { get; set; }
        public bool HasLetterDate { get; set; }
        public bool HasTaxCalculationMonthAndYear { get; set; }
        public bool HasTaxYearToBeExcluded { get; set; }
        public bool HasSigningAttorney { get; set; }
        public bool HasSecondaryAttorneyName { get; set; }
        public List<int> OrderedCases { get; set; } = new List<int>();
        [RequiresNonNullValueForPersistence]
        public DateTime? DeadlineDate { get; set; }
        public bool HasDeadlineDate { get; set; }
        public DocumentGenerationAngularModel DocumentGeneration { get; set; } = new DocumentGenerationAngularModel();
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}
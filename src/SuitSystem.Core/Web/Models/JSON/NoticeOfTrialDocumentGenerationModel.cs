using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class NoticeOfTrialDocumentGenerationModel : IHaveValidation, IHaveAlert
    {
        public List<LetterDefendantModel> Defendants { get; set; } = new List<LetterDefendantModel>();
        public List<LetterAttorneyModel> Attorneys { get; set; } = new List<LetterAttorneyModel>();
        public DateTime? LetterDate { get; set; }
        [RequiresNonNullValueForPersistence]
        public DateTime? SettingDate { get; set; }
        [RequiresNonNullValueForPersistence]
        public string SettingTime { get; set; }
        public int? TaxYearToBeExcluded { get; set; }
        public int TaxCalculationYear { get; set; }
        [RequiresNonNullValueForPersistence]
        public DropDownListModel SigningAttorney { get; set; }
        public DropDownListModel TaxCalculationMonth { get; set; } = new DropDownListModel();
        public SemanticDropDownListModel SettingLocation { get; set; }
        public SemanticDropDownListModel CourtType { get; set; }
        public DropDownListModel CourtNumber { get; set; }
        public string SecondaryAttorney { get; set; }
        public bool HasSelectedDefendantsMaintainOrder { get; set; }
        public bool HasSelectedAttorneys { get; set; }
        public bool HasLetterDate { get; set; }
        public bool HasSetDateTime { get; set; }
        public bool HasTaxCalculationMonthAndYear { get; set; }
        public bool HasTaxYearToBeExcluded { get; set; }
        public bool HasSigningAttorney { get; set; }
        public string OtherLocation { get; set; }
        public bool ShowOtherLocation { get; set; }
        public bool HasOverrideTrialCourt { get; set; }
        public bool HasSecondaryAttorneyName { get; set; }
        public bool HideServiceAddressColumn { get; set; }
        public DocumentGenerationAngularModel DocumentGeneration { get; set; } = new DocumentGenerationAngularModel();
        public List<int> OrderedCases { get; set; } = new List<int>();
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }

    public class NoticeOfTrialDocumentGenerationComponentModel : IAmValidatable // subset of the above
    {
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string LetterDate { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string SettingDate { get; set; } = "";
        [TsNull, CanBeNull, ValidationRequireNonEmpty]
        public string SettingTime { get; set; } = "";
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
        public DropDownListRequestModelHavingSelectedValueWithKey TaxCalculationMonth { get; set; }
        [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
        public string TaxCalculationYear { get; set; } = "";
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
        public string TaxYearToBeExcluded { get; set; }
        [TsNull, CanBeNull]
        public DropDownListRequestModelHavingSelectedValueWithId SigningAttorney { get; set; }
        [TsNull, CanBeNull]
        public DropDownListRequestModelHavingSelectedValueWithKey CourtType { get; set; }
        [TsNull, CanBeNull]
        public DropDownListRequestModelHavingSelectedValueWithId CourtNumber { get; set; }
        [TsNull, CanBeNull]
        public DropDownListRequestModelHavingSelectedValueWithKey SettingLocation { get; set; }
        [TsNull, CanBeNull]
        public string OtherLocation { get; set; }
        [TsNotNull, NotNull]
        // ReSharper disable once CollectionNeverUpdated.Global
        public IList<SelectedValueWithIdAndSelected> Defendants { get; set; } = new List<SelectedValueWithIdAndSelected>();
        [TsNotNull, NotNull]
        // ReSharper disable once CollectionNeverUpdated.Global
        public IList<SelectedValueWithKeyAndSelected> Attorneys { get; set; } = new List<SelectedValueWithKeyAndSelected>();
        [TsNotNull, NotNull]
        public DocumentGenerationRequestComponentModel DocumentGeneration { get; set; } = new DocumentGenerationRequestComponentModel();
        [TsNotNull, NotNull]
        public IList<int> OrderedCases { get; set; } = new List<int>();

    }
}
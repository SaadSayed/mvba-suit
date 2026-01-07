using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SaleDocumentGenerationModel : IHaveValidation, IHaveAlert
    {
        public DropDownListModel SignDay { get; set; } = new DropDownListModel();
        public DropDownListModel SignMonth { get; set; } = new DropDownListModel();
        public int SignYear { get; set; }
        public DropDownListModel IssueDay { get; set; } = new DropDownListModel();
        public DropDownListModel IssueMonth { get; set; } = new DropDownListModel();
        public int? IssueYear { get; set; }
        public DateTime? LetterDate { get; set; }
        public bool IncludeWithdrawnTracts { get; set; }
        public bool Include34015 { get; set; }
        public bool HasIssueDate { get; set; }
        public bool HasSignDayMonthYear { get; set; }
        public bool HasLetterDate { get; set; }
        public bool HasOptionToIncludeWithdrawnTracts { get; set; }
        public bool HasOptionToInclude34015ParagraphInBidSheetInformation { get; set; }
        public bool HasSelectedTractsForOrderOfSale { get; set; }
        public bool HasSelectedDefendantsMaintainOrder { get; set; }
        public bool HasSelectedAttorneys { get; set; }
        public IList<LetterDefendantModel> Defendants { get; set; } = new List<LetterDefendantModel>();
        public IList<KeyValue> Tracts { get; set; } = new List<KeyValue>();
        public IList<LetterAttorneyModel> Attorneys { get; set; } = new List<LetterAttorneyModel>();
        public bool HideServiceAddressColumn { get; set; }
        public IList<int> OrderedCases { get; set; } = new List<int>();
        public DocumentGenerationAngularModel DocumentGeneration { get; set; } = new DocumentGenerationAngularModel();
        public Alert Alert { get; set; } = Alert.Success("");

        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }

    public class SaleDocumentGenerationComponentModel : IAmValidatable
    {
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Digits), ValidationReplaceZeroValueWithNull]
        public DropDownListRequestModelHavingSelectedValueWithId SignDay { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
        public DropDownListRequestModelHavingSelectedValueWithId SignMonth { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
        public string SignYear { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Digits), ValidationReplaceZeroValueWithNull]
        public DropDownListRequestModelHavingSelectedValueWithId IssueDay { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
        public DropDownListRequestModelHavingSelectedValueWithId IssueMonth { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
        public string IssueYear { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string LetterDate { get; set; }
        public bool IncludeWithdrawnTracts { get; set; }
        public bool Include34015 { get; set; }
        [TsNotNull, NotNull]
        // ReSharper disable once CollectionNeverUpdated.Global
        public IList<SelectedValueWithIdAndSelected> Defendants { get; set; } = new List<SelectedValueWithIdAndSelected>();
        [TsNotNull, NotNull]
        // ReSharper disable once CollectionNeverUpdated.Global
        public IList<SelectedValueWithIdAndSelected> Tracts { get; set; } = new List<SelectedValueWithIdAndSelected>();
        [TsNotNull, NotNull]
        // ReSharper disable once CollectionNeverUpdated.Global
        public IList<SelectedValueWithKeyAndSelected> Attorneys { get; set; } = new List<SelectedValueWithKeyAndSelected>();
        [TsNotNull, NotNull]
        public IList<int> OrderedCases { get; set; } = new List<int>();
        [TsNotNull, NotNull]
        public DocumentGenerationRequestComponentModel DocumentGeneration { get; set; } = new DocumentGenerationRequestComponentModel();
    }
}
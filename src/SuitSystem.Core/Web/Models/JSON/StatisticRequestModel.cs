using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class StatisticRequestModel : IHaveAlert
    {
        public DateTime? CreateDateFrom { get; set; }
        public DateTime? CreateDateTo { get; set; }
        public DateTime? EventDateFrom { get; set; }
        public DateTime? EventDateTo { get; set; }
        public bool IncludeDetails { get; set; }
        public bool IncludeHistory { get; set; }
        public bool ShowSubjurisdictions { get; set; }
        public MultiSelectModel Jurisdiction { get; set; } = new MultiSelectModel();
        public MultiSelectModel Subjurisdiction { get; set; } = new MultiSelectModel();
        public MultiSelectModel SuitStatusType { get; set; } = new MultiSelectModel();
        public MultiSelectModel SuitFilingCounty { get; set; } = new MultiSelectModel();
        public MultiSelectModel SuitDocumentType { get; set; } = new MultiSelectModel();
        public MultiSelectModel SuitLetterType { get; set; } = new MultiSelectModel();
        public IList<KeyValue> StatisticReportSystemTypes { get; set; } = new List<KeyValue>();
        public IList<KeyValue> StatisticReportTypeGranularities { get; set; } = new List<KeyValue>();
        public KeyValue AllReportTypes { get; set; }
        public KeyValue SpecificReportTypes { get; set; }
        public string StatisticReportTypeGranularity { get; set; }
        public MultiSelectModel BankruptcyStatusType { get; set; } = new MultiSelectModel();
        public MultiSelectModel BankruptcyDocumentType { get; set; } = new MultiSelectModel();
        public MultiSelectModel LetterTemplate { get; set; } = new MultiSelectModel();
        public KeyValue SuitStatus { get; set; } = new KeyValue();
        public KeyValue SuitSales { get; set; } = new KeyValue();
        public KeyValue SuitResales { get; set; } = new KeyValue();
        public KeyValue SuitLetters { get; set; } = new KeyValue();
        public KeyValue SuitDocuments { get; set; } = new KeyValue();
        public KeyValue BankruptcyStatus { get; set; } = new KeyValue();
        public KeyValue BankruptcyDocuments { get; set; } = new KeyValue();

        public IList<int> JurisdictionIds { get; set; } = new List<int>();
        public IList<KeyValue> SuitTypes { get; set; } = new List<KeyValue>();
        public Alert Alert { get; set; } = Alert.Success("");
    }

    public class StatisticRequestComponentModel : IAmValidatable // variant of the above
    {
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string CreateDateFrom { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string CreateDateTo { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string EventDateFrom { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string EventDateTo { get; set; }
        public bool IncludeDetails { get; set; }
        public bool IncludeHistory { get; set; }
        public bool ShowSubjurisdictions { get; set; }
        [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
        public MultiSelectRequestModelHavingSelectedValuesWithKey Jurisdiction { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
        [TsNotNull, NotNull, ValidationType(typeof(Subjurisdiction), FieldValidationType.DomainTypeKey)]
        public MultiSelectRequestModelHavingSelectedValuesWithKey Subjurisdiction { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
        [TsNotNull, NotNull, ValidationType(typeof(SuitCaseEventType))]
        public MultiSelectRequestModelHavingSelectedValuesWithKey SuitStatusType { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
        [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeKey)]
        public MultiSelectRequestModelHavingSelectedValuesWithKey SuitFilingCounty { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
        [TsNotNull, NotNull, ValidationType(typeof(DocumentType))]
        public MultiSelectRequestModelHavingSelectedValuesWithKey SuitDocumentType { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
        [TsNotNull, NotNull, ValidationType(typeof(DocumentType))]
        public MultiSelectRequestModelHavingSelectedValuesWithKey SuitLetterType { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
        [TsNotNull, NotNull, ValidationType(typeof(StatisticReportSystemType))]
        // ReSharper disable once CollectionNeverUpdated.Global
        public IList<SelectedValueWithKeyAndSelected> StatisticReportSystemTypes { get; set; } = new List<SelectedValueWithKeyAndSelected>();
        [TsNotNull, NotNull, ValidationType(typeof(StatisticReportTypeGranularity))]
        public string StatisticReportTypeGranularity { get; set; } = "";
        [TsNotNull, NotNull, ValidationType(typeof(BankruptcyStatusType))]
        public MultiSelectRequestModelHavingSelectedValuesWithKey BankruptcyStatusType { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
        [TsNotNull, NotNull, ValidationType(typeof(DocumentType))]
        public MultiSelectRequestModelHavingSelectedValuesWithKey BankruptcyDocumentType { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
        [TsNotNull, NotNull]
        public MultiSelectRequestModelHavingSelectedValuesWithKey LetterTemplate { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
        [TsNull, CanBeNull, ValidationType(typeof(StatisticReportType))]
        public SelectedValueWithKeyAndSelected SuitStatus { get; set; }
        [TsNull, CanBeNull, ValidationType(typeof(StatisticReportType))]
        public SelectedValueWithKeyAndSelected SuitSales { get; set; }
        [TsNull, CanBeNull, ValidationType(typeof(StatisticReportType))]
        public SelectedValueWithKeyAndSelected SuitResales { get; set; }
        [TsNull, CanBeNull, ValidationType(typeof(StatisticReportType))]
        public SelectedValueWithKeyAndSelected SuitLetters { get; set; }
        [TsNull, CanBeNull, ValidationType(typeof(StatisticReportType))]
        public SelectedValueWithKeyAndSelected SuitDocuments { get; set; }
        [TsNull, CanBeNull, ValidationType(typeof(StatisticReportType))]
        public SelectedValueWithKeyAndSelected BankruptcyStatus { get; set; }
        [TsNull, CanBeNull, ValidationType(typeof(StatisticReportType))]
        public SelectedValueWithKeyAndSelected BankruptcyDocuments { get; set; }
        [TsNotNull, NotNull, ValidationType(typeof(SuitType))]
        // ReSharper disable once CollectionNeverUpdated.Global
        public IList<SelectedValueWithKeyAndSelected> SuitTypes { get; set; } = new List<SelectedValueWithKeyAndSelected>();
    }
}
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    public interface IHaveAdvancedSuitCaseSearchFields
    {
        [CanBeNull, ValidationType(typeof(SuitType))]
        IList<SelectedValueWithKeyAndSelected> SuitTypes { get; }
        [CanBeNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeId)]
        MultiSelectRequestModelHavingSelectedValuesWithId Jurisdictions { get; }
        [CanBeNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
        MultiSelectRequestModelHavingSelectedValuesWithId Counties { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string FilingDateRangeFrom { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string FilingDateRangeTo { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string JudgmentDateRangeFrom { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string JudgmentDateRangeTo { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string CreateDateRangeFrom { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string CreateDateRangeTo { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string CitationDateRangeFrom { get; }
        [CanBeNull, ValidationType(FieldValidationType.Date), ValidationReplaceEmptyStringWithNull]
        string CitationDateRangeTo { get; }
        [CanBeNull, ValidationType(typeof(StateCourt))]
        MultiSelectRequestModelHavingSelectedValuesWithId Courts { get; }
        [CanBeNull, ValidationType(typeof(SuitCaseStatusType))]
        MultiSelectRequestModelHavingSelectedValuesWithKey CaseStatus { get; }
        [CanBeNull, ValidationType(typeof(JudgmentType))]
        IList<SelectedValueWithKeyAndSelected> JudgmentTypes { get; }
        [NotNull, ValidationType(typeof(AdvancedCaseSearchReportType))]
        string ReportType { get; }
        int PageSize { get; }
        int PageNumber { get; }
        bool ShouldBeDeleted { get; }
        [CanBeNull, ValidationType(typeof(OrderDirection))]
        RadioButtonListRequestModelHavingSelectedKey OrderBy { get; }
        bool IncludeAccountNumbers { get; }
        [NotNull, ValidationType(typeof(IncludeExcludeOnly))]
        string NoCitationIssued { get; }
        [CanBeNull, ValidationType(typeof(LegalAssistant), FieldValidationType.DomainTypeKey)]
        MultiSelectRequestModelHavingSelectedValuesWithKey AssignedLegalAssistant { get; }
        [CanBeNull, ValidationType(typeof(SuitCaseSearchSortBy))]
        SelectedValueWithKey SortBy1 { get; }
        [CanBeNull, ValidationType(typeof(SuitCaseSearchSortBy))]
        SelectedValueWithKey SortBy2 { get; }
        [CanBeNull, ValidationType(typeof(SuitCaseSearchSortBy))]
        SelectedValueWithKey SortBy3 { get; }
        [CanBeNull, ValidationType(typeof(SuitCaseSearchSortBy))]
        SelectedValueWithKey SortBy4 { get; }
        [CanBeNull, ValidationType(typeof(SuitCaseSearchSortBy))]
        SelectedValueWithKey SortBy5 { get; }
        [CanBeNull, ValidationType(typeof(ServiceOutcomeType))]
        MultiSelectRequestModelHavingSelectedValuesWithKey OutcomeTypes { get; }
        [CanBeNull, ValidationType(typeof(ServiceType))]
        MultiSelectRequestModelHavingSelectedValuesWithKey ServiceTypes { get; }
    }
}
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{

    public interface IHaveHoldReportFields
    {
        [NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeIdOrKey)]
        DropDownListRequestModelHavingSelectedValueWithIdOrKey Jurisdiction { get; }
        bool NewSearch { get; }
        int PageNumber { get; }
        [NotNull, ValidationType(typeof(Hold), FieldValidationType.DomainTypeKey)]
        IList<SelectedValueWithKeyAndSelected> Holds { get; }
        int PageSize { get; }
        decimal? RangeFrom { get; }
        decimal? RangeTo { get; }
        MultiSelectRequestModelHavingSelectedValuesWithId Users { get; }
        [CanBeNull, ValidationType(typeof(OrderDirection))]
        RadioButtonListRequestModelHavingSelectedKey OrderBy { get; }
        [CanBeNull, ValidationType(typeof(HoldSearchSortBy))]
        DropDownListRequestModelHavingSelectedValueWithKey SortBy1 { get; }
        [CanBeNull, ValidationType(typeof(HoldSearchSortBy))]
        SelectedValueWithKey SortBy2 { get; }
        [CanBeNull, ValidationType(typeof(HoldSearchSortBy))]
        SelectedValueWithKey SortBy3 { get; }
    }
}
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{

    public interface IHaveSubstantialListSearchFieldsForExport
    {
        [ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
        DropDownListRequestModelHavingSelectedValueWithKey Jurisdiction { get; }
        [ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
        IList<SelectedValueWithKey> Jurisdictions { get; }
        string SearchName { get; }
        string SearchAccountNumber { get; }
        string SearchGeoNumber { get; }
        bool IncludeZeroDue { get; }
        [CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
        DropDownListRequestModelHavingSelectedValueWithId TaxCalculationMonth { get; }
        [CanBeNull, ValidationType(FieldValidationType.Year), ValidationReplaceEmptyStringWithNull]
        string TaxCalculationYear { get; }
        [ValidationType(FieldValidationType.ZeroBasedIntegerRange)] // zero because we're exporting them all
        int PageSize { get; }
        [ValidationType(FieldValidationType.ZeroBasedIntegerRange)]

        int PageNumber { get; }
        [ValidationType(FieldValidationType.EnterprisePropertyAccount)]
        IList<string> EnterprisePropertyAccountIds { get; }
    }
}
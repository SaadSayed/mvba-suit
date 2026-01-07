using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{

    public interface IHavePopulateStateCourtFields : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string CourtNumber { get; }
        [NotNull, ValidationType(typeof(CourtType))]
        DropDownListRequestModelHavingSelectedValueWithKey CourtTypes { get; }
        [NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
        MultiSelectRequestModelHavingSelectedValuesWithId County { get; }
    }
}
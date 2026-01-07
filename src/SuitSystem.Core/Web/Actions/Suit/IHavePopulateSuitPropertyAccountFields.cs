using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{

    public interface IHavePopulateSuitPropertyAccountFields : IAmValidatable
    {
        [NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
        DropDownListRequestModelHavingSelectedValueWithKey Jurisdiction { get; }
        [NotNull, ValidationRequireNonEmpty]
        string AccountNumber { get; }
        [CanBeNull]
        string GeoNumber { get; }
        [NotNull, ValidationType(typeof(PropertyAccountType))]
        DropDownListRequestModelHavingSelectedValueWithKey PropertyType { get; }
    }
}